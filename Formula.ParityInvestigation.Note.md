# Formula Parity Investigation Note

## Purpose

This note captures the current modernization status of `Formula` within the payroll estate.

It is now a decision-ready parity note.

At this point, the evidence strongly proves that `Formula` exists as:

- a component calculation type
- a formula-definition/setup concern
- a payroll-process execution concern

The current evidence now proves that legacy analysts could access `Formula` through the shared `View Salary Data` screen, while still not proving any dedicated standalone `Formula` workspace or menu target.

## Current Classification

```text
Parity Status: Proven -> Approved for Implementation

Formula definition:
    Component Setup owns

Formula execution:
    Payroll Process owns

Formula analyst visibility:
    Shared View Salary Data owns

Dedicated Formula workspace:
    Not evidenced
```

## Implementation Guardrail

Formula parity should be restored as:

```text
Utilities
    -> View Salary Data
        -> Calculation Type
            -> All
            -> Fixed
            -> Formula
            -> Variable
```

Formula parity should **not** be restored as:

```text
Salary Workspace
    -> Formula
```

or by introducing new transaction-family modes such as:

```text
FormulaEarning
FormulaDeduction
FormulaOther
```

The legacy evidence supports formula as a shared viewer filter within `View Salary Data`, not as a standalone salary workspace family.

## Proven Findings

### 1. Formula exists as a component calculation type

The web constants explicitly preserve `Formula` as calculation type `2`:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Common\Constants\ComponentMasterLookupConstants.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Common/Constants/ComponentMasterLookupConstants.cs:19)

```text
Fixed   = 1
Formula = 2
Variable = 3
```

This confirms `Formula` is a first-class payroll concept, not an inferred label.

### 2. Legacy setup supports formula definition

The legacy component maintenance screen enables formula-specific behavior when the selected calculation type is `FORMULA`:

- [D:\CODEX\PaytrakWeb\PayTrak_Screen_Path (2)\PayTrak_Screen_Path\SETUP\Component\frmComponents.cs](</D:/CODEX/PaytrakWeb/PayTrak_Screen_Path (2)/PayTrak_Screen_Path/SETUP/Component/frmComponents.cs:535>)

Legacy evidence includes:

- formula editor enablement
- formula-history insert/update
- formula-specific validation and save flow

This strongly supports `Formula` ownership in setup/configuration.

### 3. Formula exists as a payroll-process execution stage

The checked-in process execution note explicitly places formula execution inside the payroll engine:

- [D:\CODEX\PaytrakWeb\PayrollProcessExecutionGraph.md](D:/CODEX/PaytrakWeb/PayrollProcessExecutionGraph.md:167)
- [D:\CODEX\PaytrakWeb\PayrollProcessExecutionGraph.md](D:/CODEX/PaytrakWeb/PayrollProcessExecutionGraph.md:197)
- [D:\CODEX\PaytrakWeb\PayrollProcessExecutionGraph.md](D:/CODEX/PaytrakWeb/PayrollProcessExecutionGraph.md:201)

Examples:

- `Formula execution`
- `CalcYTDForFormulaTax`
- `UpdateFormulaComponentsSpecific(IT / TAX_DEDUCT / NET_PAY ...)`

This strongly supports `Formula` ownership in payroll processing/runtime execution.

### 4. The web repository layer is structurally capable of supporting formula-scoped retrieval

The salary detail repository already filters salary detail retrieval by `CalculationTypeId`:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Repositories\SalaryDetailRepository.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Data/Repositories/SalaryDetailRepository.cs:98)

This means the current platform is structurally capable of supporting formula-scoped retrieval if:

- a web mode were registered for `CalculationTypeId = 2`
- and formula data is materialized independently in the salary-detail retrieval path

This does **not** by itself prove that formula rows are independently persisted or independently viewable.

## Proven Web Gaps

### 1. No formula salary-processing/viewer mode is registered

There is no formula-specific mode in:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Common\Models\SalaryProcessingMode.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Common/Models/SalaryProcessingMode.cs:3)

Current modes include:

- fixed
- variable
- adjustment
- tax entry
- tax adjustment

There is no `FormulaEarning`, `FormulaDeduction`, `FormulaOther`, or equivalent formula-mode family.

### 2. No formula configuration is registered in the web business layer

The business registrations currently wire:

- fixed salary modes with `CalculationTypeId = 1`
- variable transaction modules with `CalculationTypeId = 3`

See:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Business\DependencyInjection\ServiceCollectionExtensions.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Business/DependencyInjection/ServiceCollectionExtensions.cs:15)

No salary-detail or transaction module registration currently uses `CalculationTypeId = 2`.

### 3. Salary Workspace does not expose formula

The current salary workspace modules are:

- `fixed-salary`
- `variable-earning`
- `variable-deduction`
- `variable-others`
- `salary-adjustment`

See:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\SalaryWorkspaceController.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Web/Controllers/SalaryWorkspaceController.cs:127)

There is no formula module in the current workspace host.

### 4. Utilities -> View Salary Data does not expose formula

The current modernization for `View Salary Data` only surfaces:

- fixed
- variable

and intentionally hides adjustment on the UI layer.

See:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\UtilitiesOperationalController.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Web/Controllers/UtilitiesOperationalController.cs:761)
- [D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\UtilitiesOperationalController.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Web/Controllers/UtilitiesOperationalController.cs:838)

There is no formula family currently exposed through this host.

This is now a confirmed parity gap because the legacy shared viewer did expose formula through its calculation-type filter.

## What Remains Unproven

The following remain unproven even after authority validation:

- a dedicated `Formula` menu ever existed
- a dedicated standalone `Formula Salary Details` form ever existed
- formula should be modernized as its own independent salary workspace family

## Current Architectural Position

The strongest current reading is:

```text
Component Setup
    owns formula definition

Payroll Process
    owns formula execution

Shared View Salary Data
    owns analyst-facing formula visibility
```

This is stronger than the claim:

```text
Salary Workspace
    owns formula viewing/editing
```

That stronger claim is still not evidenced.

## Recommendation

Do **not** add:

```text
Salary Workspace
    -> Formula
```

Build parity here instead:

```text
Utilities
    -> View Salary Data
        -> Calculation Type
            -> All
            -> Fixed
            -> Formula
            -> Variable
```

Decision statement:

```text
Formula is a confirmed View Salary Data parity gap,
but not a Salary Workspace parity gap.
```

Approved implementation shape:

```text
Phase 1:
    add Formula to the shared View Salary Data calculation-type options

Phase 2:
    wire CalculationTypeId = 2 only in the shared View Salary Data retrieval path

Phase 3:
    validate grid/retrieval behavior for formula results sourced from flattened payroll output state
```

## Evidence Trail

The authority trail that resolved ownership is:

- `frmViewSalaryData`
- `USP_GetViewSalaryData`
- `TempFinalSalaryPaySheetView`
- `CalculationTypeId = 2`
- `NET_PAY`

## Second-Pass Evidence Snapshot

The next evidence pass produced a few stronger findings from the checked-in legacy SQL dump and modernization code.

## Authority Validation: `frmViewSalaryData` and `USP_GetViewSalaryData`

The strongest remaining authority sources were found in the legacy application tree under `D:\CODEX\PayTrak`.

### 1. `frmViewSalaryData` proves analyst-facing formula selection inside the shared salary viewer

Legacy form source:

- [D:\CODEX\PayTrak\PayTrak\frmViewSalaryData.cs](D:/CODEX/PayTrak/PayTrak/frmViewSalaryData.cs:1)
- [D:\CODEX\PayTrak\PayTrak\frmViewSalaryData.designer.cs](D:/CODEX/PayTrak/PayTrak/frmViewSalaryData.designer.cs:1)

What it proves:

- the form binds `cmbCalculationType` directly to `CalculationTypeMaster`
- the form adds `ALL` to that dropdown rather than replacing the underlying calculation families
- the selected calculation type is passed directly to `USP_GetViewSalaryData`

Key evidence:

- dropdown binding in [D:\CODEX\PayTrak\PayTrak\frmViewSalaryData.cs](D:/CODEX/PayTrak/PayTrak/frmViewSalaryData.cs:31)
- calculation type passed to the procedure in [D:\CODEX\PayTrak\PayTrak\frmViewSalaryData.cs](D:/CODEX/PayTrak/PayTrak/frmViewSalaryData.cs:274) and [D:\CODEX\PayTrak\PayTrak\frmViewSalaryData.cs](D:/CODEX/PayTrak/PayTrak/frmViewSalaryData.cs:294)

This is strong authority that legacy analysts could intentionally select formula through the shared `View Salary Data` operational viewer.

### 2. `USP_GetViewSalaryData` explicitly supports `CalculationTypeId = 2`

Procedure source:

- [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:30751)

What it proves:

- the procedure accepts `@CalculationTypeId`
- it loads component candidates from `ComponentMaster` using `CalculationTypeId in (1,2,3)`
- it contains explicit execution branches for:
  - fixed (`CalculationTypeId = 1`)
  - formula (`CalculationTypeId = 2`)
  - variable (`CalculationTypeId = 3`)

Key evidence:

- candidate component loading in [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:30803)
- formula branch handling in [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:30879), [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:30903), and [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:30942)

This overturns the earlier weaker assumption that analyst-facing formula viewing might not exist at all.

### 3. Formula is exposed through a shared viewer shape, not a dedicated standalone formula screen

The procedure returns a normalized output shape:

- `ACTUAL`
- `EARNED`
- `LOP`
- `ARREARS`
- `ADJUSTMENTS`
- `ARRADJ`

from a shared component grid structure rather than from a dedicated formula-specific record model.

See:

- [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:31018)

This strongly suggests:

```text
Formula was exposed to analysts
within the shared View Salary Data screen
```

and not through:

```text
a separate Formula workspace or Formula menu target
```

### 4. Formula results are sourced from flattened payroll output state

`USP_GetViewSalaryData` reads from:

- `TempFinalSalaryPaySheetView`

which is a flattened union of:

- `TemporarySalaryPaySheet`
- `FinalPaySheet`

See:

