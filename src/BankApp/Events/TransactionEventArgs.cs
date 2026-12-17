using BankApp.Models;

namespace BankApp.Events;

/// <summary>
/// Data sent along with account events. Following the .NET convention, event data
/// derives from <see cref="EventArgs"/> so it can be used with <c>EventHandler&lt;T&gt;</c>.
/// </summary>
public class TransactionEventArgs : EventArgs
{
    public Transaction Transaction { get; }

    public TransactionEventArgs(Transaction transaction)
    {
        Transaction = transaction;
    }
}

/// <summary>Event data for the "balance dropped below the warning threshold" event.</summary>
public class LowBalanceEventArgs : EventArgs
{
    public decimal Balance { get; }
    public decimal Threshold { get; }

    public LowBalanceEventArgs(decimal balance, decimal threshold)
    {
        Balance = balance;
        Threshold = threshold;
    }
}
