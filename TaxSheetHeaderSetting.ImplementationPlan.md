# Tax Sheet Header Setting Implementation Plan

## Purpose

This note analyzes the legacy `Utilities -> Tax Sheet Header Setting` screen and defines an implementation plan that aligns with the current PayTrak web architecture.

It is intentionally a modernization plan, not a direct WinForms translation.

## Source Basis

Primary evidence:

- legacy form: `D:\CODEX\PayTrak\PayTrak\frmTaxSheetHeaders.cs`
- legacy designer: `D:\CODEX\PayTrak\PayTrak\frmTaxSheetHeaders.Designer.cs`
- legacy persistence helper: `D:\CODEX\PayTrak\PayTrak.Repository\PaySheetHeadersRepository.cs`
- schema and procedures: `D:\CODEX\PayTrak\PaytrakLive_17052026.sql`
- current web placeholder route: `D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\UtilitiesOperationalController.cs`
- current aligned sibling implementation: `D:\CODEX\PaytrakWeb\PayTrakWeb.Web\Controllers\UtilitiesPaySheetHeaderController.cs`
- architecture guidance: `D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md`

## Legacy Behavior Summary

The legacy screen is a global metadata configuration workspace for tax-report column behavior.

Observed behavior:

- no pay-group selector
- one full editable grid
- data is loaded by `uspgetTaxPaySheetHeader`
- each row represents a component or tax component
- columns include:
  - `ShortName`
  - `ComponentType`
  - `SequenceOrder`
  - `TaxSheet`
  - `OneTimeTax`
  - `TaxArrear`
- `ShortName` and `ComponentType` are read-only
- the remaining columns are editable
- save flow performs backup, then deletes all rows from `TaxHeaderSettingMaster`, then reinserts the full submitted grid

## Legacy Data Contract

### Primary table

`TaxHeaderSettingMaster`

Fields:

- `Id`
- `TaxColumnName`
- `ComponentType`
- `SequenceOrder`
- `TaxSheet`
- `OneTimeTax`
- `Arrear`
- `CreatedOn`
- `CreatedBy`

### Backup table

`TaxHeaderSettingMasterBackUp`

### Backup procedure

`TaxHeaderSettingBackUp`

This truncates backup storage and copies the full current state before replacement.

### Load procedure

`uspgetTaxPaySheetHeader`

This procedure:

- builds a merged list from `ComponentMaster` and `TaxComponentMaster`
- left joins existing `TaxHeaderSettingMaster` rows
- returns already-sequenced rows first
- returns unconfigured rows after that

That means the legacy load surface is already the right canonical source for the editable workspace.

### Synchronization procedure

`SyncTaxComponentSequenceOrder`

This procedure updates `TaxComponentMaster.SeqOrder` from `TaxHeaderSettingMaster.SequenceOrder` for `ComponentType = 'T'`.

This is not optional plumbing. It is part of the effective write contract for the workspace because downstream tax component ordering can diverge if the sync is skipped.

## Actual Runtime Role

Although the screen appears in `Utilities`, the SQL estate shows that this table is broader than UI metadata.

`TaxHeaderSettingMaster` acts as a global reporting schema authority consumed by:

- tax sheet generation
- tax register generation
- Form16 export flows
- tax declaration flows
- tax-oriented dynamic report construction

So the screen should be implemented as a dedicated metadata workspace, but it should be treated internally as a global tax reporting metadata authority, not as a lightweight cosmetic settings page.

## Architectural Reading

This module belongs to the same business family as pay-sheet header settings, but it is not the same workspace shape.

Important differences from `Pay Sheet Header Setting`:

- tax-sheet settings are global, not pay-group scoped
- legacy UI is grid-based, not dual-list transfer based
- the record shape contains multiple boolean flags, not just sequence and required state
- save semantics replace the entire global dataset, not one pay-group subset
- the saved sequence is operationally authoritative for downstream report shape

Important alignment with the current web code:

