# Payroll Process Runtime Acceptance Gate

This document is the formal runtime acceptance gate for `Phase 5C.1`.

It validates actual implemented behavior against operational payroll authority.

It does not assume future hardening that has not yet been proven.

## Acceptance Rule

A successful process launch alone does not constitute success.

Success requires:

- temporary payroll state valid
- temporary tax state valid
- downstream workflows usable
- operational state stable
- no unintended employee leakage

This prevents the false closure condition:

```text
Stored procedure executed successfully
    =
module complete
```

## Execution

### Single pay group launch

1. Open [Process workspace](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Views\Processing\Process.cshtml).
2. Select one active pay group.
3. Load employees.
4. Save a small employee subset to `EmpToProcess`.
5. Launch payroll processing for that pay group only.

Verify:

- temporary payroll rows are created in `TemporarySalaryPaySheet`
- temporary tax rows are created or updated in `TaxRegister`
- the selected employee subset is honored
- the workspace job status progresses from queued to running to terminal

## `ProcessStatus`

During execution, capture:

```sql
select *
from dbo.ProcessStatus
order by TimeId desc;
```

Verify:

- row shape
- whether `StartTime` exists
- whether rows are global or paygroup scoped
- whether rows disappear at completion
- whether the final state is a real row or no-row cleanup

Important:

- do not treat legacy UI fallback `31` as SQL completion authority

## Concurrency

### Same pay group

1. Start payroll processing for one pay group from session A.
2. Attempt to start the same pay group from session B while session A is still running.

Verify:

- the second launch is blocked
- the lock scope corresponds to paygroup plus wage period
- no overlapping temporary payroll/tax state is created

### Different pay groups

1. Launch pay group A.
2. Launch pay group B.

Verify:

- current global-engine lock behavior is understood
- document whether the app currently serializes all payroll launches or only same-period collisions

## Existing Temporary State

1. Run payroll once for a pay group.
2. Without confirm/reopen, run payroll again for the same pay group and period.

Verify actual behavior:

- replace
- merge
- append
- block
- fail

Capture which tables change and whether prior temporary state is cleared first.

## Failure Behavior

Induce at least one controlled failure:

- invalid or missing prerequisite data
- SQL timeout
- manual interruption

Verify:

- whether the process rolls back fully or partially
- whether partial rows remain in `TemporarySalaryPaySheet`
- whether partial rows remain in `TaxRegister`
- whether stale `ProcessStatus` rows remain
- whether the applock is released correctly after failure

## Completion Semantics

For one successful run, record:

- final workspace job status
- final translated `ProcessStatus` state
- whether no rows in `ProcessStatus` means completion or cleanup
- whether completion can be tied to temp-row counts instead of a magic status id

## Employee Subset Isolation

Select a small subset, for example:

- Employee A
- Employee B

Verify that unselected employees, for example:

- Employee C
- Employee D

do not appear in:

- `TemporarySalaryPaySheet`
- `TaxRegister`

This validates that `EmpToProcess` selection does not silently expand to the whole pay group.

## Financial Year Boundary

Test a pay group near an FY transition.

Verify:

- `FYStartDate`
- `FYEndDate`
- `TaxRegister` dates
- `TemporarySalaryPaySheet` dates
- YTD and tax projection behavior does not drift across the boundary

## Downstream Integrity

After successful process:

Verify:

- Confirm workspace loads the target pay group successfully
- Reconciliation data is available
- temporary row counts align with downstream expectations
- downstream screens do not fail on the produced temporary state

## Operational Audit

Verify:

- existing SQL-side audit/log evidence if present
- process launch evidence
- process completion evidence
- blocked launch evidence
- failure evidence

If no dedicated payroll-process audit exists:

Record:

```text
Process audit currently absent
```

And capture:

- recommended audit model
- affected workflows
- operational risks

## Long-Running Execution

Use a large employee population.

Verify:

- process continues without premature cancellation
- polling remains responsive
- SQL timeout policy is respected
- slow successful execution is distinguishable from failure

## Output Artifact

Record findings in a follow-up validation note with:

- environment
- pay group tested
- employee count
- observed `ProcessStatus` lifecycle
- lock behavior
- temp table behavior
- downstream integrity results
- audit evidence or absence
- failure behavior
- recommended code corrections, if any
