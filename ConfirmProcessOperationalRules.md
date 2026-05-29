# Confirm Process Operational Rules

The Confirm Process workspace is payroll finalization authority. It is not a payroll processing engine, reconciliation engine, approval workflow, or BPM surface.

See `PayrollOperationalAuthority.SemanticFreeze.md` for the consolidated lifecycle and shared authority contracts across Reconciliation, Confirm, and Reopen.

## Authority Boundary

- Confirm Process validates operational readiness before finalization.
- Confirm Process finalizes payroll and tax state only after temporary payroll state already exists.
- Confirm Process must not calculate payroll, rebuild temporary tables, rerun formulas, modify components, edit reconciliation rows, revoke periods, or reprocess payroll.
- Payroll Process remains the upstream stage that creates temporary operational state.
- Reconciliation remains the investigation layer that surfaces confidence and warnings before finalization.

## State Transition

The confirmation transition is:

- `TemporarySalaryPaySheet` to `FinalPaySheet`
- `TaxRegister` to `FinalTaxRegister`
- `PayGroupMaster` period advancement
- employee month-wise/status updates through the legacy confirmation procedures

These operations are destructive because temporary rows are cleared after finalization.

## Safety Rules

- Validate readiness before executing confirmation.
- Treat missing temporary payroll rows as blocking.
- Treat missing temporary tax rows as blocking.
- Treat existing final payroll/tax rows for the same period as warnings because legacy confirmation replaces them.
- Treat reconciliation variance counts as operational warnings, not automatic approval workflow.
- Execute payroll finalization, tax finalization, pay group advancement, and success audit in one transaction.
- Serialize confirmation execution with a paygroup-period scoped application lock.
- Write blocked/failed attempts to operational audit where a valid pay group period is available.

## Audit Rules

Audit is operational authority audit, not BPM audit.

Capture:

- operator
- pay group
- wage period
- action outcome
- blocking issues
- warnings
- gross variance count
- component variance count
- tax variance count

This is enough traceability for 4E.2 without introducing maker-checker or approval chains.