- it is still a `Utilities` metadata configuration screen
- it should have a dedicated controller, not stay inside `UtilitiesOperationalController`
- it should use controller -> business service -> repository -> SQL layering
- it should use DTO/view-model contracts, not `DataTable` above the repository layer
- it should preserve the current navigation facade vocabulary

## Recommended Target Shape

### Web route

Create a dedicated controller:

- `UtilitiesTaxSheetHeaderController`

Route:

- `Utilities/TaxSheetHeaderSetting`

This aligns with the existing dedicated controller pattern already used by:

- `UtilitiesPaySheetHeaderController`
- `UtilitiesCopyComponentController`
- `UtilitiesMailEmployeesController`

### Business family

Model it under the existing metadata configuration family, not as a report and not as an operational viewer.

### Workspace shape

Use a single editable table workspace:

- load current editable rows
- allow ordered row movement
- allow boolean toggles
- validate before save
- persist as full replacement snapshot

## Recommended Layering

### Web

Add:

- controller
- workspace view model
- Razor view
- page-specific JavaScript for client-side row ordering and dirty-state handling
- page-specific CSS only if the current shared utility styles are insufficient

### Business

Add a dedicated workspace service and DTOs for the tax header screen.

Align with the existing solution structure:

- interface in `PayTrakWeb.Business\Abstractions`
- implementation in `PayTrakWeb.Business\Services`
- DTOs in `PayTrakWeb.Business\Dtos\Utilities`

Do not introduce a new `Business\Utilities\TaxSheetHeaderSetting\...` subtree for Slice 1 because existing Utilities workspace contracts in this solution do not use that layout.

Recommended service contract:

```csharp
public interface ITaxSheetHeaderSettingWorkspaceService
{
    Task<TaxSheetHeaderSettingWorkspaceDto> BuildAsync();
    Task<OperationResultDto> SaveAsync(
        string workspaceVersion,
        IReadOnlyList<TaxSheetHeaderSettingRowDto> rows,
        string ownerId);
}
```

Recommended DTO shape:

```csharp
public sealed class TaxSheetHeaderSettingWorkspaceDto
{
    public string WorkspaceVersion { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetHeaderSettingRowDto> Rows { get; set; } = [];
}

public sealed class TaxSheetHeaderSettingRowDto
{
    public string TaxColumnName { get; set; } = string.Empty;
    public string ComponentType { get; set; } = string.Empty;
    public decimal SequenceOrder { get; set; }
    public bool TaxSheet { get; set; }
    public bool OneTimeTax { get; set; }
    public bool Arrear { get; set; }
}
```

### Data

Add a dedicated repository for this workspace rather than overloading `PaySheetHeaderSettingRepository`.

Align with the existing solution structure:

- interface in `PayTrakWeb.Data\Abstractions`
- implementation in `PayTrakWeb.Data\Repositories\Utilities`
- records in `PayTrakWeb.Data\Models\Utilities`

Do not create a `Data\Repositories\Utilities\Records\...` subtree for Slice 1. Existing data records for utility workspaces live under `Models\Utilities`.

Recommended repository contract:

```csharp
public interface ITaxSheetHeaderSettingRepository
{
    Task<IReadOnlyList<TaxSheetHeaderSettingRecord>> GetWorkspaceRowsAsync();

    Task<string> GetWorkspaceVersionAsync();

    Task ReplaceAsync(
        IReadOnlyList<TaxSheetHeaderSettingRecord> rows,
        string createdBy);
}
```

Repository responsibilities:

- call `uspgetTaxPaySheetHeader` for load
- generate a stable workspace version from persisted rows
- execute backup semantics
- replace `TaxHeaderSettingMaster` inside a SQL transaction
- execute `SyncTaxComponentSequenceOrder` inside the same SQL transaction
- write created-by and created-on metadata

### Existing Type Boundary

The solution already contains tax-sheet reporting types such as:

- `TaxSheetWorkspaceDto`
- `TaxHeaderMetadataRecord`
- `IUtilitiesTaxSheetWorkspaceRepository`

