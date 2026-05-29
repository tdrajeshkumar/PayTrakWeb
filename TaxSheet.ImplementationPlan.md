# Tax Sheet Implementation Plan

## Status

`Implementation Proposal (Refined Against SQL Authority)`

## Purpose

This note defines the modernization plan for:

`Utilities -> Tax Sheet`

The goal is to preserve the legacy analyst contract while replacing the current web mismatch with a dedicated Utilities workspace.

This document should be read with:

- [Navigation-Facade.Architecture.md](D:\CODEX\PaytrakWeb\Navigation-Facade.Architecture.md)
- [Utilities-Statutory-Reports.Architecture.md](D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md)
- [Modernization.ImplementationArchitectureAndCompliance.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationArchitectureAndCompliance.md)
- [ViewTaxData.SurfaceResolution.md](D:\CODEX\PaytrakWeb\ViewTaxData.SurfaceResolution.md)
- [ViewSalaryData.SurfaceResolution.md](D:\CODEX\PaytrakWeb\ViewSalaryData.SurfaceResolution.md)

## Current Web Status

There is no true `Utilities/TaxSheet` implementation in the new web code today.

Current behavior:

- [UtilitiesOperationalController.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\UtilitiesOperationalController.cs:201) redirects `Utilities/TaxSheet`
- the redirect target is `ReportsDocument/Taxsheet`
- that route belongs to the `Reports -> Taxsheet` document-rendering family, not to the legacy `Utilities -> Tax Sheet` workspace

This is a parity mismatch, not just an incomplete page.

## Legacy Authority

Legacy authority comes from:

- `D:\CODEX\PayTrak\PayTrak\frmTaxSheet.cs`
- `D:\CODEX\PayTrak\PaytrakLive_17052026.sql`
- current project structure and conventions under `PayTrakWeb.Web`, `PayTrakWeb.Business`, and `PayTrakWeb.Data`

### Legacy Module Identity

`Utilities -> Tax Sheet` maps to:

`frmTaxSheet`

It is not the same as:

`Reports -> Taxsheet` -> `frmTaxsheetPdf`

That separation is already frozen in [Utilities-Statutory-Reports.Architecture.md](D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md).

## Validated Legacy Behavior

### Shared Selection Shell

Legacy `frmTaxSheet` uses:

- pay group
- pay group description
- period month
- period year
- `Show Inactive`
- employee-selection mode
- employee list grid

### Selection Modes

Legacy selection modes are:

- `All`
- `Selected Employees (Separated by commas)`
- `Filter With`

### Employee Discovery Semantics

Legacy `Refresh` loads the employee list only.

It does not execute the tax register or tax sheet export by itself.

Observed behavior from `cmdRefresh_Click`:

- active mode loads employees present in `TempFinalSalaryPaySheetView` for the selected wage period
- inactive mode loads employees with `ActiveStatusId = 2` that are not in the active-period salary view
- selected-employee mode filters the employee list to explicit codes
- filter mode applies one selected master filter before loading the employee list

### Legacy Execution Commands

Legacy exposes multiple commands under one workspace:

1. `Tax Register`
   - prepares preview rows into grid
   - backed by `TaxRegisterReport`
   - uses the loaded employee list as the effective employee scope

2. `Export To Tax Register`
   - exports tax register rows
   - also backed by `TaxRegisterReport`

3. `Export To Tax Sheet`
   - exports the current employee only
   - backed by `TaxSheetReportExcel`
   - depends on one employee being selected from the employee list grid

4. `Tax Sheet Employee Wise`
   - backed by `TaxSheetReport`
   - loads a grid
   - legacy designer behavior suggests this path may be secondary or hidden

### Open / Close Utilities

Legacy also includes:

- Excel path display
- `Open`
- `X-Close`

## Metadata Authority

The most important refinement is that `Tax Sheet` is not only a simple preview/export screen.

Its runtime shape is partly controlled by database metadata.

