# Payroll Process Validation Result

This document records the runtime execution outcome for:

- [PayrollProcessRuntimeAcceptanceGate.md](D:\CODEX\PaytrakWeb\PayrollProcessRuntimeAcceptanceGate.md)

It is the formal evidence artifact for `Phase 5C.1` runtime closure.

## Summary

### Result

- Overall status: `Partially validated`
- Go / No-Go: `Additional runtime validation required`
- Validation date: `2026-05-21`
- Validated by: `Codex runtime pass`

### Recommended Next Action

- `Additional runtime validation required`
- Complete the remaining acceptance-gate sections: failure behavior, financial-year boundary, downstream integrity, audit evidence, and long-running execution.

## Environment

- Environment name: `Local development runtime`
- Application build/version: `dotnet run --project PayTrakWeb.Web --no-build`
- Database name: `PaytrakTest1Confirm`
- Database version/build: `Microsoft SQL Server 2019 (RTM) 15.0.2000.5 Developer Edition`
- Validation machine/session notes: `Runtime pass executed against localhost instances on ports 5093/5094 with authenticated session user protel.`

## Test Scope

### Pay Groups Tested

| Pay Group | Employee Count | Wage Period | Financial Year | Notes |
| --------- | -------------: | ----------- | -------------- | ----- |
| `4 / NVO` | `523 active` | `2026-05-01 -> 2026-05-31` | `Not yet boundary-tested` | `Subset validation used E0001 and E0002.` |

### Execution Profile

- Small-volume test completed: `Yes`
- Large-volume test completed: `Yes`
- Concurrency test completed: `Yes`
- Failure test completed: `Partial`

## Execution Findings

### 1. Single Pay Group Launch

- Result: `Passed`
- Observations:
  - `Authenticated launch for pay group 4 completed successfully through /Processing/Start and /Processing/JobStatus.`
  - `Initial subset run completed in about 29.9 seconds and created exactly 2 TemporarySalaryPaySheet rows and 2 TaxRegister rows.`

- Verified:
  - Temporary payroll rows created: `Yes`
  - Temporary tax rows created: `Yes`
  - Selected employee subset honored: `Yes`
  - Workspace job lifecycle valid: `Yes`

### 2. `ProcessStatus` Lifecycle

- Result: `Partially validated`
- Row shape observations:
  - `Observed live columns: TimeId, ProcessName, StartTime, Difference.`
  - `Observed sequence included process rows 20..31 with a real SQL row 31 = Completed.`

- Scope observations:
  - Global or paygroup-scoped: `Appears global from current evidence; paygroup scoping not yet proven in table shape.`

- Completion observations:
  - Final row present: `Yes`
  - Rows disappear on completion: `No`
  - No-row cleanup observed: `No`

- Notes:
  - `The current database does emit a real ProcessStatus row with TimeId 31 / Completed, so completion cannot be modeled from legacy UI folklore alone.`
  - `Job polling captured intermediate rows; the workspace latestStatus can lag behind the final ProcessStatus row because polling stops once the job is marked complete.`

### 3. Concurrency

#### Same Pay Group

- Result: `Passed`
- Second launch blocked: `Yes`
- Overlapping temporary state observed: `No`
- Notes:
  - `Pre-hardening behavior: two near-simultaneous launches were accepted at the HTTP level, but the second job failed immediately with 'Payroll processing is already running and launch is blocked.'`
  - `Post-hardening behavior: the second overlapping launch is rejected synchronously with HTTP 400 and the same blocking message, so no second job is created.`

#### Different Pay Groups

- Result: `Pending`
- Serialized globally: `Yes / No / Unknown`
- Allowed concurrently: `Yes / No / Unknown`
- Notes:
  - `________________`

### 4. Existing Temporary State Behavior

- Result: `Hardened and revalidated`
- Repeat launch behavior:
  - Replace: `No`
  - Merge: `No`
  - Append: `No`
  - Block: `No`
  - Fail: `No`

- Notes:
  - `Pre-hardening behavior: a repeat launch after a completed run, without re-saving employee selection, completed successfully but produced 0 TemporarySalaryPaySheet rows and 0 TaxRegister rows.`
  - `Post-hardening behavior: the same rerun now fails synchronously with HTTP 400 and the message 'Selected employees were already processed. Re-save or clear selection before rerun.'`
  - `Re-saving the same selection remains an explicit operator action and correctly resets the launch path for a fresh run.`

### 5. Failure Behavior

- Result: `Partially validated`
- Failure mode tested:
  - `Processed-selection rerun preflight block`
  - `Same-paygroup overlap preflight block`

- Observed:
  - Full rollback: `Unknown`
  - Partial temp payroll rows remain: `No` for preflight-blocked launches
  - Partial tax rows remain: `No` for preflight-blocked launches
  - Stale `ProcessStatus` rows remain: `No new rows observed for preflight-blocked launches`
  - App lock released correctly: `Yes`

- Notes:
  - `Unsafe engine-failure testing was not forced against the SQL payroll engine in this pass.`
  - `Blocked reruns and blocked overlapping launches fail before job creation, do not mutate temporary state, and do not prevent a later valid launch after explicit re-save.`

### 6. Completion Semantics

- Result: `Partially validated`
- Final translated status observed:
  - `JobStatus.status = Completed, message = Payroll processing completed successfully.`

- Completion can be determined from:
  - `The orchestrator job terminal state plus the resulting temporary row counts.`

- Magic-number dependency observed:
  - `No`

- Notes:
  - `Do not depend on TimeId 31 alone. In this environment 31 exists as a SQL row, but the safer completion signal is job terminal state combined with operational-state verification.`

### 7. Employee Subset Isolation

- Result: `Passed for sampled subset`
- Selected employees:
  - `E0001, E0002`