- [D:\CODEX\PayTrak\PaytrakLive_17052026.sql](D:/CODEX/PayTrak/PaytrakLive_17052026.sql:4330)

That means formula is surfaced to analysts through computed payroll output state, not through a dedicated formula transaction store.

## Updated Interpretation

The strongest current interpretation is now:

```text
Component Setup
    ->
Formula Definition
    ->
Payroll Process Execution
    ->
Flattened Payroll Output View
    ->
Shared View Salary Data Screen
```

This is materially stronger than the earlier neutral hypothesis.

## What Is Now Proven

- formula is a real calculation type
- formula is setup-owned for definition
- formula is process-owned for execution
- formula is analyst-visible within legacy `View Salary Data`
- formula is surfaced through a shared viewer/filter pattern

## What Remains Unproven

- a dedicated standalone `Formula` menu/workspace ever existed
- formula should be modernized as its own independent salary workspace family

### 1. Strong evidence exists for fixed and variable materialization

The legacy SQL script explicitly builds component-column families for:

- fixed components with `CalculationTypeId = 1`
- variable components with `CalculationTypeId = 3`

Examples:

- [D:\CODEX\PaytrakWeb\PayTrak_Screen_Path (2)\PayTrak_Screen_Path\SETUP\Run Configuration\PayTrak\PayTrakDev.sql](</D:/CODEX/PaytrakWeb/PayTrak_Screen_Path (2)/PayTrak_Screen_Path/SETUP/Run Configuration/PayTrak/PayTrakDev.sql:5631>)
- [D:\CODEX\PaytrakWeb\PayTrak_Screen_Path (2)\PayTrak_Screen_Path\SETUP\Run Configuration\PayTrak\PayTrakDev.sql](</D:/CODEX/PaytrakWeb/PayTrak_Screen_Path (2)/PayTrak_Screen_Path/SETUP/Run Configuration/PayTrak/PayTrakDev.sql:5718>)

This is consistent with the current web modernization, which also exposes fixed and variable families explicitly.

### 2. No equivalent checked-in materialization evidence for `CalculationTypeId = 2` was found within the currently available legacy SQL artifacts

In the currently available checked-in legacy SQL artifacts, no matching materialization construction was found for:

```text
CalculationTypeId = 2
```

That absence matters because the same dump clearly does contain fixed and variable materialization patterns.

This does **not** prove that formula data is never materialized independently, but it weakens the case for formula being a first-class salary-viewer family.

### 3. Temporary salary output appears column-oriented, not formula-family oriented

`TemporarySalaryPaySheet` is materially shaped around component result columns such as:

- `<ShortName>_Actual`
- `<ShortName>_Earned`
- `<ShortName>_LOP`
- `<ShortName>_Arrears`
- `<ShortName>_Adjustments`
- `<ShortName>_ArrAdj`

Examples:

- [D:\CODEX\PaytrakWeb\PayTrak_Screen_Path (2)\PayTrak_Screen_Path\SETUP\Run Configuration\PayTrak\PayTrakDev.sql](</D:/CODEX/PaytrakWeb/PayTrak_Screen_Path (2)/PayTrak_Screen_Path/SETUP/Run Configuration/PayTrak/PayTrakDev.sql:4717>)
- [D:\CODEX\PaytrakWeb\PayTrak_Screen_Path (2)\PayTrak_Screen_Path\SETUP\Run Configuration\PayTrak\PayTrakDev.sql](</D:/CODEX/PaytrakWeb/PayTrak_Screen_Path (2)/PayTrak_Screen_Path/SETUP/Run Configuration/PayTrak/PayTrakDev.sql:7600>)

This strengthens the interpretation that formula outcomes may be folded into normal salary output columns rather than surfaced as an independent transaction family.

### 4. `NET_PAY` appears as a downstream output indicator, not a viewer-family indicator

Current checked-in evidence shows `NET_PAY` appearing in reconciliation/output-oriented artifacts, but not as proof of a dedicated formula viewer family.

Examples:

- [D:\CODEX\PaytrakWeb\PayTrakWeb.Data\Reconciliation\Sql\ReconciliationSql.cs](D:/CODEX/PaytrakWeb/PayTrakWeb.Data/Reconciliation/Sql/ReconciliationSql.cs:53)
- [D:\CODEX\PaytrakWeb\PayrollProcessExecutionGraph.md](D:/CODEX/PaytrakWeb/PayrollProcessExecutionGraph.md:169)

That aligns more naturally with:

```text
Formula
    ->
Computed payroll outputs
```

than with:

```text
Formula
    ->
Independent analyst workspace
```

## Practical Modernization Status

### Evidenced now

- component formula setup
- formula-related setup validation
- formula presence in data model
- formula runtime/process semantics
- formula visibility in legacy `View Salary Data`

### Not proven yet

- dedicated formula salary workspace
- dedicated standalone formula menu/workspace

## Final Working Conclusion

The currently defensible conclusion is:

```text
Formula exists.
Formula executes.
Formula setup exists.
Legacy View Salary Data exposed Formula through Calculation Type.
Current web View Salary Data does not.
Formula parity should be restored in the shared View Salary Data host,
not by creating a new Salary Workspace family.
```
