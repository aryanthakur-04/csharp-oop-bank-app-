using BankApp.Models;

namespace BankApp.Services;

/// <summary>
/// Holds every account and offers lookup and bulk operations.
/// This is the "manager" object: the UI talks to the Bank, and the Bank talks to accounts.
/// </summary>
public class Bank
{
    // Dictionary gives O(1) lookup by account number.
    private readonly Dictionary<int, BankAccount> _accounts = new();

    public IEnumerable<BankAccount> Accounts => _accounts.Values;

    /// <summary>Registers an account. Accepting the base type means any account kind works.</summary>
    public void AddAccount(BankAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        _accounts.Add(account.AccountNumber, account);
    }

    /// <summary>Returns the account or null when the number is unknown.</summary>
    public BankAccount? Find(int accountNumber) =>
        _accounts.TryGetValue(accountNumber, out var account) ? account : null;

    /// <summary>
    /// Runs month-end on every account. The loop only knows about <see cref="BankAccount"/>;
    /// polymorphism makes each one apply its own rules.
    /// </summary>
    public void RunMonthEnd()
    {
        foreach (var account in _accounts.Values)
            account.MonthEnd();
    }
}