### Validated Metadata Source

`TaxHeaderSettingMaster` is a runtime authority table for Tax Sheet ordering and flags.

Validated columns:

- `TaxColumnName`
- `ComponentType`
- `SequenceOrder`
- `TaxSheet`
- `OneTimeTax`
- `Arrear`

### Header Construction Contract

Legacy already builds Tax Sheet header metadata through:

`uspgetTaxPaySheetHeader`

Observed behavior:

- loads payroll-tax-related columns from `ComponentMaster`
- loads tax-component columns from `TaxComponentMaster`
- left joins both sets against `TaxHeaderSettingMaster`
- returns ordered rows with:
  - `ShortName`
  - `ComponentType`
  - `SequenceOrder`
  - `Taxsheet`
  - `OneTimeTax`
  - `TaxArrear`

This means the web implementation should not hardcode the Tax Sheet field inventory as a fixed view model.

### Important Nuance

The SQL evidence shows that legacy is:

- metadata-driven for ordering and inclusion
- partially code-driven for section grouping

It is not yet fully metadata-driven for section identity.

The current SQL groups columns into sections by hard-coded column lists and then joins those lists back to `TaxHeaderSettingMaster` for order.

Validated section-style groupings appear to include:

- Tax Summary
- HRA Exemptions
- Deductions U/S 80C
- Other Deductions
- Totals / computed values

So the modernization plan should preserve those visual groups, but it should not falsely claim that section meaning is already fully stored in metadata.

## Current Web Match Assessment

### What Exists

Reusable web pieces already exist for adjacent behavior:

- `View Salary Data` implementation pattern
  - resolver-owned authority
  - workspace-service boundary
  - repository-backed shared-host loading
  - compact Utilities screen shape under `Views/Utilities`

- [ViewTaxData.cshtml](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Views\Utilities\ViewTaxData.cshtml)
  - compact Utilities context shell
  - employee drawer/search pattern
  - single-module Utilities styling

- [PayReconciliation.cshtml](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Views\Utilities\PayReconciliation.cshtml)
  - report/export workspace shell
  - preview-grid workbench
  - export-path row with `Open`

- `OperationalContextService`
  - pay-group and wage-period support

- `DocumentExecutionService`
  - output-generation infrastructure
  - useful for packaging/download strategy
  - not a replacement for the workspace itself

- [UtilitiesPaySheetHeaderController.cs](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\UtilitiesPaySheetHeaderController.cs)
  - useful naming and controller-shape precedent for dedicated Utilities modules outside `UtilitiesOperationalController`

### What Does Not Exist

The following do not exist yet for `Utilities/Tax Sheet`:

- dedicated controller flow
- dedicated workspace view model
- resolver-owned selection contract
- split repository contracts for workspace, register, and sheet-export behavior
- parity tests
- dedicated Utilities page

### What Must Not Be Reused As-Is

Do not model `Utilities/Tax Sheet` as:

- a redirect to `ReportsDocument/Taxsheet`
- a `ReportsDocument` card/action page
- a document-rendering-only surface

That shape belongs to `frmTaxsheetPdf`, not `frmTaxSheet`.

## Alignment With View Salary Data

The closest proven modernization slice is not `Pay Sheet`.

It is:

`Utilities -> View Salary Data`

The Tax Sheet implementation should align with that module in structure, while allowing different business complexity.

### Structural Alignment To Keep

Follow the same broad layering:

`Controller`
`->`
`Resolution / normalized request`
`->`
`Workspace service`
`->`
`repository contracts`
`->`
`typed view model`

That matches the existing `View Salary Data` implementation pattern:

- `IViewSalaryDataSurfaceResolver`
- `IViewSalaryDataWorkspaceService`
- `IViewSalaryDataRepository`
- `ViewSalaryDataViewModel`
- `Views/Utilities/ViewSalaryData.cshtml`

### UI Alignment To Keep

Tax Sheet should follow the same proven Utilities screen behavior used by `View Salary Data`:

