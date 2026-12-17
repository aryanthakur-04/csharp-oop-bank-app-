using BankApp.Events;
using BankApp.Exceptions;
using BankApp.Models;
using BankApp.Services;
using System.Globalization;

namespace BankApp;

/// <summary>
/// Console entry point. Flow: create a Bank, seed demo accounts, then loop on a text menu
/// until the user chooses Exit. Business rules live in the models; this class only handles I/O.
/// </summary>
public static class Program
{
    private static readonly Bank Bank = new();

    public static void Main()
    {
        // Fixed culture so currency prints the same ($) on every machine.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture;

        SeedDemoAccounts();

        bool running = true;
        while (running)
        {
            PrintMenu();
            // ReadLine returns null when input ends (e.g. piped input runs out); treat that as Exit
            // instead of looping forever on an empty choice.
            string? rawChoice = ReadInput("Choose an option");
            if (rawChoice is null) break;
            string choice = rawChoice.Trim();

            // Every action is wrapped so a business-rule error shows a message instead of crashing.
            try
            {
                switch (choice)
                {
                    case "1": CreateAccount(); break;
                    case "2": ListAccounts(); break;
                    case "3": Deposit(); break;
                    case "4": Withdraw(); break;
                    case "5": Transfer(); break;
                    case "6": ShowHistory(); break;
                    case "7": Bank.RunMonthEnd(); Console.WriteLine("Month-end processed for all accounts."); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Unknown option."); break;
                }
            }
            catch (InsufficientFundsException ex) { Console.WriteLine($"Declined: {ex.Message}"); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        Console.WriteLine("Goodbye!");
    }

    /// <summary>Creates two sample accounts so the menu is usable immediately.</summary>
    private static void SeedDemoAccounts()
    {
        AddWithSubscriptions(new SavingsAccount("Alice", 1000m));
        AddWithSubscriptions(new CurrentAccount("Bob", 250m));
    }

    /// <summary>
    /// Subscribes the console to an account's events, then registers it with the bank.
    /// This is the observer pattern: the account raises events, and handlers react.
    /// </summary>
    private static void AddWithSubscriptions(BankAccount account)
    {
        account.TransactionCompleted += OnTransactionCompleted;
        account.LowBalance += OnLowBalance;
        Bank.AddAccount(account);
    }

    // ---------- Event handlers ----------

    private static void OnTransactionCompleted(object? sender, TransactionEventArgs e) =>
        Console.WriteLine($"  [event] #{((BankAccount)sender!).AccountNumber}: {e.Transaction.Type} {e.Transaction.Amount:C}");

    private static void OnLowBalance(object? sender, LowBalanceEventArgs e) =>
        Console.WriteLine($"  [warning] Account #{((BankAccount)sender!).AccountNumber} balance {e.Balance:C} is below {e.Threshold:C}");

    // ---------- Menu actions ----------

    private static void CreateAccount()
    {
        string owner = Prompt("Owner name");
        string kind = Prompt("Type (S = Savings, C = Current)").ToUpperInvariant();
        decimal opening = PromptAmount("Opening balance");

        BankAccount account = kind switch
        {
            "S" => new SavingsAccount(owner, opening),
            "C" => new CurrentAccount(owner, opening),
            _ => throw new ArgumentException("Type must be S or C.")
        };

        AddWithSubscriptions(account);
        Console.WriteLine($"Created: {account}");
    }

    private static void ListAccounts()
    {
        foreach (var account in Bank.Accounts)
            Console.WriteLine(account);
    }

    private static void Deposit() => RequireAccount("Account number").Deposit(PromptAmount("Amount"));

    private static void Withdraw() => RequireAccount("Account number").Withdraw(PromptAmount("Amount"));

    private static void Transfer()
    {
        var from = RequireAccount("From account");
        var to = RequireAccount("To account");
        from.TransferTo(to, PromptAmount("Amount"));
    }

    private static void ShowHistory()
    {
        var account = RequireAccount("Account number");
        foreach (var t in account.Transactions)
            Console.WriteLine(t);
    }

    // ---------- Input helpers ----------

    private static BankAccount RequireAccount(string label)
    {
        if (!int.TryParse(Prompt(label), out int number))
            throw new ArgumentException("Account number must be a number.");
        return Bank.Find(number) ?? throw new ArgumentException($"No account #{number}.");
    }

    private static decimal PromptAmount(string label)
    {
        if (!decimal.TryParse(Prompt(label), out decimal value))
            throw new ArgumentException("Amount must be a number.");
        return value;
    }

    /// <summary>Prints a label and reads a line; returns null at end of input.</summary>
    private static string? ReadInput(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine();
    }

    private static string Prompt(string label) => (ReadInput(label) ?? string.Empty).Trim();

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Bank ===");
        Console.WriteLine("1 Create account   2 List accounts   3 Deposit   4 Withdraw");
        Console.WriteLine("5 Transfer         6 History         7 Month-end   0 Exit");
    }
}
