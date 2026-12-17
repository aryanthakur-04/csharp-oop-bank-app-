namespace BankApp.Models;

/// <summary>
/// An immutable record of one change to an account's balance.
/// A <c>record</c> is used because a transaction never changes after it happens:
/// we get value-based equality and a readable ToString for free.
/// </summary>
public sealed record Transaction(
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTime Timestamp,
    string Description)
{
    public override string ToString() =>
        $"{Timestamp:yyyy-MM-dd HH:mm:ss} | {Type,-11} | {Amount,10:C} | Balance {BalanceAfter,10:C} | {Description}";
}
