# Leave Entry Operational Rules

## Operational Meaning

Leave Entry is a payroll-input workspace with split persistence behavior. It is not a generic transaction grid.

## Rules

1. Standard leave entries persist to `dbo.LeaveEntry`.
2. Loss of pay entries persist to `dbo.LossOfPay`.
3. Loss of pay entries are payroll-impacting inputs consumed later by payroll processing.
4. Loss of pay must stay inside the selected pay group wage period.
5. Loss of pay must not overlap an existing active loss-of-pay row for the same employee and pay group.
6. Updates must target the row `Id`; broad legacy update keys such as employee plus leave type are not used in the web layer.
7. The web layer validates and audits loss-of-pay writes, but does not recalculate payroll.
8. Payroll calculations remain authoritative in the existing legacy payroll core.

## Deferred Discovery

The full `IsProcessed`, `IsClosed`, repay, and deletion lifecycle for `dbo.LossOfPay` remains owned by downstream payroll processing and should be analyzed before adding bulk edit, delete, or reopen behavior to this workspace.
