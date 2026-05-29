# View Tax Data Surface Resolution

Status:
Implementation Proposal (Stabilized)

Authority:
`PayGroup + Month + Year + Employee`

Routing:
Resolver-owned

Execution:
Shared host

Known unresolved ownership:

- `TaxEntry` reuse
- `ITaxWorkspaceService` reuse

Ownership:
`Utilities/ViewTaxData`

Change policy:
When implementation starts, keep these artifacts aligned:

- contract tests in `D:\CODEX\PaytrakWeb\PayTrakWeb.ParityTests\Utilities\`
- the resolution table in this document
- ADR impact notes whenever routing authority changes

Contract-test purpose:

These tests protect validated legacy routing behavior and must not be modified without new legacy evidence.

## Architectural Decision Record

Decision:
Replace user-visible tax surface selection with resolver-derived authority.

Reason:
Legacy `frmViewTaxData` behaves like a single-employee operational tax viewer. The current web placeholder exposes modern destinations such as `Tax Entry`, `Tax Adjustment`, and `Tax Import` as analyst-facing cards, but those are modernization surfaces, not validated legacy authority.

Impact:
Future `ViewTaxData` routing should resolve internally from the legacy analyst context and current tax-period context instead of asking the user to choose a web surface.

## Purpose

This document proposes the same modernization move used in `Utilities -> View Salary Data`, adapted for `Utilities -> View Tax Data`.

The goal is not to clone salary behavior feature-for-feature. The goal is to remove web-only surface selection from the user view and make routing an internal concern.

## Current Evidence

Validated local evidence:

- legacy `frmViewTaxData` uses pay group + month/year + employee selection
- the operator must select exactly one employee before load
- legacy execution runs through `GetViewTaxData`
- the current web `ViewTaxData` route is still a generic placeholder at `UtilitiesOperational/ViewTaxData`
- the current placeholder exposes links to:
  - `TaxEntry`
  - `TransactionWorkspace` for tax adjustment (`moduleType = 8`)
  - paired tax import

Working assumptions:

- `TaxEntry`, tax adjustment, and tax import are useful implementation assets, but they should not remain the user-facing authority model for `View Tax Data` unless stronger legacy evidence proves that split.
- current local evidence does not yet prove that legacy `GetViewTaxData` is owned by the same execution shape as the modern `TaxEntry` workspace

## Confidence Register

| Item | Confidence |
| --- | --- |
| Single employee requirement | High |
| Month/year authority | High |
| Financial-year derivation from month/year | High |
| `ActiveState` ownership | Validated |
| Shared-host direction for `View Tax Data` | Medium |
| `TaxEntry` host reuse | Medium |
| `ITaxWorkspaceService` reuse | Medium |
| adjustment/import participation in `View Tax Data` authority | Low |

## Legacy Analyst Authority

The analyst-facing authority for `View Tax Data` should remain limited to legacy concepts:

- `PayGroupId`
- `WageMonth`
- `WageYear`
- `ActiveState`
- employee selection

Important rule:

`View Tax Data` is single-employee scoped. `All` and uncommitted selection lists may still help discovery and employee search, but execution must require exactly one resolved employee.

## Proposed Resolution Contract

Resolver request contract:

```csharp
public sealed class ViewTaxResolutionRequest
{
    public int PayGroupId { get; init; }
    public int WageMonth { get; init; }
    public int WageYear { get; init; }
    public string ActiveState { get; init; } = "Active";
    public string? SelectedEmployeeCode { get; init; }
}
```

Input authority:

- `PayGroupId`
- `WageMonth`
- `WageYear`
- `ActiveState`
- `SelectedEmployeeCode`

Internally derived context:

- `FinancialYear`
- resolved wage-period dates

Resolver output:

- `ResolutionStatus`
- `ResolutionMode`
- `SurfaceKind`
- `ModuleKey`
- normalized execution context

## Proposed Resolution Table

| Legacy Context | Resolution Status | Resolution Mode | Surface Kind | Module Key |
| --- | --- | --- | --- | --- |
| pay group missing | ValidationError | Filter | Unknown | n/a |
| employee not selected | FilterMode | Filter | Unknown | n/a |
| multiple employees implied | FilterMode | Filter | Unknown | n/a |
| exactly one employee selected | Success | Execute | TaxDataSharedHost | `tax-data` |

Notes:

- Phase 1 should assume one execution surface only: the shared tax viewer host.
- If later legacy evidence proves distinct analyst-visible tax modes inside `View Tax Data`, extend this table and add parity tests before code changes ship.
- The table names the host generically on purpose. It does not yet assert that modern `TaxEntry` is the final authority owner of legacy `GetViewTaxData`.

## Financial Year Normalization Rule

Current web `TaxEntry` uses `FinancialYear`.

Legacy `View Tax Data` uses month/year context.

So `View Tax Data` should keep month/year as the user-facing authority and derive `FinancialYear` internally:

- `Apr` to `Dec` resolves to the same calendar year
- `Jan` to `Mar` resolves to the prior financial-year start

This mirrors the salary pattern of keeping legacy context visible while hiding modern execution-specific routing details.

## ActiveState Authority

Decision:

`ActiveState` affects employee discovery/search only.

Authority:

Validated against legacy:

- `D:\CODEX\PayTrak\PayTrak\frmViewTaxData.cs`
- `D:\CODEX\PayTrak\PaytrakLive_17052026.sql` procedure `GetViewTaxData`

Validated behavior:

- `chkShowInactive` changes employee loading/search behavior
- `GetViewTaxData` retrieval accepts only `EmpCode + Month + Year`
- retrieval does not take `ActiveStatusId`
- retrieval does not apply an active/inactive filter in the stored procedure

Impact:

Selected inactive employees remain retrievable historically if matching `EmpCode + Month + Year` data exists.

Guardrail:

Do not introduce `ActiveState` as a retrieval filter unless new legacy authority proves that behavior.

## Shared Host Direction

Recommended first implementation target:

- build a dedicated `ViewTaxData` page under `Utilities`
- reuse the salary-style employee drawer / employee-selection host
- enforce single employee selection in the drawer flow
- load the resolved tax data inside the shared `View Tax Data` host where possible

Why this direction:

- it matches the legacy screenshot shape better than link-card navigation
- it removes web-only surface choice from the analyst workflow
- it preserves freedom to implement a dedicated tax-view retrieval path if `TaxEntry` reuse turns out to be a poor fit

## UI Alignment Guidance

The implementation should also align visually and structurally with the modernized `Utilities/ViewSalaryData` screen, even if the tax execution rules are simpler.

Reference baseline:

- `D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Views\Utilities\ViewSalaryData.cshtml`
- `D:\CODEX\PaytrakWeb\PayTrakWeb.Web\wwwroot\js\utilities-view-salary-data.js`

Recommended layout direction:

- keep the page as one dedicated Utilities workspace instead of a generic operational placeholder
- use the same top-to-bottom rhythm as `ViewSalaryData`:
  - header
  - context card
  - filter/action row
  - results card
  - employee drawer
- preserve the current Utilities web language for spacing, button sizing, and card structure so both screens feel like the same family

### Control Placement

Recommended placement, based on `ViewSalaryData` and the legacy `View Tax Data` screenshot:

- top row:
  - `Pay Group`
  - pay-group description
  - `Month`
  - `Year`
  - derived period or financial-year display
  - primary `Find` button
- secondary row:
  - employee selection trigger
  - active/inactive toggle if retained
  - tax-specific status or context hint if needed
- action row:
  - `Refresh`
  - `Clear`
  - `Close`

Important UI rule:

Do not place `Tax Entry`, `Tax Adjustment`, and `Tax Import` as parallel surface cards on the page. Those are implementation destinations, not primary controls in the `View Tax Data` experience.

### Employee Drawer Pattern

The employee selection experience should closely follow `ViewSalaryData`:

- use a right-side drawer instead of a separate navigation hop
- keep the drawer launch button in the main filter area
- include:
  - entry mode area if needed
  - `Load Employees`
  - employee search box
  - employee grid
  - single-select action
  - `Clear`
  - `Hide`
- preserve the fast-search behavior on employee code and employee name
- show total count and current selected count in the drawer header

Tax-specific rule:

The drawer is owned by single-selection semantics. It may support discovery and search, but execution must still resolve to one employee only. Multi-select affordances should not appear unless later legacy evidence proves them necessary.

Selection persistence scope:

Page lifetime only.

Do not introduce employee-selection authority in:

- `localStorage`
- cookies
- querystring persistence beyond the current request
- hidden client-side state treated as long-term authority

### Results Host Alignment

The bottom section should behave like the salary shared-host area:

- empty state before load
- validation message when no employee is selected
- loaded tax grid or tax detail host after resolution
- consistent card title and row-count/status treatment

If the first implementation reuses `TaxEntry` data internally, the shared host should still feel like `View Tax Data`, not like a full route jump into a different module shell.

## Execution Rule

Only `ResolutionStatus = Success` may invoke tax retrieval or downstream routing.

Guardrail:

- `FilterMode` must never auto-execute
- validation failures must never auto-execute
- unresolved employee search states must never auto-execute
- the presence of one or more employees in the loaded drawer must never justify opening the first match automatically

### Interaction Notes

Mirror the salary page interaction model where it fits:

- `Find` resolves pay-group and period context
- `Load Employees` opens or refreshes the employee list within the drawer
- selecting an employee should prepare the single resolved target cleanly
- `Get Records` or equivalent load action should execute only after one employee is resolved
- reopening the drawer should preserve the current employee selection

### Styling Guidance

For implementation parity, prefer reusing or adapting the salary page structure before inventing a new layout:

- similar card widths and spacing
- similar form-field sizing
- similar button hierarchy
- similar drawer/backdrop treatment
- similar table density and empty-state presentation

The tax screen does not need to be identical, but it should clearly read as the tax counterpart of `ViewSalaryData`.

## Migration Plan

1. Replace the generic `UtilitiesOperational/ViewTaxData` placeholder with a dedicated `ViewTaxData` page.
2. Remove the `Tax Entry`, `Tax Adjustment`, and `Tax Import` link cards from the user-facing `View Tax Data` screen.
3. Introduce `IViewTaxDataSurfaceResolver` and a concrete resolver that enforces:
   - pay group required
   - exactly one employee required
   - internal derivation of financial year
4. Add parity tests that freeze the initial routing contract:
   - missing pay group -> validation
   - no employee -> filter mode
   - single employee -> `tax-data`
5. Add a `ViewTaxData` view model and controller flow similar to salary:
   - find/load context
   - load employees
   - get records
   - shared-host execution
6. Evaluate whether `ITaxWorkspaceService` can safely back the first execution path:
   - validate data shape
   - validate read-only compatibility
   - validate absence of workflow-coupled assumptions
   - introduce a dedicated tax-view retrieval service if reuse distorts the viewer contract
7. Keep tax adjustment and tax import reachable from their own modules, but not as analyst-facing authority inside `View Tax Data`.
8. Revisit only if stronger legacy evidence proves that `GetViewTaxData` actually multiplexed more than one tax surface.

## Non-goals

- No permanent link-card chooser inside `View Tax Data`
- No user-facing `selectedViewerKey`
- No new analyst-visible `FinancialYear` authority if legacy month/year already exists
- No automatic launch for `All` or unresolved employee selections
- No assumption that salary component/calculation filters must exist in tax
- No forced merge of tax adjustment/import behavior into the initial shared host without legacy proof
- No assumption that `TaxEntry` already equals legacy `GetViewTaxData`

## Recommended Verification

The first implementation should be verified against these scenarios:

| Scenario | Expected |
| --- | --- |
| pay group selected, employee not selected | prompt to choose one employee |
| pay group selected, one employee selected | shared host loads tax data |
| employee drawer reopened after load | existing single selection remains visible |
| page layout review against `ViewSalaryData` | control placement stays visually aligned |
| employee drawer search | filters employee code and name cleanly |
| empty screen before load | shared-host empty state renders consistently |
| Jan/Feb/Mar period | financial year derives correctly |
| Apr/May period | financial year derives correctly |
| direct deep link to `ViewTaxData` with stale employee code | validation or graceful reset |

## Open Questions

These do not block the plan, but they should be answered during implementation:

- Should the first shared host render tax data directly in `ViewTaxData`, or redirect into `TaxEntry` while preserving the hidden resolution contract?
- Does legacy `GetViewTaxData` include adjustment data, or only declaration/proof-style tax rows?

## Contract-Test Additions

Add parity tests to protect the newly validated `ActiveState` behavior:

| Scenario | Expected |
| --- | --- |
| inactive employee selected manually | tax retrieval succeeds when matching `EmpCode + Month + Year` data exists |
| `ActiveState` toggle changes employee discovery | employee list changes |
| `ActiveState` toggle during retrieval path | tax retrieval semantics do not change |

Purpose:

Prevent future regression where `ActiveState` is incorrectly added to the tax retrieval path.

## Final Position

`View Tax Data` should follow the same architectural move as `View Salary Data`:

- keep legacy analyst authority on the page
- move surface resolution behind the page
- treat modern execution routes as internal implementation details

Unlike salary, the initial tax contract is probably much simpler. The strongest current plan is a single-employee resolver with a generic `TaxDataSharedHost` target that normalizes legacy month/year context without exposing web-only surface choices to the user or prematurely treating `TaxEntry` as business truth.