The new header-settings workspace should remain separate from those report-generation abstractions.

Recommended names:

- `ITaxSheetHeaderSettingWorkspaceService`
- `TaxSheetHeaderSettingWorkspaceService`
- `ITaxSheetHeaderSettingRepository`
- `TaxSheetHeaderSettingRepository`
- `TaxSheetHeaderSettingWorkspaceDto`
- `TaxSheetHeaderSettingRowDto`
- `TaxSheetHeaderSettingRecord`

Avoid broader names that could blur the boundary with the existing tax-sheet execution stack.

## Sequence Semantics

`SequenceOrder` is not just presentation state.

The SQL estate uses it repeatedly as ordered schema authority for:

- report column ordering
- export ordering
- tax sheet rendering
- dynamic SQL projection order

Implementation consequence:

- treat sequence as business-significant metadata
- normalize final persisted sequence deterministically
- reject invalid active ordering combinations before save

## Validation Rules

Apply validation in the business service, not in the controller.

Recommended rules:

- ignore blank `TaxColumnName` rows
- reject duplicate `TaxColumnName + ComponentType` combinations
- reject negative sequence values
- normalize null sequence values to `0`
- preserve global save semantics across all rows
- require `SequenceOrder > 0` when any of `TaxSheet`, `OneTimeTax`, or `Arrear` is true
- require unique `SequenceOrder` among rows where any of `TaxSheet`, `OneTimeTax`, or `Arrear` is true

These should be mandatory because downstream procedures order dynamic output by `SequenceOrder`.

## Concurrency Contract

The legacy desktop workflow behaved close to single-user editing. The web workspace will not.

Without concurrency protection, the following stale-write problem is likely:

- admin A loads the workspace
- admin B loads the workspace
- admin A saves
- admin B saves later
- admin A changes are silently overwritten

Recommended contract:

- include a lightweight workspace version in the loaded model
- reject save when the submitted version no longer matches the persisted state
- return a refresh-required error message rather than silently overwriting

Recommended version sources, in order of preference:

1. database-derived hash across current persisted rows
2. a dedicated version table if later needed

This should be part of the initial implementation, not a deferred enhancement.

Recommended version generation:

- read persisted rows ordered by `ComponentType`, `SequenceOrder`, `TaxColumnName`
- concatenate:
  - `TaxColumnName`
  - `ComponentType`
  - `SequenceOrder`
  - `TaxSheet`
  - `OneTimeTax`
  - `Arrear`
- compute SHA256 across that canonical ordered payload

This avoids timestamp precision problems and does not require schema change.

## UI Recommendation

Do not reuse the pay-sheet dual-list UI.

Recommended screen structure:

1. hero and status area aligned with existing utilities pages
2. workspace card with:
   - fetch or refresh action
   - editable table
   - save action
3. table columns:
   - tax column
   - component type
   - sequence order
   - include in tax sheet
   - include in one-time tax
   - include in arrear

Useful enhancements that fit the web better than WinForms:

- sort rows by sequence, then component name on initial load
- client-side dirty-state indicator
- disabled save button while posting
- sticky table header for long lists
- move up/down actions or drag-and-drop ordering instead of free sequence typing

Preferred interaction model:

- user reorders rows visually
- service renormalizes active sequence values during save
- repository persists deterministic sequence values

This reduces accidental collisions and better matches how users think about ordering.

## Save Semantics

Preserve the legacy replacement model for parity:

1. load submitted rows
2. validate and normalize in the service
3. verify workspace version is still current
4. repository starts SQL transaction
5. repository executes backup copy
6. repository deletes current `TaxHeaderSettingMaster` rows
7. repository inserts normalized rows
8. repository executes `SyncTaxComponentSequenceOrder`
9. commit transaction

Do not convert this first version into row-level patch updates. The legacy module is clearly designed around snapshot replacement.

Locked Slice 1 pipeline:

