# TODO: Employee Search Platform and Typeahead Consolidation

## Status

In progress.

Completed first slice:

- shared `IEmployeeLookupRepository`
- shared `IEmployeeLookupService`
- LIC Details migrated to shared lookup through `DeclarationEntryService`
- Rent Receipt migrated to shared lookup through `DeclarationEntryService`

Direction update:

- Treat this as an Employee Search Platform, not only employee lookup.
- Keep the existing `IEmployeeLookupService` path temporarily as a compatibility adapter.
- New implementation work should use `Common/EmployeeSearch` contracts and services.

## Why this matters

Employee lookup/typeahead currently works, but it is not yet a single shared process flow. Different modules load employees through different repositories and slightly different SQL/SP paths. That can create drift in:

- active/inactive employee filtering
- employee name formatting
- display text formatting
- paygroup isolation behavior
- search behavior
- paging behavior
- JSON response shape
- drawer/typeahead UX consistency
- selection checkbox behavior

The modernization rule remains:

```text
Modernize the employee search access path without changing legacy payroll semantics.
```

## Current lookup paths found

### Shared Transaction Workspace

Used by:

- Salary Details - Variable Earnings
- Salary Details - Variable Deductions
- Salary Details - Variable Others
- Adjustment Entry - Earnings
- Adjustment Entry - Deductions
- Adjustment Entry - Others

Current path:

- `PayTrakWeb.Web/Controllers/TransactionWorkspaceController.cs`
- `PayTrakWeb.Business/Services/TransactionEmployeeService.cs`
- `PayTrakWeb.Data/Repositories/Legacy/TransactionEmployeeRepository.cs`
- Legacy SP: `USPGetEmployeeDetail`

This is currently the most centralized transaction employee drawer flow.

### LIC Details and Rent Receipt

Status: migrated to shared employee lookup.

Current path:

- `PayTrakWeb.Web/Controllers/LicDetailsController.cs`
- `PayTrakWeb.Web/Controllers/RentReceiptController.cs`
- `PayTrakWeb.Business/Transactions/Declarations/Services/DeclarationEntryService.cs`
- `PayTrakWeb.Business/Services/EmployeeLookupService.cs`
- `PayTrakWeb.Data/Repositories/EmployeeLookupRepository.cs`
- Direct SQL against `dbo.Employees`

Current behavior:

- filters by `PayGroupId`
- excludes `ActiveStatusId = 2`
- formats name using `Name + MiddleName + LastName`

### Salary Detail Master Screens

Current path:

- `PayTrakWeb.Web/Controllers/SalaryDetailController.cs`
- `PayTrakWeb.Business/Services/SalaryDetailService.cs`
- `PayTrakWeb.Data/Repositories/SalaryDetailRepository.cs`
- Direct SQL against `Employees`

Current behavior:

- filters by `PayGroupId`
- returns `Id`, `EmpCode`, `Name`
- does not currently use the same name formatting or active-status filter as declarations

### Leave Entry

Current path:

- `PayTrakWeb.Business/Transactions/LeaveEntry/Services/LeaveEntryWorkspaceService.cs`
- `PayTrakWeb.Data/Repositories/Transactions/LeaveEntryRepository.cs`
- Direct SQL against `dbo.Employees`

Current behavior:

- validates a typed employee code by `PayGroupId`
- does not currently use the shared employee drawer/typeahead flow

### Employee Master

Current path:

- `PayTrakWeb.Web/Controllers/EmployeesController.cs`
- `PayTrakWeb.Business/Services/EmployeeService.cs`
- `PayTrakWeb.Data/Repositories/EmployeeRepository.cs`

This is employee maintenance, not paygroup-scoped transaction selection. Do not force it into the same flow unless there is a clear shared read-only lookup use case.

## Final target shape

Introduce one shared paygroup-scoped Employee Search Platform:

```text
UI module
    -> Common employee search drawer/typeahead
    -> EmployeeSearchController
    -> IEmployeeSearchService
    -> IEmployeeScopeResolver / IEmployeeSelectionParser / IEmployeeFilterProvider
    -> IEmployeeSearchAuthority
    -> Stored procedure or SQL authority
    -> EmployeeSearchResult
```

### Business

```text
PayTrakWeb.Business
  /Abstractions/Common/EmployeeSearch
    IEmployeeSearchService
    IEmployeeScopeResolver
    IEmployeeSelectionParser
    IEmployeeFilterProvider
    IEmployeeSearchAuthority

  /Services/Common/EmployeeSearch
    EmployeeSearchService
    EmployeeScopeResolver
    EmployeeSelectionParser
    EmployeeFilterProvider
    StoredProcedureEmployeeSearchAuthority
    SqlEmployeeSearchAuthority

  /Dtos/Common/EmployeeSearch
    EmployeeSearchRequest
    EmployeeSearchResult
    EmployeeSearchEmployee
    EmployeeFilterOption
    EmployeeFilterValue
    EmployeeScope
```

