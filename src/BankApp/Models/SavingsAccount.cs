namespace BankApp.Models;

/// <summary>
/// A savings account earns interest every month and can never go below zero.
/// It inherits all deposit/withdraw/event behaviour from <see cref="BankAccount"/>.
/// </summary>
public class SavingsAccount : BankAccount
{
    /// <summary>Annual interest rate as a fraction, e.g. 0.03 = 3%.</summary>
    public decimal AnnualInterestRate { get; }

    public override string AccountType => "Savings";

    /// <summary>
    /// <c>: base(...)</c> calls the parent constructor first so the shared setup
    /// (account number, owner, opening balance) is not duplicated here.
    /// </summary>
    public SavingsAccount(string ownerName, decimal openingBalance = 0m, decimal annualInterestRate = 0.03m)
        : base(ownerName, openingBalance)
    {
        if (annualInterestRate < 0)
            throw new ArgumentOutOfRangeException(nameof(annualInterestRate));
        AnnualInterestRate = annualInterestRate;
    }

    /// <summary>Adds one month of interest (annual rate / 12) to the balance.</summary>
    public override void MonthEnd()
    {
        decimal interest = Math.Round(Balance * AnnualInterestRate / 12m, 2);
        if (interest > 0)
            Apply(TransactionType.Interest, interest, "Monthly interest");
    }
}
