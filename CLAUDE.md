# BudgetBever

Simple WPF desktop budgeting application — multiple accounts, recurring transactions, tagged ledger entries.

## Stack

- .NET 10 / C# 12
- WPF (UI layer)
- Entity Framework Core 9 + SQLite (`%APPDATA%\BudgetBever\budget.db`)

## Project Structure

```
src/
  BudgetBever.Core/     # Domain models + services (EF Core dependent)
    Models/             # Account, Transaction, RecurrenceRule, Tag, enums
    Services/           # AccountService, TransactionService
  BudgetBever.Data/     # BudgetContext, BudgetContextFactory
  BudgetBever.UI/       # WPF application
    ViewModels/         # LedgerRowViewModel (and future VMs)
    Windows/            # AccountDialog, TransactionDialog (and future dialogs)
```

## Build & Run

```
dotnet build
dotnet run --project src/BudgetBever.UI
```

## Multi-Agent Workflow

- **Planner**: Fable if available, otherwise Opus (`claude-opus-4-8`)
- **Worker**: Sonnet (`claude-sonnet-4-6`)
- Take base/default recommendations; only prompt the user when a decision has material impact on scope or architecture
- After completing a work block, output a **Concerns** list for a second-pass review rather than stopping to ask mid-task
- Reversible local changes (file edits, builds) do not need user confirmation
- Task tracker: https://claude.ai/artifact/7BUsWgnVpZdkwVWYQ8H6ti

## Code Conventions

- Nullable reference types enabled — avoid `!` suppressions
- Positive `Amount` = credit, negative `Amount` = debit (sign applied in `TransactionDialog`, never in services)
- Amounts stored as `TEXT` in SQLite to preserve decimal precision
- No XML doc comments; short inline comments only when the WHY is non-obvious
- Services accept `DbContext` via primary constructor injection
- No `async void` except WPF event handlers

## Domain Rules

- `Account.StartingBalance` seeds the running balance for the ledger
- Running balance = `StartingBalance` + sum of all `Transaction.Amount` values ordered by `Date, Id`
- `RecurrenceRule.UseAverageAmount` → next amount = average of the past `AverageLookbackCount` sibling transactions (same `ParentTransactionId`)
- Soft-delete accounts via `IsActive = false`; transactions are hard-deleted
