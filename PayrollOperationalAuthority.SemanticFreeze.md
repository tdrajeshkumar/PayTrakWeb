# Payroll Operational Authority Semantic Freeze

This document consolidates the stabilized operational meaning across Phase 4E.1, 4E.2, and 4E.3. It is the platform contract to preserve before upstream Payroll Process modernization begins.

## Operating Model

The modernized payroll lifecycle is:

- Payroll Process creates temporary operational state.
- Reconciliation investigates temporary operational state against prior finalized state.
- Confirm Process finalizes temporary state and advances pay group period authority.
- Reopen Payroll Period restores the immediately prior finalized period back into temporary operational state.
- Operators correct, reconcile, and confirm again.

This is operational state authority, not BPM, maker-checker workflow, reporting modernization, or dashboard infrastructure.

## Boundary Rules

- Payroll Process owns temporary payroll and tax state creation.
- Reconciliation owns SQL-side semantic projection, signal filtering, diagnostics, and investigation.
- Confirm Process owns temporary-to-final state transition.
- Reopen Payroll Period owns final-to-temporary operational reopening for the immediately prior period.
- None of these authority workflows should edit employee master data, component setup, adjustment rows, or reconciliation rows.
- Confirm and Reopen should remain serialized per pay group/period through SQL application locks.

## Reconciliation Contract

- Normalize in SQL before filtering, paging, DTO projection, or UI consumption.
- Keep GrossVariance, ComponentVariance, and TaxVariance as explicit semantic projections.
- Keep changed-only and threshold filters as operational signal filters.
- Keep diagnostics meanings stable: `RawRows`, `NormalizedRows`, `TotalRows`, `ReturnedRows`, and `ExecutionMilliseconds`.
- Use workspace capabilities to express justified divergence without splitting into unrelated applications.

## Confirm Authority Contract

- Confirm validates temporary payroll availability, temporary tax availability, wage period alignment, and reconciliation visibility.
- Confirm executes payroll finalization, tax finalization, pay group advancement, and success audit in one transaction.
- Existing final rows for the same period are warnings because the legacy finalization procedures replace authoritative state.
- Failed or blocked attempts should be audited where a valid pay group period exists.

## Reopen Authority Contract

- Reopen is controlled payroll operational reopening, not arbitrary rollback.
- Reopen targets the immediately prior finalized period based on the current pay group period.
- Reopen restores finalized payroll/tax rows into temporary operational state and moves the pay group period back.
- Reopen requires an operator reason.
- Existing temporary rows for the target reopen period block execution.
- Failed or blocked attempts should be audited where a valid pay group period exists.

## Audit Vocabulary

Operational authority audit names are stable platform terms:

- `ConfirmCompleted`
- `ConfirmBlocked`
- `PayrollReopened`
- `PayrollReopenBlocked`

Audit is operational authority traceability, not BPM audit. It should capture operator, pay group, period, outcome, blocking issues, warnings, and relevant row/count snapshots.

## SQL Execution Policy

- Long-running operational SQL and reconciliation projection commands use the shared operational timeout policy.
- Application locks use exclusive transaction-owned locks with immediate timeout.
- Lock resource names must remain paygroup-period scoped.
- SQL-side normalization and state transitions must stay in the database transaction boundary; do not move paging or reconciliation normalization into C#.

## Performance Posture

Known indexing candidates remain candidates until timings justify them:

- `FinalPaySheet(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `TemporarySalaryPaySheet(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `FinalTaxRegister(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `TaxRegister(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `TaxAdjustmentsDecl(PayGroupId, FYDateFrom, FYDateTo, EmpCode)`

Avoid speculative indexing during consolidation. Add indexes only after measured operational pressure or repeatable validation evidence.

## Next Modernization Boundary

Payroll Process modernization can proceed after this consolidation because downstream operational authority is now trustworthy. Payroll Process should target temporary-state creation and should not absorb reconciliation, confirmation, or reopening responsibilities.