### Data

```text
PayTrakWeb.Data
  /Abstractions/Common
    IEmployeeSearchRepository

  /Repositories/Common
    EmployeeSearchRepository
```

### Web

```text
PayTrakWeb.Web
  /Controllers/Common
    EmployeeSearchController

  /ViewModels/Common/EmployeeSearch
    EmployeeSearchDrawerViewModel

  /Views/Shared/EmployeeSearch
    _EmployeeSearchDrawer.cshtml

  /wwwroot/css/common
    employee-search.css

  /wwwroot/js/common
    employee-search.js
```

## Authority rule

Do not leave SP vs SQL authority unresolved per screen.

Freeze this rule:

```text
If a legacy stored procedure exists and owns business semantics
    use stored procedure authority

Otherwise
    use SQL authority
```

Use an authority abstraction so the service contract remains stable:

```csharp
public interface IEmployeeSearchAuthority
{
    Task<EmployeeSearchResult> SearchAsync(
        EmployeeSearchRequest request,
        CancellationToken cancellationToken = default);
}
```

Implementations:

```text
StoredProcedureEmployeeSearchAuthority
SqlEmployeeSearchAuthority
```

The service should not contain module-level SQL/SP branching. Authority selection should be explicit and centralized.

## Request contract

Use `EmployeeSearchRequest` as the canonical request object for drawer, typeahead, selection, and validation flows:

```csharp
public sealed class EmployeeSearchRequest
{
    public int PayGroupId { get; init; }

    public string? SearchText { get; init; }

    public bool ActiveOnly { get; init; } = true;

    public bool IncludeTerminatedEmployees { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 50;

    public EmployeeSearchMode Mode { get; init; } = EmployeeSearchMode.Drawer;

    public EmployeeScopeMode ScopeMode { get; init; } = EmployeeScopeMode.All;

    public IReadOnlyCollection<string> EmployeeCodes { get; init; } = [];

    public string? EmployeeCodesRaw { get; init; }

    public string? FilterKey { get; init; }

    public string? FilterValue { get; init; }
}
```

Modes:

```csharp
public enum EmployeeSearchMode
{
    Drawer,
    Validation,
    ExactLookup
}
```

Scope modes:

```csharp
public enum EmployeeScopeMode
{
    All,
    SelectedEmployees,
    FilterWith
}
```

`IncludeTerminatedEmployees` is a UI-friendly flag. Internally:

```csharp
ActiveOnly = !request.IncludeTerminatedEmployees;
```

## Result contract

Use one response shape everywhere:

```csharp
public sealed class EmployeeSearchResult
{
    public IReadOnlyList<EmployeeSearchEmployee> Employees { get; init; } = [];

    public IReadOnlyList<string> NormalizedEmployeeCodes { get; init; } = [];

    public int TotalCount { get; init; }

    public int Page { get; init; }

    public int PageSize { get; init; }
}

public sealed class EmployeeSearchEmployee
{
    public int Id { get; init; }

    public string EmployeeCode { get; init; } = string.Empty;

    public string EmployeeName { get; init; } = string.Empty;

    public string DisplayText { get; init; } = string.Empty;
}
```

`DisplayText` should be generated once by the platform, for example:

```text
EMP001 - John Smith
```

UI modules should not reassemble display text differently.

## Platform-owned behavior

The Employee Search Platform owns:

- paygroup-scoped employee retrieval
- mandatory paygroup validation
- active/inactive employee filtering
- Include Terminated Employees behavior
- search by employee code
- search by employee name
- paging
- employee display text formatting
- employee name formatting
- All Employees scope
- Selected Employees scope
- Filter With scope
- comma-separated employee parsing
- filter option/value lookup
- shared drawer table styling
- shared drawer typeahead behavior
- shared selection checkbox behavior

Supported filter types:

- `BANK`
- `CATEGORY`
- `COSTCENTRE`
- `DEPARTMENT`
- `DESIGNATION`
- `DIVISION`
- `GRADE`
- `LOCATION`
- `PAYMODE`
- `LEVEL`
- `TDS LOCATION`
- `LEAVE GROUP`
- `PROCESS STATUS`
- `LWF SLAB`

## Platform non-ownership

The platform should not own screen-specific meaning:

- Pay Sheet report execution
- Tax Sheet tax-specific behavior
- transaction component semantics
- leave-entry business rules beyond employee validation
- reconciliation finalization rules
- Employee Master maintenance
- payroll eligibility changes

Screens should ask:

```text
Which employees belong to this scope?
```

Screens should still decide:

```text
What does this module do with those employees?
```

## Shared UI requirements

All screens using employee drawer/typeahead should derive from:

```text
/Views/Shared/EmployeeSearch/_EmployeeSearchDrawer.cshtml
/wwwroot/css/common/employee-search.css
/wwwroot/js/common/employee-search.js
```

The shared drawer should provide:

- consistent drawer shell
- employee search/typeahead input
- sticky employee table header
- selection checkbox column
- Select All
- Clear
- Apply
- Hide
- Load Employees
- Total count
- Selected count
- Include Terminated Employees checkbox
- empty state
- loading state
- no-match state
- ESC behavior
- optional Filter With controls
- optional persisted-selection buttons only when the consuming module enables them

The consuming screen should only configure:

```csharp
public sealed class EmployeeSearchDrawerViewModel
{
    public string DrawerId { get; init; } = string.Empty;

    public string PayGroupSelector { get; init; } = "#payGroupId";

    public bool SupportsFilterMode { get; init; }

    public bool SupportsIncludeTerminated { get; init; } = true;

    public bool SupportsPersistedSelection { get; init; }

    public string SelectedCodesInputName { get; init; } = "selectedEmployeeCodes";
}
```

## Important design rules

- Do not expose a generic "execute employee SQL" endpoint.
- Do not bypass legacy employee semantics where a legacy SP is required.
- Do not let each module choose SP vs SQL independently.
- Prefer one shared JSON response shape for employee drawers/typeahead.
- Keep paygroup isolation mandatory for transaction and utilities workspaces.
- Make active/inactive filtering explicit in the contract.
- Support Include Terminated Employees consistently.
- Keep Employee Master maintenance separate from transaction employee selection unless proven otherwise.
- Keep the existing `IEmployeeLookupService` only as a temporary adapter during migration.

## Suggested implementation steps

1. Finalize `Common/EmployeeSearch` request/result DTOs with `IncludeTerminatedEmployees`, paging, search mode, scope mode, and `DisplayText`.
2. Add `IEmployeeSearchAuthority`.
3. Implement `SqlEmployeeSearchAuthority`.
4. Implement `StoredProcedureEmployeeSearchAuthority` for SP-backed flows such as transaction workspace where legacy semantics are owned by `USPGetEmployeeDetail`.
5. Add `EmployeeSearchController` under `Controllers/Common`.
6. Build shared `_EmployeeSearchDrawer.cshtml`.
7. Build shared `employee-search.css`.
8. Build shared `employee-search.js`.
9. Refactor Pay Sheet to consume the shared drawer first.
10. Adapt the existing `IEmployeeLookupService` to delegate to `IEmployeeSearchService`.
11. Migrate LIC Details and Rent Receipt to the canonical `IEmployeeSearchService`.
12. Migrate Transaction Workspace so Variable Earnings/Deductions/Others and Adjustment modules share the platform.
13. Migrate Leave Entry exact validation.
14. Migrate Salary Detail master screens.
15. Use the platform for future modules from day one.
16. Leave Employee Master alone unless a read-only lookup endpoint is specifically needed.

## Migration order

Preferred order:

1. Pay Sheet
2. LIC Details
3. Rent Receipt
4. Transaction Workspace
5. Leave Entry
6. Salary Detail master screens
7. Future modules

Reasoning:

- Pay Sheet is the active implementation target.
- LIC/Rent already use the first shared lookup slice and are lower-risk to migrate.
- Transaction Workspace gives broad reuse impact once the platform is proven.
- Leave Entry benefits from `ExactLookup`/`Validation` mode.
- Salary Detail master screens also involve selection persistence, so migrate them after the core platform is stable.

## Verification scenarios

For each migrated module:

- paygroup with employees returns rows
- paygroup without employees returns empty list without failure
- invalid paygroup fails with a clear validation message
- employees are always scoped by `PayGroupId`
- terminated employees are excluded by default
- Include Terminated Employees includes terminated employees
- search by employee code works
- search by employee name works
- paging returns stable results
- exact employee code validation works where enabled
- selected employee codes are normalized consistently
- Filter With mode loads correct filter values
- drawer/typeahead filtering displays only table rows, no separate suggestion list
- selection checkbox state survives typeahead filtering
- Select All applies to the intended visible/all row set per configured behavior
- ESC resets search text before closing the drawer
- selected employee code/name/display text populate the workspace filters correctly

## Non-goals

Do not use this backlog item to:

- redesign Employee Master maintenance
- change payroll employee eligibility semantics
- alter employee database schema
- replace payroll stored procedures
- create a generic dynamic lookup framework
- move screen-specific payroll behavior into the employee platform