- compact header, not a hero landing page
- context-first workbench
- explicit command buttons
- empty-state-driven results host
- employee search/discovery behavior that does not auto-execute downstream work

### Important Difference From View Salary Data

`View Salary Data` resolves one execution surface from analyst authority and then either:

- redirects to a downstream module, or
- loads a shared-host grid

`Tax Sheet` is different:

- it remains inside one Utilities workspace
- it has more than one validated command
- it includes metadata-driven composition for the Tax Sheet surface itself

So the implementation should align with `View Salary Data` structurally, but not force `Tax Sheet` into a single-surface resolver model.

### Controller Alignment

`View Salary Data` currently lives inside `UtilitiesOperationalController`.

For `Tax Sheet`, the preferred controller shape is still a dedicated controller if that keeps the module self-contained and easier to evolve.

However, either of these can be considered aligned with the salary slice as long as the internal seams remain the same:

- dedicated `UtilitiesTaxSheetController`
- `UtilitiesOperationalController` with a dedicated `RenderTaxSheetAsync(...)` path

### Repository Alignment

`View Salary Data` uses one repository because its workspace service ultimately loads one coherent shared-grid family.

`Tax Sheet` should intentionally deviate here.

The split repository design remains correct because the module contains materially different execution shapes:

- workspace and metadata loading
- register preview/export
- single-employee sheet export

So:

- align with salary on typed abstractions and workspace-service ownership
- do not force Tax Sheet into one repository only for superficial parity with salary

## Recommended Modern Web Shape

The recommended execution shape is:

`Navigation Facade -> Tax Sheet Workspace Host -> OperationalContext -> Tax Sheet Workspace Service -> Split Tax Repositories`

### Workspace Family

`Tax Sheet` should live as a dedicated Utilities report/export workspace.

It should be treated as:

- a period-and-employee-scoped Utilities workspace
- a prepare/preview/export module
- a sibling of `Pay Reconciliation`
- a sibling of `View Tax Data`

not as a `ReportsDocument` renderer.

### Refined Internal Shape

To align with both the SQL evidence and current project conventions, the internal shape should be:

`Utilities Tax Sheet Workspace`
`->`
`Tax Header Metadata Provider`
`->`
`Tax Section Builder`
`->`
`Tax Data Provider`
`->`
`Dynamic Renderer / Export Mapper`

This is a better fit than:

`Controller -> DataTable -> View`

because it keeps metadata authority, runtime section-building, and data retrieval separate.

It also keeps the register flow and tax-sheet export flow from collapsing into one kitchen-sink repository.

## Reuse Plan

### UI Reuse

Reuse the following visual patterns:

1. From [PayReconciliation.cshtml](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Views\Utilities\PayReconciliation.cshtml)
   - compact Utilities header
   - tight workbench form layout
   - action row layout
   - export path row
   - preview grid host

2. From [pay-reconciliation.css](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\wwwroot\css\pay-reconciliation.css)
   - card shell
   - compact field spacing
   - results grid chrome
   - export/open row styling

3. From [ViewTaxData.cshtml](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Views\Utilities\ViewTaxData.cshtml)
   - employee discovery/search behavior
   - drawer pattern where appropriate
   - pay-group context alignment

4. From [utilities-view-salary-data.css](D:\CODEX\PaytrakWeb\PayTrakWeb.Web\wwwroot\css\utilities-view-salary-data.css)
   - employee table styling
   - compact control density
   - empty-state and drawer styling

### CSS Strategy

Preferred direction:

- create a dedicated `tax-sheet.css`
- base it on the spacing and card language already used by `pay-reconciliation.css`
- reuse existing utility-grid and employee-table patterns where possible
- avoid introducing a new hero-heavy or card-gallery visual language

### Service / Infra Reuse

Reuse where appropriate:

