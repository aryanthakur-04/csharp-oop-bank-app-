using BankApp.Events;
using BankApp.Exceptions;

namespace BankApp.Models;

/// <summary>
/// Abstract base class for every kind of account.
///
/// OOP concepts shown here:
///  - Encapsulation : the balance and history are private; they only change through Deposit/Withdraw.
///  - Inheritance   : SavingsAccount and CurrentAccount derive from this class and reuse its logic.
///  - Polymorphism  : <see cref="AvailableFunds"/>, <see cref="MonthEnd"/> and <see cref="AccountType"/>
///                    are overridden, so the same call behaves differently per account type.
///  - Events        : the account publishes events; other code subscribes without the account knowing who.
/// </summary>
public abstract class BankAccount
{
    // Static counter used to hand out unique account numbers (shared by all accounts).
    private static int _nextAccountNumber = 1000;

    // Private state: nothing outside this class (or subclasses via methods) can corrupt it directly.
    private decimal _balance;
    private readonly List<Transaction> _transactions = new();

    // ---------- Events ----------

    /// <summary>Raised after any successful balance change.</summary>
    public event EventHandler<TransactionEventArgs>? TransactionCompleted;

    /// <summary>Raised when the balance falls below <see cref="LowBalanceThreshold"/>.</summary>
    public event EventHandler<LowBalanceEventArgs>? LowBalance;

    // ---------- Properties ----------

    public int AccountNumber { get; }
    public string OwnerName { get; }

    /// <summary>Public read-only view of the balance. The setter is private (encapsulation).</summary>
    public decimal Balance
    {
        get => _balance;
        private set => _balance = value;
    }

    /// <summary>A warning event fires when the balance drops below this amount.</summary>
    public decimal LowBalanceThreshold { get; set; } = 100m;

    /// <summary>Read-only snapshot of history so callers cannot edit it.</summary>
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    /// <summary>Human-readable account type, supplied by each subclass.</summary>
    public abstract string AccountType { get; }

    // ---------- Constructors ----------

    /// <summary>
    /// Creates an account with an owner and an opening balance.
    /// <c>protected</c> means only derived classes can call it, which makes sense for an abstract class.
    /// </summary>
    protected BankAccount(string ownerName, decimal openingBalance = 0m)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
            throw new ArgumentException("Owner name is required.", nameof(ownerName));
        if (openingBalance < 0)
            throw new ArgumentOutOfRangeException(nameof(openingBalance), "Opening balance cannot be negative.");

        AccountNumber = _nextAccountNumber++;
        OwnerName = ownerName.Trim();

        if (openingBalance > 0)
            Deposit(openingBalance, "Opening balance");
    }

    // ---------- Polymorphic members ----------

    /// <summary>
    /// How much money can be taken out right now. Virtual so subclasses can change the rule
    /// (e.g. a current account allows an overdraft).
    /// </summary>
    public virtual decimal AvailableFunds => Balance;

    /// <summary>Month-end processing (interest, fees...). Each account type does something different.</summary>
    public abstract void MonthEnd();

    // ---------- Public operations ----------

    public void Deposit(decimal amount, string description = "Deposit")
    {
        EnsurePositive(amount);
        Apply(TransactionType.Deposit, amount, description);
    }

    public void Withdraw(decimal amount, string description = "Withdrawal")
    {
        EnsurePositive(amount);

        // AvailableFunds is virtual, so this single check works for every account type.
        if (amount > AvailableFunds)
            throw new InsufficientFundsException(amount, AvailableFunds);

        Apply(TransactionType.Withdrawal, -amount, description);
    }

    /// <summary>Moves money to another account. Both sides get a history entry.</summary>
    public void TransferTo(BankAccount destination, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (ReferenceEquals(destination, this))
            throw new InvalidOperationException("Cannot transfer to the same account.");
        EnsurePositive(amount);

        if (amount > AvailableFunds)
            throw new InsufficientFundsException(amount, AvailableFunds);

        Apply(TransactionType.TransferOut, -amount, $"Transfer to #{destination.AccountNumber}");
        destination.Apply(TransactionType.TransferIn, amount, $"Transfer from #{AccountNumber}");
    }

    public override string ToString() =>
        $"#{AccountNumber} [{AccountType}] {OwnerName} - Balance {Balance:C}";

    // ---------- Protected helpers for subclasses ----------

    /// <summary>
    /// The single place where the balance changes. Keeping it in one method guarantees every change
    /// is recorded in history and raises the right events.
    /// <paramref name="signedAmount"/> is positive for money in and negative for money out.
    /// </summary>
    protected void Apply(TransactionType type, decimal signedAmount, string description)
    {
        Balance += signedAmount;

        var transaction = new Transaction(type, signedAmount, Balance, DateTime.Now, description);
        _transactions.Add(transaction);

        // The "?." only invokes the event if at least one subscriber exists.
        TransactionCompleted?.Invoke(this, new TransactionEventArgs(transaction));

        if (Balance < LowBalanceThreshold)
            LowBalance?.Invoke(this, new LowBalanceEventArgs(Balance, LowBalanceThreshold));
    }

    private static void EnsurePositive(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
    }
}
