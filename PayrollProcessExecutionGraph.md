# Payroll Process Execution Graph

This document records the `Phase 5C.1A` discovery pass for Payroll Process modernization.

It separates:

- Proven behavior from checked-in repo artifacts
- Inferred execution flow from legacy notes and schema evidence
- Unresolved SQL semantics that still require database-level validation during implementation

## Scope Freeze

Payroll Process remains an upstream operational engine only.

It owns:

- employee population selection
- launch of the legacy payroll SQL engine
- temporary payroll state creation
- temporary tax state creation
- operator progress visibility

It does not own:

- reconciliation analysis
- confirm/finalization
- reopen/revoke
- employee master maintenance
- component setup
- tax declaration entry
- tax adjustment entry

This boundary aligns with [PayrollOperationalAuthority.SemanticFreeze.md](D:\CODEX\PaytrakWeb\PayrollOperationalAuthority.SemanticFreeze.md).

## Proven Repo Evidence

### 1. `Process` is still a placeholder route

The current web surface has not been modernized yet:

- [ProcessingController.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\ProcessingController.cs)

`Process()` still returns a placeholder view, which confirms `Phase 5C.1` is still an open build target.

### 2. Downstream authority is already modernized

The current codebase already stabilizes downstream authority surfaces:

- [ConfirmProcessWorkflowService.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Business\ConfirmProcess\Services\ConfirmProcessWorkflowService.cs)
- [ConfirmProcessRepository.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\ConfirmProcess\ConfirmProcessRepository.cs)
- [RevokeProcessWorkflowService.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Business\RevokeProcess\Services\RevokeProcessWorkflowService.cs)
- [RevokeProcessRepository.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\RevokeProcess\RevokeProcessRepository.cs)

These repositories prove the current operational data boundary:

- temporary payroll rows come from `dbo.TemporarySalaryPaySheet`
- temporary tax rows come from `dbo.TaxRegister`
- final payroll rows come from `dbo.FinalPaySheet`
- final tax rows come from `dbo.FinalTaxRegister`
- pay-period authority comes from `dbo.PayGroupMaster.WageDateFrom` and `dbo.PayGroupMaster.WageDateTo`
- active financial year comes from `dbo.FinancialYear`

### 3. Pay group period authority is schema-backed

The legacy database dump defines:

- `dbo.PayGroupMaster` with `WageDateFrom`, `WageDateTo`, and `ProcessMonth`
- `dbo.FinancialYear` with `FYStartDate`, `FYEndDate`, and `IsActive`

Evidence source:

- [PayTrakDev.sql](D:\CODEX\PaytrakWeb\PayTrak_Screen_Path%20%282%29\PayTrak_Screen_Path\SETUP\Run%20Configuration\PayTrak\PayTrakDev.sql)

### 4. Temporary payroll state is schema-backed

The legacy database dump includes `dbo.TemporarySalaryPaySheet` with:

- `EmpCode`
- `FinancialYearStartDate`
- `FinancialYearEndDate`
- `WagePeriodStartDate`
- `WagePeriodEndDate`
- `Month`
- `Year`
- day-working fields
- extensive component columns

This is the clearest structural proof that Payroll Process materializes temporary payroll state into SQL, not in C#.

### 5. Employee selection compatibility uses `EmpToProcess`

Legacy and current-modernized transaction code both persist selected employees into `EmpToProcess`.

Legacy evidence:

- [EmpToProcessRepository.cs](D:\CODEX\PaytrakWeb\PayTrak_Screen_Path%20%282%29\PayTrak_Screen_Path\MASTERS\Salary%20Details-%20Fixed%20Earnings\PayTrak\EmpToProcessRepository.cs)

Modern evidence:

- [SalaryDetailRepository.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\SalaryDetailRepository.cs)
- [TransactionSelectionRepository.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\Legacy\TransactionSelectionRepository.cs)

Both patterns delete existing rows for a pay group and then insert `PayGroupId + EmpCode`.

That makes `EmpToProcess` a validated compatibility surface for Payroll Process modernization.