- `OperationalContextService`
- pay-group loading and wage-period resolution patterns already used in Utilities
- employee lookup/filter helper patterns used by `ViewTaxData`
- shared export file-token and generated-file folder patterns already used by `Pay Reconciliation`

Evaluate reuse carefully:

- `DocumentExecutionService`
  - use only for output packaging/download concerns if it helps
  - do not force the module into a document-renderer abstraction

### Naming And Folder Alignment

The implementation should align with current repo conventions, not introduce a one-off folder taxonomy.

Prefer:

- `PayTrakWeb.Business\Abstractions`
- `PayTrakWeb.Business\Dtos\Utilities`
- `PayTrakWeb.Business\Services`
- `PayTrakWeb.Data\Abstractions`
- `PayTrakWeb.Data\Repositories\Utilities`
- `PayTrakWeb.Web\Controllers`
- `PayTrakWeb.Web\ViewModels\Utilities`
- `PayTrakWeb.Web\Views\Utilities`

Do not introduce a brand-new top-level structure such as:

- `Business\Tax\Models`
- `Business\Tax\Strategies`
- `Business\Tax\Providers`

unless we later decide to formalize a broader domain reorganization across the whole codebase.

Within current conventions, those same concepts can still exist as:

- DTOs
- service collaborators
- internal builders/providers

without fragmenting the solution structure.

This matches the current `View Salary Data` slice, which keeps its implementation inside the existing `Business`, `Data`, `Web`, and `Views/Utilities` structure instead of creating a separate vertical package tree.

## Proposed Phase 1 Scope

Phase 1 should implement the validated core workspace without overreaching.

### In Scope

1. Replace the current `Utilities/TaxSheet` redirect with a dedicated page.
2. Build a compact Utilities workbench with:
   - pay group
   - description
   - month
   - year
   - active/inactive toggle
   - selection mode
3. Support employee discovery for:
   - all
   - selected employee codes
   - filter-with mode
4. Load employee list without auto-executing preview/export.
5. Implement `Tax Register` preview backed by `TaxRegisterReport`.
6. Implement `Export To Tax Register`.
7. Implement metadata-backed `Tax Sheet` export for the currently selected employee.
8. Implement Excel-path display and `Open`.
9. Preserve `Close` back to Utilities.

### Explicit Phase 1 Rule

`Refresh` loads employee scope only.

It must not auto-run:

- tax register preview
- tax register export
- tax sheet export

### Recommended Phase 1 UI Shape

Top workbench:

- pay group
- description
- month
- year
- `Find` or `Load Context`

Selection row:

- `All`
- `Selected Employees`
- `Filter With`
- `Show Inactive`

Employee section:

- compact employee-list panel
- searchable list or drawer-backed list
- explicit current-row selection state

Action section:

- `Refresh`
- `Tax Register`
- `Export To Tax Register`
- `Export To Tax Sheet`
- `Open`
- `Close`

Results section:

- prepared tax register grid
- empty state when no rows exist

Tax Sheet section:

- render sectioned tax output from built section DTOs
- preserve legacy group order and label vocabulary
- avoid 100+ hardcoded field controls

### Phase 1 Rendering Rule

Preserve from legacy:

- section ordering
- labels
- visual grouping
- totals placement

Do not preserve:

- fixed WinForms control identities
- procedural control wiring
- control-by-control mapping logic
- event-handler-shaped rendering

## Deferred / Phase 2 Candidates

These should not block Phase 1 unless business asks for them immediately:

- `Tax Sheet Employee Wise` preview surface if the hidden legacy path is still operationally required
- advanced export packaging through shared document infrastructure
- richer drawer parity if a simple compact list satisfies the module
- metadata schema extensions such as:
  - `SectionName`
  - `SectionOrder`
  - `DisplayGroup`
  - `DisplayType`
  - `ReadOnly`

## Proposed Implementation Components

### Web

- preferred:
  - `PayTrakWeb.Web\Controllers\UtilitiesTaxSheetController.cs`
    - mirrors the dedicated-controller approach already used by `UtilitiesPaySheetHeaderController`

