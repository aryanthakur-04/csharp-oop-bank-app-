using BankApp.Exceptions;
using BankApp.Models;
using BankApp.Services;

namespace BankApp.Tests;

/// <summary>Unit tests covering constructors, encapsulation, events, inheritance and polymorphism.</summary>
public class BankAccountTests
{
    // ---- Constructors ----

    [Fact]
    public void Constructor_SetsOwnerAndOpeningBalance()
    {
        var account = new SavingsAccount("Alice", 500m);
        Assert.Equal("Alice", account.OwnerName);
        Assert.Equal(500m, account.Balance);
        Assert.Single(account.Transactions); // the opening deposit is recorded
    }

    [Fact]
    public void Constructor_RejectsBlankOwnerAndNegativeBalance()
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount(" ", 10m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CurrentAccount("Bob", -1m));
    }

    [Fact]
    public void AccountNumbers_AreUnique()
    {
        var a = new SavingsAccount("A");
        var b = new SavingsAccount("B");
        Assert.NotEqual(a.AccountNumber, b.AccountNumber);
    }

    // ---- Encapsulation ----

    [Fact]
    public void DepositAndWithdraw_UpdateBalanceAndHistory()
    {
        var account = new SavingsAccount("Alice", 100m);
        account.Deposit(50m);
        account.Withdraw(30m);
        Assert.Equal(120m, account.Balance);
        Assert.Equal(3, account.Transactions.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Deposit_RejectsNonPositiveAmounts(int amount)
    {
        var account = new SavingsAccount("Alice", 100m);
        Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(amount));
    }

    // ---- Inheritance / polymorphism ----

    [Fact]
    public void Savings_CannotOverdraw()
    {
        var account = new SavingsAccount("Alice", 100m);
        Assert.Throws<InsufficientFundsException>(() => account.Withdraw(100.01m));
    }

    [Fact]
    public void Current_CanUseOverdraftUpToLimit()
    {
        var account = new CurrentAccount("Bob", 100m, overdraftLimit: 200m);
        account.Withdraw(300m);
        Assert.Equal(-200m, account.Balance);
        Assert.Throws<InsufficientFundsException>(() => account.Withdraw(0.01m));
    }

    [Fact]
    public void MonthEnd_BehavesDifferentlyPerAccountType()
    {
        BankAccount savings = new SavingsAccount("A", 1200m, 0.12m); // 1% a month
        BankAccount current = new CurrentAccount("B", 100m, monthlyFee: 5m);

        savings.MonthEnd();
        current.MonthEnd();

        Assert.Equal(1212m, savings.Balance);
        Assert.Equal(95m, current.Balance);
    }

    [Fact]
    public void Bank_RunMonthEnd_AppliesToEveryAccount()
    {
        var bank = new Bank();
        var savings = new SavingsAccount("A", 1200m, 0.12m);
        var current = new CurrentAccount("B", 100m);
        bank.AddAccount(savings);
        bank.AddAccount(current);

        bank.RunMonthEnd();

        Assert.Equal(1212m, savings.Balance);
        Assert.Equal(95m, current.Balance);
        Assert.Same(savings, bank.Find(savings.AccountNumber));
        Assert.Null(bank.Find(-1));
    }

    // ---- Transfers ----

    [Fact]
    public void Transfer_MovesMoneyAndRecordsBothSides()
    {
        var from = new SavingsAccount("A", 200m);
        var to = new CurrentAccount("B", 0m);

        from.TransferTo(to, 75m);

        Assert.Equal(125m, from.Balance);
        Assert.Equal(75m, to.Balance);
        Assert.Equal(TransactionType.TransferOut, from.Transactions[^1].Type);
        Assert.Equal(TransactionType.TransferIn, to.Transactions[^1].Type);
    }

    [Fact]
    public void Transfer_FailsWithoutChangingEitherBalance()
    {
        var from = new SavingsAccount("A", 50m);
        var to = new SavingsAccount("B", 0m);

        Assert.Throws<InsufficientFundsException>(() => from.TransferTo(to, 100m));
        Assert.Equal(50m, from.Balance);
        Assert.Equal(0m, to.Balance);
        Assert.Throws<InvalidOperationException>(() => from.TransferTo(from, 1m));
    }

    // ---- Events ----

    [Fact]
    public void TransactionCompleted_IsRaisedForEveryChange()
    {
        var account = new SavingsAccount("A", 100m);
        var seen = new List<TransactionType>();
        account.TransactionCompleted += (_, e) => seen.Add(e.Transaction.Type);

        account.Deposit(10m);
        account.Withdraw(5m);

        Assert.Equal(new[] { TransactionType.Deposit, TransactionType.Withdrawal }, seen);
    }

    [Fact]
    public void LowBalance_IsRaisedOnlyBelowThreshold()
    {
        var account = new SavingsAccount("A", 150m) { LowBalanceThreshold = 100m };
        int warnings = 0;
        account.LowBalance += (_, _) => warnings++;

        account.Withdraw(10m);  // 140 -> no warning
        Assert.Equal(0, warnings);

        account.Withdraw(50m);  // 90 -> warning
        Assert.Equal(1, warnings);
    }
}
