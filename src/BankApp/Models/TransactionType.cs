namespace BankApp.Models;

/// <summary>
/// The kinds of operations that can be recorded against an account.
/// Using an enum (instead of strings) prevents typos and makes switch statements safe.
/// </summary>
public enum TransactionType
{
    Deposit,
    Withdrawal,
    Interest,
    Fee,
    TransferIn,
    TransferOut
}