### 6. Repo data-access style is ADO.NET, not Dapper

The modern codebase consistently uses:

- `SqlConnection`
- `SqlCommand`
- explicit transactions
- `OperationalSqlPolicy`

Relevant examples:

- [ConfirmProcessRepository.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\ConfirmProcess\ConfirmProcessRepository.cs)
- [RevokeProcessRepository.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\RevokeProcess\RevokeProcessRepository.cs)
- [OperationalSqlPolicy.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Configuration\OperationalSqlPolicy.cs)

This means Payroll Process repositories should follow the same ADO.NET pattern and should not introduce Dapper-shaped infrastructure.

## Proven Legacy/UI Evidence

From the checked-in instruction pack, prior menu discovery, and the uploaded legacy form analysis:

- the legacy screen is a thin launcher, not a payroll-calculation implementation surface
- launch is performed by calling `InitiatePayrollProcess` with `@PaygroupId`
- operator progress is shown by polling `ProcessStatus`
- the screen supports pay-group-driven employee selection and launch monitoring
- selected pay groups are processed in a loop, one launch per pay group

Instruction artifact:

- [4.0 Processing Menu Modules Phase 5C.1.txt](D:\CODEX\4.0%20Processing%20Menu%20Modules%20Phase%205C.1.txt)

This is now sufficient to treat the launcher/polling model as proven even though the actual `frmPayrollProcess.cs` file is not part of the checked-in legacy tree available in this workspace snapshot.

## Inferred Execution Graph

The following execution graph is the current best model. It is partially evidenced by the instruction pack and partially corroborated by existing schema and tax/payroll table structures.

```text
Employee selection
    ->
EmpToProcess persistence
    ->
InitiatePayrollProcess(@PayGroupId)
    ->
UpdateWorkedAndLOPDays
    ->
UpdateGeneralData
    ->
TemporarySalaryPaySheet population
    ->
Fixed component calculation
    ->
Variable component application
    ->
Tax update execution
        ->
        TaxRegister population/update
    ->
YTD projection
    ->
Formula execution
    ->
NET_PAY generation
```

The more detailed inferred graph from the instruction pack is:

```text
Employee selection
    ->
EmpToProcess persistence
    ->
InitiatePayrollProcess
    ->
UpdateWorkedAndLOPDays
    ->
UpdateGeneralData
    ->
TemporarySalaryPaySheet insert/update
    ->
GetEmployeeCurrentValue
    ->
UpdateTaxEntries
    ->
ProcessAnnualPF
    ->
ProcessRentPaid
    ->
CalcYTDProjectionForFixedTax
    ->
CalcYTDForFormulaTax
    ->
CalcYTDForVariableTax
    ->
UpdateFormulaComponentsSpecific(IT / TAX_DEDUCT / NET_PAY ...)
```

## Confidence By Node

### High confidence

- Payroll Process starts from pay-group context
- selected-employee compatibility depends on `EmpToProcess`
- selected pay groups are launched in a pay-group loop
- temporary payroll authority is `TemporarySalaryPaySheet`
- temporary tax authority is `TaxRegister`
- formulas and tax calculations remain in SQL
- web modernization should only orchestrate, validate, launch, and observe
- `InitiatePayrollProcess` is the canonical launcher procedure
- `ProcessStatus` is the operator-facing progress feed

### Medium confidence

- the process chain includes worked-day, general-data, tax-update, and formula stages

### Low confidence until DB verification

- exact stored procedure call order inside `InitiatePayrollProcess`
- exact transaction scope across the whole process
- exact rollback semantics on mid-process failure
- whether app locks are already used inside the legacy process engine
- whether absence of `ProcessStatus` rows represents completion, cleanup, or failure
- whether `ProcessStatus` is global, per pay group, or per run

## Unresolved Semantics

These items are still unknown from checked-in artifacts and must be treated as open during implementation:

### 1. `InitiatePayrollProcess` body is not checked in

The repo does not contain a discoverable definition for:

- `InitiatePayrollProcess`
- `UpdateWorkedAndLOPDays`
- `UpdateGeneralData`
- `UpdateTaxEntries`
- `ProcessAnnualPF`
- `ProcessRentPaid`
- `CalcYTDProjectionForFixedTax`
- `CalcYTDForFormulaTax`
- `CalcYTDForVariableTax`
- `UpdateFormulaComponentsSpecific`
- `UpdateFormulaTaxComponentsSpecific`

So the internal SQL call graph is not yet directly provable from source control alone.

### 2. `ProcessStatus` table/projection is not checked in

The instruction pack references:

```sql
select TimeId, ProcessName
from ProcessStatus
order by TimeId desc
```

But the available legacy SQL dump does not expose a checked-in `CREATE TABLE [dbo].[ProcessStatus]` definition in the portion currently available to this repo search. That means we still need runtime or DB-script verification for:

- row shape
- whether `StartTime` exists
- whether `TimeId` is monotonic per run or global
- whether progress rows can be correlated to pay group or operator
- whether absence of rows means completion, cleanup, or failure

Important correction:

- legacy assignment of `31` is a UI fallback when no `ProcessStatus` row is returned
- `31` is not proven SQL-side completion authority

### 3. Process concurrency semantics are unresolved and high-risk

Unlike Confirm/Revoke, which already use explicit `sp_getapplock` in modernized repositories, there is no checked-in evidence yet that the legacy Payroll Process itself acquires:

- pay-group scoped application locks
- transaction-owned locks
- single-run guards

That means the modernization should assume high concurrency risk until proven otherwise.

Concrete risk:

- the same pay group may be launched twice by overlapping operators or overlapping requests
- overlapping launches may target the same temporary payroll and tax state
- the process workspace should add an explicit running-check abstraction before allowing launch

### 4. Runtime duration semantics are unknown

We know the process is long-running, but not:

- whether it is fully synchronous in one stored-procedure call
- whether it forks background SQL work
- whether `ProcessStatus` advances inside the same session or outside it

This matters for:

- cancellation semantics
- status polling cadence
- how to define completion and timeout safely

## Modernization Guidance

### What can be implemented immediately

- a Processing workspace that selects a pay group and current wage period
- employee selection/load/save using `EmpToProcess`
- multi-pay-group launch orchestration that preserves one launch per selected pay group
- operational state validation against current pay-group wage dates
- `InitiatePayrollProcess` repository launch through ADO.NET
- status polling service with cancellation support
- operator metrics/log projection
- warnings when temporary rows already exist or when a process appears to already be running

### What must remain in SQL

- temporary payroll row construction
- day/worked/LOP calculations
- component calculations
- formula execution
- tax calculations
- YTD logic
- `NET_PAY` generation

### What should not be assumed without validation

- that `31` is a SQL completion code
- that one pay group can process safely in parallel with itself
- that a process launch can be canceled once SQL execution has started
- that `EmpToProcess` is optional for filtered runs

## Implementation Gate

Before final `Phase 5C.1` coding is considered complete, verify against a real database environment:

1. `InitiatePayrollProcess` parameter list
2. internal stored-procedure call sequence
3. `ProcessStatus` row shape and completion semantics
4. whether progress rows are pay-group scoped
5. whether temporary payroll/tax rows are cleared or replaced at launch
6. process behavior when temporary rows already exist
7. failure behavior and rollback scope
8. concurrency behavior when launched twice for the same pay group
9. whether multi-pay-group UI launch should be serialized strictly in the web tier or delegated entirely to SQL launch-per-pay-group

## Final Assessment

The discovery pass is sufficient to begin modernization architecture and repository/service design.

It is not sufficient to safely hard-code:

- process completion rules
- process-running detection rules
- transaction boundary assumptions
- exact execution graph order

So the recommended implementation posture is:

- proceed with `Phase 5C.1`
- keep the orchestration layer thin
- use repo-native ADO.NET patterns
- treat SQL as operational authority
- keep `ProcessStatus` integration and process-running detection behind replaceable repository abstractions until runtime verification is complete