- minimum acceptable alternative:
  - extend `PayTrakWeb.Web\Controllers\UtilitiesOperationalController.cs`
    - but only if we intentionally keep this controller as the shared host for report/export workspaces

- `PayTrakWeb.Web\Views\Utilities\TaxSheet.cshtml`

- `PayTrakWeb.Web\ViewModels\Utilities\TaxSheetViewModel.cs`

- `PayTrakWeb.Web\wwwroot\css\tax-sheet.css`

- optional:
  - `PayTrakWeb.Web\wwwroot\js\utilities-tax-sheet.js`

### Business

- `ITaxSheetWorkspaceService`
- `TaxSheetWorkspaceService`

Supporting collaborators should stay aligned with existing business-layer conventions.

Recommended supporting contracts:

- `TaxWorkspaceRequest`
- `TaxSheetResolutionRequest`
- `TaxSheetHeaderMetadataDto`
- `TaxSheetSectionDto`
- `TaxSheetFieldDto`
- `TaxSheetWorkspaceDto`

Recommended supporting collaborators:

- `ITaxSheetMetadataProvider`
- `TaxSheetMetadataProvider`
- `ITaxSheetSectionBuilder`
- `TaxSheetSectionBuilder`

Suggested shape:

```csharp
public sealed class TaxWorkspaceRequest
{
    public int PayGroupId { get; init; }
    public int WageMonth { get; init; }
    public int WageYear { get; init; }
    public bool ShowInactive { get; init; }
    public EmployeeSelectionMode SelectionMode { get; init; }
    public IReadOnlyCollection<string> EmployeeCodes { get; init; } = [];
    public string? FilterKey { get; init; }
    public string? FilterValue { get; init; }
    public string? CurrentEmployeeCode { get; init; }
}

public sealed class TaxSheetResolutionRequest
{
    public int PayGroupId { get; init; }
    public int WageMonth { get; init; }
    public int WageYear { get; init; }
    public bool ShowInactive { get; init; }
    public string SelectionMode { get; init; } = "All";
    public string? SelectedEmployeeCodesRaw { get; init; }
    public string? FilterKey { get; init; }
    public string? FilterValue { get; init; }
    public string? CurrentEmployeeCode { get; init; }
}
```

Workspace-boundary rule:

The controller should normalize incoming query/form state into one `TaxWorkspaceRequest`, and everything downstream should consume that normalized shape.

Preferred execution seam:

`Controller`
`->`
`TaxWorkspaceRequest`
`->`
`TaxSheetWorkspaceService`
`->`
`metadata / register / export collaborators`

This prevents request-shape drift across:

- controller actions
- workspace service methods
- register/export entry points
- employee selection handling

Normalized metadata contract:

```csharp
public sealed class TaxHeaderMetadataDto
{
    public string Key { get; init; } = string.Empty;
    public string DisplayLabel { get; init; } = string.Empty;
    public string ComponentType { get; init; } = string.Empty;
    public int Order { get; init; }
    public bool VisibleInTaxSheet { get; init; }
    public bool IsOneTime { get; init; }
    public bool IsArrear { get; init; }
    public string SectionKey { get; init; } = string.Empty;
}
```

Rule:

The SQL shape returned by `uspgetTaxPaySheetHeader` must not become the business-layer runtime shape.

The repository/provider may read:

- `ShortName`
- `ComponentType`
- `SequenceOrder`
- `Taxsheet`
- `OneTimeTax`
- `TaxArrear`

but the business layer should normalize that into `TaxHeaderMetadataDto`.

Suggested runtime composition:

```text
TaxSheetWorkspaceService
    ->
load employee scope
    ->
load tax header metadata
    ->
build section model
    ->
load tax register or tax sheet data
    ->
map to workspace dto
```

### Data

- `ITaxWorkspaceRepository`
- `TaxWorkspaceRepository`

