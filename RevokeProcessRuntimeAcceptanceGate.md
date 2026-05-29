# Revoke Process Runtime Acceptance Gate

This document defines the runtime closure criteria for `Phase 5C.3`.

It validates the existing Revoke implementation against real `Confirm` output.

Revoke is treated as an operational authority workspace, not a payroll or tax calculation engine.

## Scope

Revoke owns:

- Final payroll to temporary payroll restoration
- Final tax to temporary tax restoration
- Pay group period reopening
- Revoke audit evidence

Revoke does not own:

- Payroll calculations
- Tax calculations
- Formula execution
- Temporary-state generation logic
- Confirm logic
- Reconciliation query logic
- Employee setup

## Acceptance Rule

A successful reopen click alone does not constitute success.

Success requires:

- finalized payroll state was valid before reopen
- finalized tax state was valid before reopen
- temporary payroll state is restored correctly
- temporary tax state is restored correctly
- final-state rows are consumed as expected
- duplicate restoration does not occur
- downstream lifecycle remains semantically consistent

## Validation Order

1. Single revoke
2. Final to temporary restoration integrity
3. Repeat revoke behavior
4. Blocked revoke behavior
5. Audit evidence
6. Failure behavior
7. Large-volume behavior

## 1. Single Revoke

Use a paygroup that has already been confirmed and currently holds finalized payroll and tax rows.

Verify:

- Revoke workspace loads readiness successfully
- readiness summary matches the confirmed state
- revoke action executes without runtime error
- returned execution status is truthful

## 2. Final To Temporary Restoration Integrity

Before revoke, capture:

- `FinalPaySheet` row count
- `FinalTaxRegister` row count
- `TemporarySalaryPaySheet` baseline row count
- `TaxRegister` baseline row count

After revoke, verify:

- final payroll rows are reduced or removed as expected
- final tax rows are reduced or removed as expected
- temporary payroll rows are restored correctly
- temporary tax rows are restored correctly
- no duplicate temporary-state exposure occurs

## 3. Repeat Revoke Behavior

Run revoke twice for the same reopened lifecycle.

Expected:

- first revoke succeeds
- second revoke is blocked or semantically prevented

Never accept:

- duplicate `TemporarySalaryPaySheet` rows
- duplicate `TaxRegister` rows
- misleading success when nothing valid can be reopened

## 4. Blocked Revoke Behavior

Safely verify blocked reopen behavior using:

- already reopened state
- invalid paygroup
- non-finalized current state

Verify:

- clear operator message
- no partial restoration
- no duplicate temporary-state exposure

## 5. Audit Evidence

Verify the existing Revoke audit path.

Revoke should capture evidence for:

- revoke completed
- blocked revoke
- failed revoke

Do not add new audit infrastructure as part of validation.

## 6. Failure Behavior

Safely verify failure-facing behavior without corrupting payroll state.

Prefer:

- invalid paygroup
- already reopened state
- readiness-blocked reopen

If a safe SQL exception path exists, also observe:

- transaction rollback behavior
- temporary-state partial-write protection
- lock release behavior
- audit consistency

## 7. Large-Volume Behavior

Use a 500+ employee confirmed paygroup if available.

Verify:

- revoke completes successfully
- execution duration is acceptable
- no timeout occurs
- UI remains truthful
- restored-state counts remain coherent

## Deliverable

Record observed evidence in:

- [RevokeProcessValidationResult.md](D:\CODEX\PaytrakWeb\RevokeProcessValidationResult.md)
