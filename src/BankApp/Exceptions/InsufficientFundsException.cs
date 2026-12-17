namespace BankApp.Exceptions;

/// <summary>
/// Thrown when a withdrawal or transfer would take an account below what it is allowed to hold.
/// A custom exception type lets callers catch exactly this business-rule failure
/// without also catching unrelated errors.
/// </summary>
public class InsufficientFundsException : Exception
{
    public decimal Requested { get; }
    public decimal Available { get; }

    public InsufficientFundsException(decimal requested, decimal available)
        : base($"Cannot withdraw {requested:C}; only {available:C} is available.")
    {
        Requested = requested;
        Available = available;
    }
}