- Unselected employees checked:
  - `E0012, E0018`

- Leakage into `TemporarySalaryPaySheet`: `No`
- Leakage into `TaxRegister`: `No / Pending`

- Notes:
  - `TemporarySalaryPaySheet contained only E0001 and E0002 for the tested wage period. TaxRegister row count matched the selected subset count, but explicit unselected-employee sampling in TaxRegister is still pending.`

### 8. Financial Year Boundary

- Result: `Partially validated`
- Test scenario:
  - `Exercised paygroup 4 for wage period 2026-05-01 -> 2026-05-31 and validated the persisted FY ranges in both TemporarySalaryPaySheet and TaxRegister.`

- Verified:
  - `FYStartDate` correct: `Yes`
  - `FYEndDate` correct: `Yes`
  - `TaxRegister` dates correct: `Yes`
  - `TemporarySalaryPaySheet` dates correct: `Yes`
  - YTD/tax behavior stable: `Partial`

- Notes:
  - `Observed values for the exercised run were FY 2026-04-01 -> 2027-03-31 in both tax and temporary payroll rows.`
  - `A true FY crossover scenario could not be executed in this environment because the available paygroup data was limited to the May 2026 wage period.`

### 9. Downstream Integrity

- Result: `Passed after downstream view fix`
- Confirm workspace usable: `Yes`
- Reconciliation data available: `Yes`
- Temporary row counts align downstream: `Yes`
- Downstream screens fail on produced state: `No`

- Notes:
  - `Confirm workspace loaded successfully and reflected the produced temporary state. After the large-volume run it showed Ready to confirm, Temporary Payroll 523, Temporary Tax 523, and Not Processed 0.`
  - `Gross, component, and tax reconciliation workspaces all rendered real variance results after fixing the nullable checkbox Razor binding in the reconciliation filter view.`
  - `Database query execution was already succeeding before the view fix; the defect was isolated to Razor rendering at the changed-only checkbox.`

### 10. Operational Audit

- Result: `Partially observed`
- Existing SQL-side audit/log evidence present: `No dedicated payroll-process audit store found`
- Process launch evidence present: `Yes`
- Process completion evidence present: `Yes`
- Blocked launch evidence present: `Yes`
- Failure evidence present: `Yes`

- If absent, record:
  - `Dedicated process audit store not yet proven`

- Notes:
  - `Operational evidence currently exists in JobStatus and ProcessStatus observations.`
  - `Database inspection found ConfirmProcessAuditLog and RevokeProcessAuditLog but no dedicated Payroll Process audit table.`

### 11. Long-Running Execution

- Result: `Passed for paygroup-scale run`
- Large employee volume:
  - `Executed paygroup 4 with 523 active employees selected.`

- Verified:
  - Process continues without premature cancellation: `Yes`
  - Polling remains responsive: `Yes`
  - SQL timeout policy respected: `Yes`
  - Slow success distinguishable from failure: `Yes`

- Notes:
  - `The 523-employee run completed successfully in 86.71 seconds with 523 temporary payroll rows and 523 temporary tax rows.`
  - `Job polling remained responsive throughout and surfaced live ProcessStatus activity such as '2.Insert reocrd 12 month' and '3.Payrollprocess'.`

## Findings Classification

### Critical

- `None recorded yet`

### High

- `None active after Phase 5C.1C hardening. The prior silent rerun no-op was reproduced, then fixed with synchronous launch blocking for processed selections.`

### Medium

- `ProcessStatus appears global rather than paygroup-scoped from current evidence. The repository abstraction remains necessary until live scoping is fully understood.`
- `Workspace latestStatus can stop before the final SQL row because job polling ends on terminal orchestration state.`
- `A true SQL-engine failure/rollback scenario was not forced in this pass, so rollback semantics remain unproven.`
- `A true financial-year crossover scenario was not executable in the available test data, so boundary semantics are only partially validated.`

### Low

- `None active from current hardening pass. The earlier launch-accepts-then-fails behavior was moved into synchronous preflight rejection.`

## Corrections Required

| Severity | Area | Issue | Recommended Correction | Status |
| -------- | ---- | ----- | ---------------------- | ------ |
| `High` | `Repeat process semantics` | `A rerun could complete successfully with zero temporary rows when EmpToProcess rows were already marked processed.` | `Block rerun until selection is explicitly re-saved or cleared.` | `Resolved in Phase 5C.1C` |
| `Medium` | `Downstream reconciliation UI` | `Reconciliation pages crashed on a nullable checkbox binding during runtime closure testing.` | `Render the changed-only checkbox without nullable asp-for checkbox binding.` | `Resolved in Phase 5C.1D` |
| `Medium` | `Process status semantics` | `ProcessStatus scoping is still not fully understood and latestStatus may lag the final SQL row.` | `Keep ProcessStatus behind repository translation and verify scoping during the remaining runtime pass.` | `Open` |
| `Low` | `Launch UX` | `Second overlapping launch used to succeed at HTTP start and fail immediately in job execution.` | `Reject already-running paygroup-period launches during preflight readiness validation.` | `Resolved in Phase 5C.1C` |

## Decision

### Go / No-Go

- Decision: `Additional runtime validation required`

### Rationale

- `The core process path is functioning: authenticated launch works, subset processing works, temp payroll/tax rows are created, and same-paygroup overlap is blocked.`
- `Downstream integrity and long-running behavior are now proven for this environment, but full closure is still held back by unforced SQL-engine failure/rollback semantics and the absence of a true FY crossover test scenario in the available data.`

## Recommended Next Action

Choose one after validation:

- `Phase 5C.2A Audit Hardening`
- `Phase 5C.2B Durable Job Model`
- `Proceed to next module`
- `Additional runtime validation required`
