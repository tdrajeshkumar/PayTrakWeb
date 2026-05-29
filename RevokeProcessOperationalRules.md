# Revoke Process Operational Rules

The Revoke Process workspace is payroll operational reopening authority. It is not a delete-final-data tool, rollback utility, payroll processing engine, approval workflow, or BPM surface.

See `PayrollOperationalAuthority.SemanticFreeze.md` for the consolidated lifecycle and shared authority contracts across Reconciliation, Confirm, and Reopen.

## Correct Operational Meaning

Revoke reopens the most recently finalized payroll period into temporary operational state:

- `FinalPaySheet` to `TemporarySalaryPaySheet`
- `FinalTaxRegister` to `TaxRegister`
- `PayGroupMaster` period moves back one month

This allows operators to correct, reconcile, and confirm again without recalculating payroll during the reopen action.

## Authority Boundary

- Revoke validates whether the current pay group period can reopen the immediately prior finalized period.
- Revoke must not regenerate temporary payroll rows from formulas.
- Revoke must not rerun payroll processing.
- Revoke must not edit components, adjustments, reconciliation rows, or employee data.
- Revoke must not allow arbitrary historical period selection.
- Revoke must not support bulk, multi-paygroup, or cross-period reopening in 4E.3.

## Safety Rules

- Reopen reason is mandatory.
- Selected wage month/year must match the current pay group period.
- Final payroll rows must exist for the immediately prior period.
- Final tax rows must exist for the immediately prior period.
- Temporary payroll or tax rows for the target reopen period block execution because the period already appears reopened.
- Execute payroll reopen, tax reopen, pay group reversal, and success audit in one transaction.
- Serialize execution with a paygroup-period scoped application lock.
- Write blocked/failed attempts to operational audit where a valid pay group period is available.

## Audit Rules

Audit is operational authority audit, not BPM audit.

Capture:

- operator
- pay group
- current wage period
- reopened wage period
- reopen reason
- action outcome
- blocking issues
- warnings
- final payroll row count
- final tax row count

## Lifecycle

The payroll operational lifecycle is:

- Payroll Process creates temporary payroll state.
- Reconciliation investigates temporary state.
- Confirm finalizes temporary state and advances the pay group period.
- Revoke reopens the immediately prior finalized period back into temporary state.
- Operators correct and reconcile again.
- Confirm can execute again.

This preserves payroll investigation continuity without introducing approval engines or rollback tooling.