`Build Workspace -> Load rows -> Generate WorkspaceVersion -> Return DTO`

`Save -> Validate rows -> Normalize ordering -> Compare WorkspaceVersion -> Begin SQL transaction -> TaxHeaderSettingBackUp -> Delete TaxHeaderSettingMaster -> Insert normalized rows -> SyncTaxComponentSequenceOrder -> Commit`

## Navigation And Wiring Changes

Replace the placeholder menu target with the dedicated controller route.

Required updates:

- add `UtilitiesTaxSheetHeaderController`
- update sidebar active-state logic in `_Layout.cshtml`
- remove or stop using the placeholder action in `UtilitiesOperationalController`
- register the new service and repository in dependency injection

## Recommended Delivery Slices

### Slice 1: Foundation

- add DTOs under `PayTrakWeb.Business\Dtos\Utilities`
- add interface under `PayTrakWeb.Business\Abstractions`
- add implementation under `PayTrakWeb.Business\Services`
- add repository interface under `PayTrakWeb.Data\Abstractions`
- add record model under `PayTrakWeb.Data\Models\Utilities`
- add repository implementation under `PayTrakWeb.Data\Repositories\Utilities`
- add repository load, version, and replace implementation
- register DI in the existing business and data service collection extension files

### Slice 2: Workspace Host

- add dedicated controller
- add view model
- add Razor view with editable grid
- include workspace version in the form contract
- add status and error feedback flow using `TempData`

### Slice 3: Client Ergonomics

- add JavaScript for row ordering and dirty-state support
- add responsive styling
- ensure checkbox and hidden version field naming binds correctly on post

### Slice 4: Verification

- test load against real data
- test save and reload parity
- verify backup procedure is called
- verify `SyncTaxComponentSequenceOrder` is called and `TaxComponentMaster.SeqOrder` changes accordingly
- verify stale workspace saves are rejected
- verify rows with `SequenceOrder = 0` still display and persist correctly
- verify downstream tax-sheet and tax-register flows continue reading the table correctly
- verify rollback behavior when insert fails after backup and delete:
  - `TaxHeaderSettingMaster` remains unchanged
  - `TaxComponentMaster.SeqOrder` remains unchanged
  - the full transaction is rolled back

## Parity Risks

### Risk 1: Sequence precision mismatch

Legacy schema uses `numeric(18,2)` while older repository code sets scale `3`.

Recommendation:

- use `decimal` in C#
- persist with scale compatible with the actual table definition
- avoid silently truncating if the UI ever allows decimals

### Risk 2: Hidden dependency breadth

`TaxHeaderSettingMaster` is consumed by multiple downstream tax report and export queries.

Recommendation:

- treat this table as shared report schema metadata
- verify report outputs after save, especially tax sheet and tax register exports

### Risk 3: Global replacement scope

Unlike pay-sheet headers, this save affects the whole installation.

Recommendation:

- keep the workspace clearly labeled as global configuration
- do not introduce pay-group filtering
- consider future audit surfacing, but do not block parity on it

### Risk 4: Stale snapshot overwrite

Web concurrency introduces overwrite risk that the desktop flow largely avoided.

Recommendation:

- require version match on save
- fail fast on stale workspaces

## What Not To Do

Do not implement this as:

- another placeholder inside `UtilitiesOperationalController`
- a pay-group-scoped clone of pay-sheet headers
- a direct `DataTable`-bound MVC screen above the repository layer
- a report page under `ReportsDocumentController`
- a partial port that saves only selected rows without preserving replacement semantics

## Implementation Decision

The best-fit modernization path is:

- dedicated `Utilities` controller
- dedicated tax header workspace service
- dedicated tax header repository
- grid-based Razor workspace
- transactional backup-and-replace persistence
- transactional `SyncTaxComponentSequenceOrder`
- mandatory active-sequence validation
- initial stale-write protection
- shared visual language with existing utility configuration screens

This preserves legacy semantics while staying aligned with the current web architecture instead of forcing the screen into the wrong host shape.