- `ITaxRegisterRepository`
- `TaxRegisterRepository`

- `ITaxSheetExportRepository`
- `TaxSheetExportRepository`

Repository responsibilities:

- `ITaxWorkspaceRepository`
  - load employee scope for the selected criteria
  - load tax header metadata through `uspgetTaxPaySheetHeader`

- `ITaxRegisterRepository`
  - run `TaxRegisterReport`
  - support multi-employee preview/export semantics

- `ITaxSheetExportRepository`
  - run `TaxSheetReportExcel`
  - optionally run `TaxSheetReport`
  - support single-employee sheet/export semantics

Repository should not expose raw `DataTable` or `DataSet` beyond the repository boundary.

The repository may consume them internally if required by legacy SQL shape, but it should map them into typed records/DTO inputs before returning to the business layer.

### Why The Split Matters

The register and sheet flows have different operational semantics:

`Tax Register`
`->`
many employees
`->`
preview/grid

`Tax Sheet`
`->`
single employee
`->`
document/export

Those differences are strong enough to justify separate repository contracts from the start.

## Parity Test Plan

Add contract tests in `PayTrakWeb.ParityTests`.

Purpose:

These tests protect validated legacy routing and execution behavior and should not be relaxed without stronger legacy evidence.

### Required Scenarios

1. `Utilities/TaxSheet` does not route into `ReportsDocument/Taxsheet`.
2. `Refresh` changes employee scope only.
3. Active/inactive toggle affects employee discovery semantics.
4. `Tax Register` uses the loaded employee list as the effective scope.
5. `Export To Tax Sheet` requires one current employee selection.
6. Multi-employee list state does not silently become a single-employee export.
7. Tax Sheet header ordering honors `TaxHeaderSettingMaster.SequenceOrder`.
8. Hidden metadata flags such as `TaxSheet`, `OneTimeTax`, and `Arrear` do not get discarded during mapping.

## Confidence Register

| Item | Confidence |
| --- | --- |
| `Utilities -> Tax Sheet` is distinct from `Reports -> Taxsheet` | High |
| Tax Sheet is a prepare/preview/export workspace | High |
| Tax Register preview is backed by `TaxRegisterReport` | High |
| Tax Register export is backed by `TaxRegisterReport` | High |
| Tax Sheet export is current-employee scoped | High |
| Tax Sheet field inventory is metadata-driven | High |
| Tax section grouping is only partially metadata-driven in legacy | High |
| `Tax Sheet Employee Wise` is optional for Phase 1 | Medium |
| `Pay Reconciliation` is the best UI baseline | High |
| `DocumentExecutionService` should be secondary, not primary | High |

## Non-Goals

- No reuse of the `ReportsDocument` page as the primary host
- No collapse of `Tax Register` and `Tax Sheet` into one generic export action
- No hidden auto-execution after employee refresh
- No hero-card landing page for this module
- No assumption that `frmTaxsheetPdf` and `frmTaxSheet` are interchangeable
- No business-layer `DataTable` leakage
- No hardcoded 100-field Razor layout for Tax Sheet rendering

## Recommended Implementation Order

Implementation should begin domain-first, not UI-first.

1. Define DTOs:
   - `TaxHeaderMetadataDto`
   - `TaxSheetSectionDto`
   - `TaxSheetFieldDto`
   - `TaxSheetWorkspaceDto`
2. Define repository contracts:
   - `ITaxWorkspaceRepository`
   - `ITaxRegisterRepository`
   - `ITaxSheetExportRepository`
3. Implement metadata loading through `uspgetTaxPaySheetHeader`.
4. Implement the section builder.
5. Implement `TaxSheetWorkspaceService`.
6. Implement employee discovery.
7. Replace the redirect route and add controller flow.
8. Add the Razor page and CSS shell.
9. Implement `Tax Register` preview.
10. Implement export actions.

Reason:

For this module, metadata normalization and section composition are the real complexity. The UI should sit on top of those contracts, not define them.
