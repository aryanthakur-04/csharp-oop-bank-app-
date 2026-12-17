namespace BankApp.Models;

/// <summary>
/// A current (checking) account allows an overdraft and charges a monthly fee.
/// It demonstrates polymorphism by overriding <see cref="AvailableFunds"/> and <see cref="MonthEnd"/>.
/// </summary>
public class CurrentAccount : BankAccount
{
    public decimal OverdraftLimit { get; }
    public decimal MonthlyFee { get; }

    public override string AccountType => "Current";

    public CurrentAccount(string ownerName, decimal openingBalance = 0m,
                          decimal overdraftLimit = 500m, decimal monthlyFee = 5m)
        : base(ownerName, openingBalance)
    {
        if (overdraftLimit < 0) throw new ArgumentOutOfRangeException(nameof(overdraftLimit));
        if (monthlyFee < 0) throw new ArgumentOutOfRangeException(nameof(monthlyFee));
        OverdraftLimit = overdraftLimit;
        MonthlyFee = monthlyFee;
    }

    /// <summary>Balance plus the overdraft: this is what the customer may actually spend.</summary>
    public override decimal AvailableFunds => Balance + OverdraftLimit;

    /// <summary>Charges the monthly fee (the fee may push the balance into the overdraft).</summary>
    public override void MonthEnd()
    {
        if (MonthlyFee > 0)
            Apply(TransactionType.Fee, -MonthlyFee, "Monthly account fee");
    }
}
