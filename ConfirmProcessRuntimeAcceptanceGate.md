# Confirm Process Runtime Acceptance Gate

This document defines the runtime closure criteria for `Phase 5C.2`.

It validates the existing Confirm implementation against real `Process` output.

Confirm is treated as an operational authority workspace, not a payroll or tax calculation engine.

## Scope

Confirm owns:

- Temporary payroll to final payroll transition
- Temporary tax to final tax transition
- Pay group operational state transition
- Confirm audit evidence

Confirm does not own:

- Payroll calculations
- Tax calculations
- Formula execution
- Temporary-state creation
- Reconciliation query logic
- Employee setup
- Approval workflow

## Acceptance Rule

A successful confirm click alone does not constitute success.

Success requires:

- temporary payroll state was valid before confirm
- temporary tax state was valid before confirm
- final payroll state is materialized correctly
- final tax state is materialized correctly
- temporary state is consumed as expected
- downstream lifecycle remains semantically consistent
- no duplicate or misleading final-state behavior occurs

## Validation Order

1. Single paygroup confirm
2. Temporary to final movement
3. Repeat confirm behavior
4. Reconciliation semantic consistency
5. Audit evidence
6. Failure behavior
7. Revoke compatibility
8. Large-volume behavior

## 1. Single Paygroup Confirm

Use a paygroup that already has valid temporary payroll and tax state from `Process`.

Verify:

- Confirm workspace loads readiness successfully
- readiness summary matches the produced temporary state
- confirm action executes without runtime error
- returned execution status is truthful

## 2. Temporary To Final Movement

Before confirm, capture:

- `TemporarySalaryPaySheet` row count
- `TaxRegister` row count
- `FinalPaySheet` baseline row count
- `FinalTaxRegister` baseline row count

After confirm, verify:

- temporary payroll rows are consumed as expected
- temporary tax rows are consumed as expected
- final payroll rows increase or are replaced according to SQL authority
- final tax rows increase or are replaced according to SQL authority
- no duplicate final-state exposure occurs

## 3. Repeat Confirm Behavior

Run confirm twice for the same paygroup and wage period.

Expected:

- first confirm succeeds
- second confirm is blocked or semantically prevented

Never accept:

- duplicate `FinalPaySheet` rows
- duplicate `FinalTaxRegister` rows
- misleading success when nothing valid can be confirmed

## 4. Reconciliation Semantic Consistency

Reconciliation is tied to temporary operational state.

Verify:

Pre-confirm:

- reconciliation behaves correctly
- temporary-state variances render correctly
- no runtime errors occur

Post-confirm:

- reconciliation reflects expected temporary-state consumption

Expected post-confirm behavior may include:

- different counts
- empty temporary-driven results
- blocked reconciliation state
- changed readiness behavior

Verify:

- no downstream inconsistency
- no incorrect data exposure
- no runtime failure

## 5. Audit Evidence

Verify the existing Confirm audit path.

Confirm should capture evidence for:

- confirm initiated/completed
- blocked confirm
- failed confirm

Do not add new audit infrastructure as part of validation.

## 6. Failure Behavior

Safely verify failure-facing behavior without corrupting payroll state.

Prefer:

- invalid paygroup
- empty temporary state
- readiness-blocked confirm

If a safe SQL exception path exists, also observe:

- transaction rollback behavior
- final-state partial-write protection
- lock release behavior
- audit consistency

## 7. Revoke Compatibility

Immediately after confirm, validate:

`Confirm -> Revoke`

Verify:

- final payroll can be restored back to temporary payroll
- final tax can be restored back to temporary tax
- paygroup reopening semantics still work
- state restoration is operationally consistent

## 8. Large-Volume Behavior

Use a 500+ employee processed paygroup if available.

Verify:

- confirm completes successfully
- execution duration is acceptable
- no timeout occurs
- UI remains truthful
- state transition counts remain coherent

## Deliverable

Record observed evidence in:

- [ConfirmProcessValidationResult.md](D:\CODEX\PaytrakWeb\ConfirmProcessValidationResult.md)
