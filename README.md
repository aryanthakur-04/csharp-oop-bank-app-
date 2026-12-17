# OOP Bank App — Learn C# Object-Oriented Programming by Building a Bank

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![Language](https://img.shields.io/badge/language-C%23-239120)
![App type](https://img.shields.io/badge/app-console-informational)
![Tests](https://img.shields.io/badge/tests-14%20xUnit-success)

A small **console banking application** written in C# whose real purpose is teaching.
Every chapter of an Object-Oriented Programming (OOP) course — classes, constructors, events,
encapsulation, inheritance, polymorphism — shows up in this one codebase, so you can read the
concept, find it in real code, run it, and then break it on purpose to see what happens.

> **How to use this README.** Read it next to the source code. Each concept section tells you
> *what* the idea is, *where* it lives in the repository, *how* the code does it, and *why* it was
> written that way. Snippets in this README are copied from the repository. Anything that is **not**
> from the project is labelled **"Example (not from the project)"**.

---

## Table of Contents

1. [Project Introduction](#project-introduction)
2. [Getting Started](#getting-started)
3. [Project Structure](#project-structure)
4. [Application Workflow](#application-workflow)
5. [Architecture and Data Flow](#architecture-and-data-flow)
6. [Concepts Used in the Code](#concepts-used-in-the-code)
7. [Understanding Each Major Class](#understanding-each-major-class)
8. [Understanding the Banking Operations](#understanding-the-banking-operations)
9. [Code Walkthrough](#code-walkthrough)
10. [Tests](#tests)
11. [Learning Outcomes and Practice](#learning-outcomes-and-practice)
12. [Known Limitations](#known-limitations)
13. [Troubleshooting and FAQ](#troubleshooting-and-faq)
14. [License](#license)

---

## Project Introduction

### What is it?

A text-menu bank. You can create accounts, deposit, withdraw, transfer between accounts, view
transaction history, and run a "month-end" that applies interest to savings accounts and fees to
current accounts. All data lives in memory while the program runs.

### Why was it built?

OOP is easiest to learn when one example keeps growing. A bank is ideal because everybody already
understands it: an *account* has a balance, you *deposit* into it, and a *savings* account is a kind
of *account* that behaves a little differently from a *current* account. That "is a kind of" idea is
exactly what inheritance and polymorphism are about.

### Key functionalities

| # | Feature | Where it is implemented |
|---|---------|-------------------------|
| 1 | Create a Savings or Current account | `Program.CreateAccount` → `SavingsAccount` / `CurrentAccount` constructors |
| 2 | List all accounts | `Program.ListAccounts` → `Bank.Accounts` |
| 3 | Deposit money | `BankAccount.Deposit` |
| 4 | Withdraw money (with overdraft rules per account type) | `BankAccount.Withdraw` + virtual `AvailableFunds` |
| 5 | Transfer between accounts | `BankAccount.TransferTo` |
| 6 | View transaction history | `BankAccount.Transactions` → `Transaction` record |
| 7 | Month-end processing (interest / fees) | `Bank.RunMonthEnd` → each account's `MonthEnd` |
| 8 | Live notifications (events) | `TransactionCompleted` and `LowBalance` events |
| 9 | Friendly error messages | `try`/`catch` in `Program.Main`, `InsufficientFundsException` |

### Technologies

| Technology | Used for |
|-----------|----------|
| C# 12 / .NET 8 | The language and runtime |
| Console (`System.Console`) | User interface |
| xUnit | Automated tests |
| `dotnet` CLI | Build, run, test |

### What you will gain

By the end you should be able to explain, and write from scratch: classes and objects,
constructors (including chaining to a base class), properties and private fields, `abstract` /
`virtual` / `override`, events with `EventHandler<T>`, custom exceptions, and simple unit tests.

---

## Getting Started

### Prerequisites

| Requirement | Notes |
|-------------|-------|
| [.NET 8 SDK](https://dotnet.microsoft.com/download) | Check with `dotnet --version` (should print `8.x`) |
| Git | To clone the repository |
| An editor | Visual Studio 2022, VS Code (with the C# extension), or JetBrains Rider |

### Step by step

1. **Clone the repository**

   ```bash
   git clone https://github.com/aryanthakur-04/csharp-oop-bank-app-.git
   cd csharp-oop-bank-app-
   ```

   (No Git? Use GitHub's **Code → Download ZIP**, extract it, and open a terminal in that folder.)

2. **Open it in an IDE** *(optional)*
   - **Visual Studio:** open `BankApp.sln`.
   - **VS Code / Rider:** open the folder (or `BankApp.sln`).

3. **Build**

   ```bash
   dotnet build
   ```

4. **Run the application**

   ```bash
   dotnet run --project src/BankApp
   ```

   In Visual Studio, set **BankApp** as the startup project and press **F5**.

5. **Run the tests**

   ```bash
   dotnet test
   ```

### What you should see when it starts

```text
=== Bank ===
1 Create account   2 List accounts   3 Deposit   4 Withdraw
5 Transfer         6 History         7 Month-end   0 Exit
Choose an option:
```

Two demo accounts already exist (Alice's Savings #1000 with $1,000 and Bob's Current #1001 with
$250), so you can try Deposit or Withdraw immediately. Choose `2` to see them.

> **Tip:** account numbers start at 1000 on every run, so `1000` and `1001` are always Alice and Bob
> unless you create more.

---

## Project Structure

```text
csharp-oop-bank-app-/
├── BankApp.sln                      Solution file (groups the two projects)
├── src/
│   └── BankApp/
│       ├── BankApp.csproj           Console project (net8.0)
│       ├── Program.cs               Entry point and text menu
│       ├── Models/
│       │   ├── BankAccount.cs       Abstract base class: the heart of the project
│       │   ├── SavingsAccount.cs    Derived class: interest, no overdraft
│       │   ├── CurrentAccount.cs    Derived class: overdraft and monthly fee
│       │   ├── Transaction.cs       Immutable record of one balance change
│       │   └── TransactionType.cs   Enum of transaction kinds
│       ├── Events/
│       │   └── TransactionEventArgs.cs   Data carried by the two account events
│       ├── Exceptions/
│       │   └── InsufficientFundsException.cs   Custom business-rule error
│       └── Services/
│           └── Bank.cs              Holds all accounts, runs month-end
└── tests/
    └── BankApp.Tests/
        ├── BankApp.Tests.csproj     xUnit test project (references BankApp)
        └── BankAccountTests.cs      14 tests
```

### Who does what

| File | Type(s) inside | Responsibility | Talks to |
|------|----------------|----------------|----------|
| `Program.cs` | `Program` (static class) | Show menu, read input, call the bank and accounts, print results and event messages | `Bank`, every account, event handlers |
| `Models/BankAccount.cs` | `BankAccount` (abstract) | All shared account behaviour: balance, history, deposit, withdraw, transfer, event raising | `Transaction`, `TransactionEventArgs`, `InsufficientFundsException` |
| `Models/SavingsAccount.cs` | `SavingsAccount` | Savings rules: interest at month-end | inherits `BankAccount` |
| `Models/CurrentAccount.cs` | `CurrentAccount` | Current rules: overdraft and fee | inherits `BankAccount` |
| `Models/Transaction.cs` | `Transaction` (record) | One history entry | created by `BankAccount.Apply` |
| `Models/TransactionType.cs` | `TransactionType` (enum) | Names the kinds of entries | used by `Transaction` and accounts |
| `Events/TransactionEventArgs.cs` | `TransactionEventArgs`, `LowBalanceEventArgs` | Payloads delivered to event subscribers | raised by `BankAccount`, received by `Program` |
| `Exceptions/InsufficientFundsException.cs` | `InsufficientFundsException` | Signals "not enough money" | thrown by `BankAccount`, caught in `Program` |
| `Services/Bank.cs` | `Bank` | Stores accounts by number, looks them up, runs month-end for all | `BankAccount` |

---

## Application Workflow

### From launch to exit

```mermaid
flowchart TD
    A["Start: Main"] --> B["Set culture to en-US"]
    B --> C["SeedDemoAccounts: create Alice and Bob"]
    C --> D["PrintMenu"]
    D --> E["Read a line"]
    E --> F{"Input ended?"}
    F -- "Yes" --> Z["Print Goodbye and stop"]
    F -- "No" --> G{"Which option?"}
    G -- "1" --> H1["CreateAccount"]
    G -- "2" --> H2["ListAccounts"]
    G -- "3" --> H3["Deposit"]
    G -- "4" --> H4["Withdraw"]
    G -- "5" --> H5["Transfer"]
    G -- "6" --> H6["ShowHistory"]
    G -- "7" --> H7["Bank.RunMonthEnd"]
    G -- "0" --> Z
    G -- "other" --> H8["Print Unknown option"]
    H1 --> D
    H2 --> D
    H3 --> D
    H4 --> D
    H5 --> D
    H6 --> D
    H7 --> D
    H8 --> D
```

**Reading the diagram:** the program is one loop. It prints the menu, reads a choice, performs one
action, and returns to the menu. It only leaves the loop when you choose `0` (or when input runs
out, for example when you pipe a file into the program).

### A real session

This is actual output (menu lines trimmed; `>` marks your input):

```text
> 2
#1000 [Savings] Alice - Balance $1,000.00
#1001 [Current] Bob - Balance $250.00

> 4   (account 1001, amount 700)
  [event] #1001: Withdrawal -$700.00
  [warning] Account #1001 balance -$450.00 is below $100.00

> 4   (account 1001, amount 500)
Declined: Cannot withdraw $500.00; only $50.00 is available.

> 7
  [event] #1000: Interest $2.50
  [event] #1001: Fee -$5.00
  [warning] Account #1001 balance -$455.00 is below $100.00
Month-end processed for all accounts.

> 6   (account 1001)
2026-12-17 07:08:15 | Deposit     |    $250.00 | Balance    $250.00 | Opening balance
2026-12-17 07:08:15 | Withdrawal  |   -$700.00 | Balance   -$450.00 | Withdrawal
2026-12-17 07:08:15 | Fee         |     -$5.00 | Balance   -$455.00 | Monthly account fee
```

Notice what this shows:

- Bob's *current* account allowed a $700 withdrawal on a $250 balance (a $500 overdraft limit → $750 available).
- The second withdrawal was refused because only $50 of overdraft remained.
- Month-end gave Alice interest and charged Bob a fee: **one call, two different behaviours**. That is polymorphism, covered below.

---

## Architecture and Data Flow

### Layers

```mermaid
flowchart LR
    U["User at the keyboard"] --> P["Program.cs: console UI"]
    P --> S["Bank: account registry"]
    P --> M["Account objects: BankAccount, SavingsAccount, CurrentAccount"]
    S --> M
    M --> T["Transaction records"]
    M -. "raises events" .-> P
    M -. "throws exceptions" .-> P
```

| Layer | Files | Rule of thumb |
|-------|-------|---------------|
| UI | `Program.cs` | Reads and prints. Contains **no** banking rules. |
| Service | `Services/Bank.cs` | Knows *which* accounts exist. |
| Domain (models) | `Models/*`, `Events/*`, `Exceptions/*` | Contains **all** banking rules. |

**Why separate them?** Because the rules (domain) can then be tested without a keyboard or screen —
see [Tests](#tests) — and a different UI (web, GUI) could reuse the same models unchanged.

### Data flow for a deposit

```mermaid
flowchart LR
    I["Typed text: 1000 and 50"] --> PA["TryParse into int and decimal"]
    PA --> F["Bank.Find returns the account"]
    F --> D["Deposit amount"]
    D --> AP["Apply: balance changes, Transaction created"]
    AP --> H["Stored in the private history list"]
    AP --> EV["Events raised"]
    EV --> O["Handlers print to the console"]
```

---

## Concepts Used in the Code

> Each concept below follows the same pattern: **What → Why → Where → Code → What happens → Why this way → What if it changed.**

### Concept map

| Concept | Used? | Main location |
|---------|:----:|---------------|
| Classes and objects | Yes | all of `Models/` |
| Constructors | Yes | `BankAccount`, `SavingsAccount`, `CurrentAccount` |
| Fields and properties | Yes | `BankAccount` |
| Encapsulation and access modifiers | Yes | `BankAccount` |
| Inheritance | Yes | `SavingsAccount`, `CurrentAccount` |
| Abstraction (abstract class) | Yes | `BankAccount` |
| Polymorphism (`virtual`, `abstract`, `override`) | Yes | `AvailableFunds`, `MonthEnd`, `AccountType` |
| Events and delegates | Yes | `BankAccount`, `Program` |
| Methods | Yes | everywhere |
| Collections | Yes | `Bank`, `BankAccount` |
| Conditionals | Yes | `if`, `switch`, switch expression, `?:` |
| Loops | Yes | `Program.Main`, `Bank.RunMonthEnd`, `ShowHistory` |
| Exception handling | Yes | `Program.Main`, `InsufficientFundsException` |
| Namespaces | Yes | every file |
| Static members | Yes | `_nextAccountNumber`, `Program`, `Bank` field |
| Records and enums | Yes | `Transaction`, `TransactionType` |
| **Interfaces** | **No** (only *consumed*, e.g. `IReadOnlyList`) | see [future ideas](#possible-future-enhancements) |

---

### 1. Classes and Objects

**What.** A *class* is a blueprint; an *object* is one thing built from that blueprint. The class
`SavingsAccount` describes what every savings account has and does. `new SavingsAccount("Alice", 1000m)`
creates one real account in memory.

**Why useful.** Bundling data (balance) with the operations on it (deposit) keeps related code
together, and lets you make as many independent accounts as you like.

**Where.** Classes: `BankAccount`, `SavingsAccount`, `CurrentAccount`, `Bank`, `Program`. Objects are
created in `Program.SeedDemoAccounts` and `Program.CreateAccount`.

```csharp
private static void SeedDemoAccounts()
{
    AddWithSubscriptions(new SavingsAccount("Alice", 1000m));
    AddWithSubscriptions(new CurrentAccount("Bob", 250m));
}
```

**What happens.** `new` allocates a fresh object and runs its constructor. Alice and Bob are two
separate objects of two different classes. Changing Alice's balance never touches Bob's.

**Why this way.** Creating objects in one small method keeps `Main` readable.

**What if changed?** If you add a third `new SavingsAccount("Cara", 50m)` line, a third independent account appears with number 1002.

---

### 2. Constructors

**What.** A constructor is special code that runs when an object is created. Its job is to put the
object into a valid starting state.

**Where.** `BankAccount` (protected), `SavingsAccount`, `CurrentAccount`.

```csharp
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
```

**Line by line.**

1. `protected` — only the class itself and its subclasses can call this constructor. Nobody can write `new BankAccount(...)` because the class is abstract anyway; `protected` makes that intent explicit.
2. `decimal openingBalance = 0m` — an *optional parameter*: if the caller omits it, it is 0.
3. The two `if` statements are **guard clauses**: reject invalid input immediately, before any state is set, so an invalid account can never exist.
4. `_nextAccountNumber++` — takes the current number, then increases the shared counter (see [Static members](#16-static-members)).
5. `Deposit(...)` for the opening balance — reusing `Deposit` means the opening money appears in the history *and* follows the same rules.

**Constructor chaining** in the subclass:

```csharp
public SavingsAccount(string ownerName, decimal openingBalance = 0m, decimal annualInterestRate = 0.03m)
    : base(ownerName, openingBalance)
{
    if (annualInterestRate < 0)
        throw new ArgumentOutOfRangeException(nameof(annualInterestRate));
    AnnualInterestRate = annualInterestRate;
}
```

`: base(ownerName, openingBalance)` runs the **parent** constructor first, so owner/number/opening
balance are handled in exactly one place. The subclass only adds what is special to it.

**What if changed?** Remove `: base(...)` and the code will not compile, because `BankAccount` has no
parameterless constructor. C# forces you to say how the parent part is built.

---

### 3. Fields and Properties

**What.** A *field* is a variable that belongs to an object. A *property* is a controlled doorway to
data — it looks like a field to callers but can restrict or validate access.

**Where.** `BankAccount`.

```csharp
private decimal _balance;
private readonly List<Transaction> _transactions = new();

public int AccountNumber { get; }
public string OwnerName { get; }

public decimal Balance
{
    get => _balance;
    private set => _balance = value;
}

public decimal LowBalanceThreshold { get; set; } = 100m;
```

| Member | Kind | Who can read | Who can write |
|--------|------|--------------|---------------|
| `_balance` | private field | this class | this class |
| `Balance` | property | everyone | **only this class** (`private set`) |
| `AccountNumber`, `OwnerName` | get-only properties | everyone | only the constructor |
| `LowBalanceThreshold` | auto property | everyone | everyone |

**Why this way.** Money is sensitive: balance must change only through `Deposit`/`Withdraw`/etc. so
every change is recorded. `LowBalanceThreshold` is just a setting, so a public setter is fine.

**What if changed?** Making the `Balance` setter public would let any code write
`account.Balance = 1_000_000m` and bypass history and events. That is the problem encapsulation prevents.

---

### 4. Access Modifiers

| Modifier | Meaning | Examples in this project |
|----------|---------|--------------------------|
| `public` | Anyone can use it | `Deposit`, `Withdraw`, `Balance` (getter) |
| `private` | Only this class | `_balance`, `_transactions`, `EnsurePositive` |
| `protected` | This class and subclasses | `BankAccount` constructor, `Apply` |

`Apply` being `protected` is deliberate: subclasses (e.g. `SavingsAccount.MonthEnd`) need it to add
interest, but outside code must not be able to alter balances arbitrarily.

---

### 5. Encapsulation

**What.** Hiding an object's internal data and exposing only safe operations. Think of an ATM: you
press buttons; you cannot reach into the cash drawer.

**Where.** `BankAccount`.

```csharp
public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();
```

**What happens.** The real list `_transactions` is private. Outside code receives a *read-only view*:
it can read entries but cannot call `Add` or `Remove`. History cannot be forged.

**Single choke-point.** Every balance change goes through one method:

```csharp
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
```

**Why this way.** Because *only* `Apply` changes the balance, it is impossible to change money
without also writing history and raising events. One place to get right, one place to debug.

---

### 6. Methods

**What.** Named blocks of reusable code. In this project, short focused methods do one job each.

```csharp
public void Deposit(decimal amount, string description = "Deposit")
{
    EnsurePositive(amount);
    Apply(TransactionType.Deposit, amount, description);
}
```

`Deposit` is deliberately tiny: validate, then delegate. `EnsurePositive` is a private helper reused by
`Deposit`, `Withdraw` and `TransferTo`, so the "amount must be positive" rule exists exactly once
(the **DRY** principle — Don't Repeat Yourself).

---

### 7. Inheritance

**What.** A class can be built on another class and automatically get all of its members. It models an
"is a" relationship: a savings account **is a** bank account.

**Where.** `SavingsAccount : BankAccount` and `CurrentAccount : BankAccount`.

```mermaid
classDiagram
    BankAccount <|-- SavingsAccount
    BankAccount <|-- CurrentAccount
    class BankAccount {
        <<abstract>>
    }
    class SavingsAccount
    class CurrentAccount
```

```csharp
public class SavingsAccount : BankAccount
```

**What happens.** `SavingsAccount` never declares `Deposit`, `Withdraw`, `Balance` or the events, yet
`alice.Deposit(50m)` works — they are inherited. Each subclass is therefore very short: it contains only
what makes it *different*.

**Why this way.** Without inheritance, deposit/withdraw/transfer/history/events would be copied into
both classes; a bug fix would have to be made twice.

**What if changed?** If you added a third type, say `StudentAccount : BankAccount`, it would get all
shared behaviour for free and only need its own rules.

---

### 8. Abstraction

**What.** Showing *what* something does while hiding *how*. An `abstract` class is a half-finished
blueprint that cannot be instantiated; it exists to be inherited.

```csharp
public abstract class BankAccount
...
    public abstract string AccountType { get; }
...
    public abstract void MonthEnd();
```

**What happens.**

- `new BankAccount(...)` will not compile: "there is no such thing as just a bank account"; it must be a savings or current one.
- `abstract` members have **no body** and every subclass **must** implement them. If you forget `MonthEnd` in a new subclass, the compiler stops you.

**Why this way.** Month-end is meaningful for every account but has no sensible *default* — interest
and fees are different things — so the base class demands an answer instead of guessing.

The `Bank` class and menu also demonstrate abstraction from the caller's side: `Program` calls
`account.Deposit(...)` without knowing about `Apply`, history lists or events.

---

### 9. Polymorphism

**What.** "Many forms": the same call does different things depending on the real type of the object.

**Where.** Three places.

**(a) `AvailableFunds` — `virtual` + `override`** (base has a default, subclass may change it):

```csharp
// BankAccount.cs
public virtual decimal AvailableFunds => Balance;

// CurrentAccount.cs
public override decimal AvailableFunds => Balance + OverdraftLimit;
```

**(b) `MonthEnd` — `abstract` + `override`** (each subclass must supply its own):

```csharp
// SavingsAccount.cs
public override void MonthEnd()
{
    decimal interest = Math.Round(Balance * AnnualInterestRate / 12m, 2);
    if (interest > 0)
        Apply(TransactionType.Interest, interest, "Monthly interest");
}

// CurrentAccount.cs
public override void MonthEnd()
{
    if (MonthlyFee > 0)
        Apply(TransactionType.Fee, -MonthlyFee, "Monthly account fee");
}
```

**(c) The payoff — one loop, different behaviour** (`Bank.cs`):

```csharp
public void RunMonthEnd()
{
    foreach (var account in _accounts.Values)
        account.MonthEnd();
}
```

```mermaid
flowchart TD
    L["foreach account in the Bank: account.MonthEnd"] --> Q{"What is the real type of this object?"}
    Q -- "SavingsAccount" --> S["Add interest: balance times rate divided by 12"]
    Q -- "CurrentAccount" --> C["Charge the monthly fee"]
```

**What happens.** The loop variable is typed `BankAccount`, but at run time C# looks at the actual
object and calls *its* `MonthEnd`. The loop never needs an `if (account is SavingsAccount)`.

**Why this way.** Adding a new account type requires **no change** to `Bank.RunMonthEnd`; the loop
just works. This is the biggest practical benefit of polymorphism.

Also, `Withdraw` uses polymorphism invisibly: it checks `amount > AvailableFunds`, and that one line is
correct for both account types because `AvailableFunds` is virtual.

**What if changed?** If you remove `override` from `CurrentAccount.AvailableFunds`, the compiler
warns that you are hiding the member, and withdrawals from Bob's account would be limited to his
plain balance — the overdraft stops working.

---

### 10. Events and Event Handlers

**What.** An event lets an object *announce* that something happened, without knowing or caring who is
listening (the **observer pattern**). Other code *subscribes* a method (the *handler*) to run when
the event is raised.

**Where.**

| Role | File | Code |
|------|------|------|
| Publisher declares events | `BankAccount.cs` | `public event EventHandler<TransactionEventArgs>? TransactionCompleted;` |
| Event data | `Events/TransactionEventArgs.cs` | `TransactionEventArgs`, `LowBalanceEventArgs` |
| Subscriber | `Program.cs` | `account.TransactionCompleted += OnTransactionCompleted;` |
| Handler | `Program.cs` | `OnTransactionCompleted`, `OnLowBalance` |

```csharp
// Subscribing (Program.cs)
account.TransactionCompleted += OnTransactionCompleted;
account.LowBalance += OnLowBalance;

// Handler (Program.cs)
private static void OnTransactionCompleted(object? sender, TransactionEventArgs e) =>
    Console.WriteLine($"  [event] #{((BankAccount)sender!).AccountNumber}: {e.Transaction.Type} {e.Transaction.Amount:C}");
```

**Line by line.**

- `EventHandler<TransactionEventArgs>` is a built-in *delegate type* (a variable that holds a method). Its signature is always `(object? sender, TEventArgs e)`.
- `+=` adds a handler; you can add many.
- `TransactionCompleted?.Invoke(this, ...)` raises the event. `?.` skips the call if nobody subscribed (otherwise it would throw a `NullReferenceException`).
- `sender` is the account that raised it (`this`), so the handler can tell *which* account it was.

```mermaid
sequenceDiagram
    participant P as Program
    participant A as BankAccount
    P->>A: account.TransactionCompleted += OnTransactionCompleted
    Note over P,A: Subscribed once, when the account is added
    P->>A: Deposit(50)
    A->>A: Apply changes balance and records history
    A-->>P: raises TransactionCompleted
    P->>P: OnTransactionCompleted prints a line
```

**Why this way.** The account never calls `Console.WriteLine`. It could be reused in a web app,
where a handler might send an email instead. The account stays ignorant of the UI.

**What if changed?** If you skip the `+=` lines, everything still works — you just stop seeing the
`[event]` and `[warning]` messages.

---

### 11. Collections

| Collection | File | Purpose | Why this one |
|------------|------|---------|--------------|
| `Dictionary<int, BankAccount>` | `Bank.cs` | Find an account by its number | Lookup by key is very fast, no scanning |
| `List<Transaction>` | `BankAccount.cs` | Ordered history | Grows as transactions occur; order is preserved |
| `IReadOnlyList<Transaction>` | `BankAccount.cs` | Safe public view of the history | Callers can read but not modify |
| `IEnumerable<BankAccount>` | `Bank.Accounts` | Lets the UI loop over accounts | Exposes iteration without exposing the dictionary |

```csharp
public BankAccount? Find(int accountNumber) =>
    _accounts.TryGetValue(accountNumber, out var account) ? account : null;
```

`TryGetValue` returns `true`/`false` instead of throwing when the key is missing; the result is
`null` for an unknown number (the `?` after `BankAccount` documents that it may be null).
`Program.RequireAccount` turns that `null` into a friendly message.

---

### 12. Conditional Statements

| Form | Where | Purpose |
|------|-------|---------|
| `if` guard clauses | constructors, `EnsurePositive`, `Withdraw` | Reject invalid input early |
| `switch` statement | `Program.Main` | Choose the menu action |
| `switch` **expression** | `Program.CreateAccount` | Choose which object to create |
| `?:` ternary | `Bank.Find` | Return account or null |

```csharp
BankAccount account = kind switch
{
    "S" => new SavingsAccount(owner, opening),
    "C" => new CurrentAccount(owner, opening),
    _ => throw new ArgumentException("Type must be S or C.")
};
```

A switch *expression* produces a value. Note the declared type is `BankAccount` while the branches
create different subclasses — inheritance and polymorphism at work. `_` is the "anything else" case.

---

### 13. Loops

| Loop | Where | Purpose |
|------|-------|---------|
| `while (running)` | `Program.Main` | Keep showing the menu until Exit |
| `foreach` | `Bank.RunMonthEnd` | Visit every account |
| `foreach` | `Program.ListAccounts`, `ShowHistory` | Print every account / transaction |

```csharp
bool running = true;
while (running)
{
    PrintMenu();
    ...
    case "0": running = false; break;
}
```

Choosing `0` sets `running` to `false`; the loop condition is checked again and the loop ends. The
`if (rawChoice is null) break;` line is a second exit for when the input stream ends.

---

### 14. Exception Handling

**What.** Exceptions are how code reports "something went wrong that I can't handle here".
`throw` raises one; `try`/`catch` handles it.

**Custom exception** (`Exceptions/InsufficientFundsException.cs`):

```csharp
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
```

**Throwing** (`BankAccount.Withdraw`):

```csharp
if (amount > AvailableFunds)
    throw new InsufficientFundsException(amount, AvailableFunds);
```

**Catching** (`Program.Main`):

```csharp
catch (InsufficientFundsException ex) { Console.WriteLine($"Declined: {ex.Message}"); }
catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

**What happens.** The account throws; execution jumps out of `Withdraw` straight to the matching
`catch` in `Main`; a message is printed; the `while` loop continues. The program does **not** crash.

**Why this way.**

- The *model* decides **when** something is an error; the *UI* decides **how to show it**.
- A custom type lets `Program` catch *only* the "not enough money" case and word it as "Declined".
- `when (...)` is an **exception filter**: it catches only argument/invalid-operation errors, so unexpected bugs are not silently swallowed.

```mermaid
flowchart TD
    A["Menu action runs inside try"] --> B{"Something throws?"}
    B -- "No" --> OK["Result printed, back to the menu"]
    B -- "InsufficientFundsException" --> D["Print Declined plus message"]
    B -- "ArgumentException or InvalidOperationException" --> E["Print Error plus message"]
    B -- "Any other exception" --> X["Not caught: the program stops with a stack trace"]
    D --> M["Back to the menu"]
    E --> M
```

> **Note:** other exception types are intentionally left uncaught, so genuine bugs are visible
> instead of hidden.

---

### 15. Namespaces

Namespaces group related types and avoid name clashes. This project uses **file-scoped** namespaces
(one line, no extra indentation):

```csharp
namespace BankApp.Models;
```

| Namespace | Contents |
|-----------|----------|
| `BankApp` | `Program` |
| `BankApp.Models` | accounts, `Transaction`, `TransactionType` |
| `BankApp.Events` | event argument classes |
| `BankApp.Exceptions` | custom exception |
| `BankApp.Services` | `Bank` |

`using BankApp.Models;` at the top of a file lets you write `SavingsAccount` instead of
`BankApp.Models.SavingsAccount`. Folder names and namespaces match by convention.

---

### 16. Static Members

A `static` member belongs to the **class itself**, not to any one object.

```csharp
private static int _nextAccountNumber = 1000;
...
AccountNumber = _nextAccountNumber++;
```

All accounts share this single counter. Each new account takes the next number, which is how Alice gets
1000 and Bob 1001. If the field were *not* static, every account would have its own counter starting at
1000 and every account would be #1000.

Other statics: `Program` is a `static class` (it only holds methods and cannot be instantiated), and
`Program.Bank` is a `static readonly` field — one bank shared by all menu methods.

---

### 17. Records and Enums

```csharp
public sealed record Transaction(
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTime Timestamp,
    string Description)
```

A **record** is a compact class for *data that never changes*. One line declares the properties, the
constructor, equality, and a readable `ToString`. A transaction is history; history must not be edited, so
immutability is exactly right.

```csharp
public enum TransactionType
{
    Deposit,
    Withdrawal,
    Interest,
    Fee,
    TransferIn,
    TransferOut
}
```

An **enum** is a fixed list of named choices. It is safer than strings such as `"deposit"` because a typo
is a compile error, not a silent bug.

---

### 18. Other C# features you will notice

| Feature | Example | Note |
|---------|---------|------|
| Optional parameters | `decimal openingBalance = 0m` | Caller may omit them |
| `nameof(...)` | `nameof(amount)` | Refactor-safe parameter names in errors |
| String interpolation | `$"#{AccountNumber} [{AccountType}]"` | Readable formatting; `:C` formats as currency |
| `decimal` type | all money values | Exact decimal arithmetic; never use `double` for money |
| Nullable reference types | `BankAccount?`, `string?` | Compiler tracks where `null` is possible |
| Expression-bodied members | `public override string AccountType => "Savings";` | One-line members |
| `ArgumentNullException.ThrowIfNull` | `Bank.AddAccount` | Built-in null guard |

---

## Understanding Each Major Class

### Class diagram

```mermaid
classDiagram
    class BankAccount {
        <<abstract>>
        -int _nextAccountNumber$
        -decimal _balance
        -List~Transaction~ _transactions
        +int AccountNumber
        +string OwnerName
        +decimal Balance
        +decimal LowBalanceThreshold
        +IReadOnlyList~Transaction~ Transactions
        +string AccountType*
        +decimal AvailableFunds
        +Deposit(amount, description)
        +Withdraw(amount, description)
        +TransferTo(destination, amount)
        +MonthEnd()*
        #Apply(type, signedAmount, description)
    }
    class SavingsAccount {
        +decimal AnnualInterestRate
        +MonthEnd()
    }
    class CurrentAccount {
        +decimal OverdraftLimit
        +decimal MonthlyFee
        +decimal AvailableFunds
        +MonthEnd()
    }
    class Bank {
        -Dictionary accounts
        +AddAccount(account)
        +Find(accountNumber)
        +RunMonthEnd()
    }
    class Transaction {
        <<record>>
        +TransactionType Type
        +decimal Amount
        +decimal BalanceAfter
        +DateTime Timestamp
        +string Description
    }
    class TransactionType {
        <<enumeration>>
    }
    class InsufficientFundsException
    class TransactionEventArgs
    class LowBalanceEventArgs
    BankAccount <|-- SavingsAccount
    BankAccount <|-- CurrentAccount
    Bank o-- BankAccount : holds many
    BankAccount *-- Transaction : keeps history
    Transaction --> TransactionType
    BankAccount ..> InsufficientFundsException : throws
    BankAccount ..> TransactionEventArgs : raises with
    BankAccount ..> LowBalanceEventArgs : raises with
```

**Reading it:** the triangle arrow means "inherits from". The diamond lines mean "has": the `Bank` *holds*
many accounts; each account *owns* its transactions. Dotted arrows are "uses". `*` marks abstract members and `$` a static one.

### `BankAccount` (abstract) — `Models/BankAccount.cs`

| Aspect | Details |
|--------|---------|
| Purpose | Everything every account has in common |
| Fields | `_balance`, `_transactions`, static `_nextAccountNumber` |
| Properties | `AccountNumber`, `OwnerName`, `Balance` (private set), `LowBalanceThreshold`, `Transactions`, `AvailableFunds` (virtual), `AccountType` (abstract) |
| Constructor | `protected BankAccount(string ownerName, decimal openingBalance = 0m)` — validates, assigns number, records opening deposit |
| Methods | `Deposit`, `Withdraw`, `TransferTo`, `ToString`, protected `Apply`, private `EnsurePositive`, abstract `MonthEnd` |
| Events | `TransactionCompleted`, `LowBalance` |
| Collaborates with | `Transaction`, event-arg classes, `InsufficientFundsException` |

### `SavingsAccount` — `Models/SavingsAccount.cs`

| Aspect | Details |
|--------|---------|
| Purpose | An account that grows by interest and may not be overdrawn |
| Property | `AnnualInterestRate` (default `0.03m`, i.e. 3%) |
| Constructor | `(ownerName, openingBalance = 0m, annualInterestRate = 0.03m)` → `base(...)` |
| Overrides | `AccountType` → `"Savings"`; `MonthEnd` → adds `Balance × rate ÷ 12`, rounded to 2 decimals |
| Overdraft | None — inherits `AvailableFunds = Balance` |

### `CurrentAccount` — `Models/CurrentAccount.cs`

| Aspect | Details |
|--------|---------|
| Purpose | An everyday account that may go negative and pays a fee |
| Properties | `OverdraftLimit` (default 500), `MonthlyFee` (default 5) |
| Constructor | `(ownerName, openingBalance = 0m, overdraftLimit = 500m, monthlyFee = 5m)` → `base(...)` |
| Overrides | `AccountType` → `"Current"`; `AvailableFunds` → `Balance + OverdraftLimit`; `MonthEnd` → charges the fee |

### `Bank` — `Services/Bank.cs`

| Aspect | Details |
|--------|---------|
| Purpose | Registry of all accounts |
| Field | `Dictionary<int, BankAccount>` keyed by account number |
| Members | `Accounts`, `AddAccount`, `Find`, `RunMonthEnd` |
| Why it exists | Gives `Program` one object to ask "find account 1001" and "run month-end", instead of managing a loose collection |

### `Transaction` and `TransactionType`

`Transaction` is an immutable record (type, signed amount, balance after, timestamp, description).
`BankAccount.Apply` creates one for **every** balance change. `ToString` formats it as a history line.

### `InsufficientFundsException`

Carries `Requested` and `Available` plus a ready-made message. Thrown by `Withdraw` and `TransferTo`.

### `TransactionEventArgs` and `LowBalanceEventArgs`

Small data holders derived from `EventArgs`. They are the "envelope" delivered to event handlers.

### `Program` — `Program.cs`

| Method | Role |
|--------|------|
| `Main` | Menu loop and top-level error handling |
| `SeedDemoAccounts` | Creates Alice and Bob |
| `AddWithSubscriptions` | Subscribes handlers, then registers with the bank |
| `CreateAccount`, `ListAccounts`, `Deposit`, `Withdraw`, `Transfer`, `ShowHistory` | One method per menu option |
| `RequireAccount`, `PromptAmount`, `Prompt`, `ReadInput` | Input helpers |
| `OnTransactionCompleted`, `OnLowBalance` | Event handlers |

---

## Understanding the Banking Operations

### Create an account (menu 1)

| Question | Answer |
|----------|--------|
| What does it do? | Builds a Savings or Current account and registers it |
| Handled by | `Program.CreateAccount` |
| Objects involved | `SavingsAccount`/`CurrentAccount`, `Bank` |
| Expected output | e.g. `Created: #1002 [Savings] Cara - Balance $200.00` |

```mermaid
sequenceDiagram
    actor U as User
    participant P as Program
    participant A as New account object
    participant B as Bank
    U->>P: owner, type S or C, opening balance
    P->>A: new SavingsAccount or new CurrentAccount
    A->>A: base constructor validates and assigns the number
    P->>A: subscribe to the two events
    P->>B: AddAccount
    P-->>U: Created: account details
```

Invalid type (anything but S/C), blank name, or a negative amount raises an `ArgumentException`
(or subclass), which `Main` catches and prints as `Error: ...`.

### Deposit (menu 3)

| Question | Answer |
|----------|--------|
| Handled by | `Program.Deposit` → `BankAccount.Deposit` → `Apply` |
| Rules | Amount must be greater than zero |
| Output | `[event] #1000: Deposit $50.00` |

```mermaid
sequenceDiagram
    actor U as User
    participant P as Program
    participant B as Bank
    participant A as BankAccount
    U->>P: account number and amount
    P->>B: Find(number)
    B-->>P: account
    P->>A: Deposit(amount)
    A->>A: EnsurePositive
    A->>A: Apply: add to balance and record Transaction
    A-->>P: event TransactionCompleted
    P-->>U: prints the event line
```

### Withdraw (menu 4)

| Question | Answer |
|----------|--------|
| Handled by | `BankAccount.Withdraw` |
| Rules | Amount > 0 **and** amount ≤ `AvailableFunds` |
| Savings | Available = balance |
| Current | Available = balance + overdraft limit |
| Output | success: `[event] ... Withdrawal -$X`; failure: `Declined: Cannot withdraw $X; only $Y is available.` |

```mermaid
flowchart TD
    S["Withdraw amount"] --> P{"Amount greater than 0?"}
    P -- "No" --> E1["ArgumentOutOfRangeException"]
    P -- "Yes" --> F{"Amount at most AvailableFunds?"}
    F -- "No" --> E2["InsufficientFundsException"]
    F -- "Yes" --> OK["Apply with negative amount"]
    OK --> EV["Raise TransactionCompleted"]
    EV --> LB{"Balance below threshold?"}
    LB -- "Yes" --> W["Raise LowBalance"]
    LB -- "No" --> Done["Done"]
    W --> Done
```

> `AvailableFunds` is virtual — see [Polymorphism](#9-polymorphism). That is why the same
> `if` works for both account types.

### Transfer (menu 5)

| Question | Answer |
|----------|--------|
| Handled by | `BankAccount.TransferTo(destination, amount)` |
| Rules | Destination not null, not the same account, amount > 0, amount ≤ source's `AvailableFunds` |
| Effect | Source records `TransferOut`, destination records `TransferIn` |

```mermaid
sequenceDiagram
    participant P as Program
    participant S as Source account
    participant D as Destination account
    P->>S: TransferTo(D, amount)
    S->>S: validate: not same account, positive, enough funds
    S->>S: Apply TransferOut with negative amount
    S->>D: Apply TransferIn with positive amount
    Note over S,D: Both sides get a history line and raise events
```

Checks happen **before** either balance changes, so a failed transfer leaves both accounts untouched
(there is a unit test for this). Interesting detail: `destination.Apply(...)` is `protected`, yet
`BankAccount` code may call it on *another* `BankAccount` — protected access applies within the class's own code.

### View history (menu 6)

`Program.ShowHistory` loops over `account.Transactions` and prints each `Transaction.ToString()` — see
the sample session above. Columns: timestamp, type, signed amount, balance after, description.

### List accounts (menu 2)

`Program.ListAccounts` loops through `Bank.Accounts`, printing `BankAccount.ToString()`:
`#1000 [Savings] Alice - Balance $1,000.00`. `AccountType` inside it is polymorphic.

### Month-end (menu 7)

`Bank.RunMonthEnd` loops over all accounts calling `MonthEnd()`.

| Account | Effect | Worked example |
|---------|--------|----------------|
| Savings | interest = round(balance × annual rate ÷ 12, 2) | $1,000 × 0.03 ÷ 12 = **$2.50** |
| Current | fee = `MonthlyFee` | **-$5.00** |

---

## Code Walkthrough

Follow one deposit from keypress to output.

1. **Execution begins** at `Program.Main`. It sets the culture, calls `SeedDemoAccounts`, and enters the `while` loop.
2. **Objects are created.** `SeedDemoAccounts` calls `new SavingsAccount("Alice", 1000m)`. C# runs `SavingsAccount`'s constructor, which first runs `BankAccount`'s constructor (via `: base(...)`). That assigns number 1000 and calls `Deposit(1000m, "Opening balance")`, so Alice's history already has one entry.
3. **Wiring.** `AddWithSubscriptions` attaches the two handlers to the account's events and stores the account in `Bank`'s dictionary.
4. **You type `3`.** The `switch` in `Main` calls `Deposit()` (the *Program* method).
5. **Input.** `RequireAccount("Account number")` reads the line, `int.TryParse` converts it, `Bank.Find` fetches the object. `PromptAmount` reads and converts the amount with `decimal.TryParse`.
6. **Domain call.** The `BankAccount.Deposit` method runs `EnsurePositive`, then `Apply`.
7. **State change.** `Apply` updates the balance, builds a `Transaction`, adds it to the private list.
8. **Notification.** `Apply` raises `TransactionCompleted`. Control jumps to `Program.OnTransactionCompleted`, which prints the `[event]` line, then returns to `Apply`, then back to the menu loop.
9. **Errors** at any step throw an exception that unwinds to the `catch` in `Main`.

```mermaid
flowchart LR
    Main --> Deposit_P["Program.Deposit"]
    Deposit_P --> Require["RequireAccount"]
    Require --> Find["Bank.Find"]
    Deposit_P --> Prompt["PromptAmount"]
    Deposit_P --> Deposit_A["BankAccount.Deposit"]
    Deposit_A --> Ensure["EnsurePositive"]
    Deposit_A --> Apply["Apply"]
    Apply --> Handler["OnTransactionCompleted"]
```

### Suggested reading order for the source

1. `Models/TransactionType.cs`, `Models/Transaction.cs` — the simplest types.
2. `Models/BankAccount.cs` — read top to bottom; this is the core.
3. `Models/SavingsAccount.cs` then `Models/CurrentAccount.cs` — notice how short they are.
4. `Events/` and `Exceptions/`.
5. `Services/Bank.cs`.
6. `Program.cs`.
7. `tests/BankApp.Tests/BankAccountTests.cs` — executable examples of the rules.

---

## Tests

Run all tests:

```bash
dotnet test
```

The 14 tests in `tests/BankApp.Tests/BankAccountTests.cs` follow the *Arrange – Act – Assert* pattern.

| Concept tested | Tests |
|----------------|-------|
| Constructors | opening balance recorded; blank owner / negative balance rejected; unique account numbers |
| Encapsulation | deposit/withdraw update balance and history; non-positive amounts rejected |
| Inheritance and polymorphism | savings cannot overdraw; current uses overdraft up to its limit; month-end differs by type; `Bank.RunMonthEnd` applies to all |
| Transfers | money moves and both sides are recorded; a failed transfer changes nothing; self-transfer rejected |
| Events | `TransactionCompleted` raised for each change; `LowBalance` raised only below the threshold |

A tiny taste of how a test reads (this is from the project):

```csharp
[Fact]
public void Savings_CannotOverdraw()
{
    var account = new SavingsAccount("Alice", 100m);
    Assert.Throws<InsufficientFundsException>(() => account.Withdraw(100.01m));
}
```

> Because the rules live in the model classes and not in `Program`, they can be tested without
> typing into a console. That is a direct payoff of the layered design.

---

## Learning Outcomes and Practice

### After this project you should be able to

- Explain the difference between a class and an object, and between a field and a property.
- Write a constructor and chain to a base constructor with `: base(...)`.
- Choose between `public`, `private`, and `protected`.
- Explain why `Balance` has a private setter.
- Write an `abstract` base class and derive from it with `override`.
- Declare, raise, subscribe to, and handle an event.
- Create and catch a custom exception.
- Read and write simple xUnit tests.

### Practice exercises

| Level | Exercise | Concepts |
|-------|----------|----------|
| Beginner | Change the default savings interest rate to 4% and predict the new month-end result before running | constructors, defaults |
| Beginner | Change the low-balance threshold of one account to 500 | properties, events |
| Beginner | Add a new menu option that prints the total money held across all accounts | loops, LINQ-free sums |
| Intermediate | Add a `StudentAccount` (no fee, $200 overdraft, 1% interest) | inheritance, polymorphism |
| Intermediate | Add a `Balance` summary line to `ShowHistory` | methods |
| Intermediate | Add a new event `OverdraftUsed` to `CurrentAccount` | events |
| Advanced | Add a daily withdrawal limit that throws a new custom exception | exceptions, state |
| Advanced | Write tests for your `StudentAccount` | testing |

### Challenges

1. **Predict first:** if `Apply` were `public`, what could outside code do that it cannot do now? Write a failing "attack" test, then restore `protected`.
2. **Break it on purpose:** remove `override` from `CurrentAccount.AvailableFunds`. Which test fails and why?
3. **Find the duplication:** is anything repeated that could be extracted into a helper?

### Possible future enhancements

These are **not implemented** — they are ideas for learners:

| Idea | Concept it would teach |
|------|------------------------|
| An `IAccount` or `IInterestBearing` interface | **Interfaces** — define a contract (e.g. `MonthEnd`) that unrelated classes could implement |
| Save/load accounts to a JSON file | File I/O, serialization |
| PIN or login | Encapsulation of secrets, authentication |
| Interest on a daily basis, or a scheduler | Time handling |
| Replace the console with a web or GUI front end | Reusing the domain layer |
| Use `Dictionary` + LINQ for reports (e.g. richest account) | LINQ |

> **About interfaces:** this project does not define its own interfaces. `IReadOnlyList<Transaction>`
> and `IEnumerable<BankAccount>` appear in signatures, but those are .NET's interfaces being
> *used*, not designed here. Abstraction in this project is done with an `abstract` class.

---

## Known Limitations

Understanding where a design stops is part of learning. These are true of the current code:

| Limitation | Details |
|------------|---------|
| In-memory only | All data disappears when the program exits; account numbers restart at 1000 |
| Month-end fee can exceed the overdraft | Only `Withdraw` and `TransferTo` check `AvailableFunds`; `Apply` does not. So repeated monthly fees can push a current account below its overdraft limit |
| `LowBalance` is raised on every change while below the threshold | including after deposits that still leave the balance low |
| Opening balance counts as a Deposit | it raises `TransactionCompleted` events like any other deposit (nobody has subscribed yet at that moment) |
| No authentication | anyone can use any account number |
| Not thread-safe | designed for a single console user |
| Currency fixed to `en-US` | set in `Main` so output is consistent across machines |

---

## Troubleshooting and FAQ

| Problem | Cause and fix |
|---------|---------------|
| `dotnet: command not found` | Install the [.NET 8 SDK](https://dotnet.microsoft.com/download) and reopen the terminal |
| `The current .NET SDK does not support targeting .NET 8.0` | Your SDK is older; install .NET 8 SDK (check with `dotnet --version`) |
| `Couldn't find a project to run` | Run from the repository root or use `dotnet run --project src/BankApp` |
| The menu appears but typing does nothing in an IDE | Use an *external console* or run in a terminal; some IDE output panes do not accept input |
| `Error: Amount must be a number.` | Enter digits only, e.g. `50` or `12.50` (decimal separator follows en-US) |
| `Error: No account #5000.` | That account does not exist; choose `2` to list valid numbers |
| `Declined: Cannot withdraw ...` | You asked for more than `AvailableFunds` (balance + overdraft for Current) |
| Tests fail to restore packages | You need internet access once to download xUnit from NuGet |

**Why `decimal` and not `double` for money?** `double` stores binary fractions and can produce
results like `0.1 + 0.2 = 0.30000000000000004`. `decimal` stores base-10 values exactly.

**Why is `Bank` separate from `BankAccount`?** An account should not know about *other* accounts;
the collection and lookup are a different responsibility (the **single responsibility principle**).

**Why does a failed transfer not partially happen?** All checks run before any balance changes.

**Can I add a new account type without editing existing code?** Mostly yes: derive from `BankAccount`,
implement `AccountType` and `MonthEnd`. Only `Program.CreateAccount` needs a new `case` so users can
pick it.

---

## License

No license has been selected for this repository yet. Until the owner adds one, all rights are
reserved by default. If you intend others to reuse the code, choose a license (for example via
GitHub's **Add file → Create new file → LICENSE** template picker).
