# TODO: Employee Lookup and Typeahead Consolidation

## Status

In progress.

Completed first slice:

- shared `IEmployeeLookupRepository`
- shared `IEmployeeLookupService`
- LIC Details migrated to shared lookup through `DeclarationEntryService`
- Rent Receipt migrated to shared lookup through `DeclarationEntryService`

## Why this matters

Employee lookup/typeahead currently works, but it is not yet a single shared process flow. Different modules load employees through different repositories and slightly different SQL/SP paths. That can create drift in:

- active/inactive employee filtering
- employee name formatting
- paygroup isolation behavior
- search behavior
- JSON response shape
- drawer/typeahead UX consistency

The modernization rule should remain:

Modernize the lookup access path without changing legacy payroll semantics.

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

## Recommended target shape

Introduce a shared paygroup-scoped lookup boundary:

```text
Web module
    →
EmployeeLookupService
    →
EmployeeLookupRepository
    →
Legacy employee authority query/SP
```

Suggested contracts:

```csharp
public sealed class EmployeeLookupRequest
{
    public int PayGroupId { get; set; }
    public string? SearchText { get; set; }
    public bool ActiveOnly { get; set; } = true;
}

public sealed class EmployeeLookupResult
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
}
```

## Important design rules

- Do not expose a generic "execute employee SQL" endpoint.
- Do not bypass legacy employee semantics where a legacy SP is required.
- Prefer one shared JSON response shape for employee drawers/typeahead.
- Keep paygroup isolation mandatory for transaction workspaces.
- Make active/inactive filtering explicit in the contract instead of hidden per repository.
- Keep Employee Master maintenance separate from transaction employee selection unless proven otherwise.

## Suggested implementation steps

1. Create `IEmployeeLookupService` in Business.
2. Create `IEmployeeLookupRepository` in Data.
3. Decide whether the default authority should call `USPGetEmployeeDetail` or direct `dbo.Employees` SQL. Current first slice uses direct `dbo.Employees` SQL with explicit `ActiveOnly`.
4. Standardize output: `Id`, `EmployeeCode`, `EmployeeName`.
5. Add optional `SearchText` support server-side.
6. Migrate LIC Details and Rent Receipt first because they already use a drawer and are lower payroll-risk.
7. Migrate future transaction data-entry modules to the shared lookup from the start.
8. Evaluate whether existing `TransactionEmployeeService` should wrap or delegate to the new lookup service.
9. Only then consider Salary Detail master migration, because that flow also involves selection persistence.
10. Leave Employee Master alone unless a read-only lookup endpoint is specifically needed.

## Verification scenarios

For each migrated module:

- paygroup with employees returns rows
- paygroup without employees returns empty list without failure
- invalid paygroup fails with a clear validation message
- inactive employees are included/excluded according to the module contract
- search by employee code works
- search by employee name works
- drawer/typeahead filtering displays only table rows, no separate suggestion list
- ESC resets search text before closing the drawer
- selected employee code/name populate the workspace filters correctly

## Non-goals

Do not use this backlog item to:

- redesign employee master maintenance
- change payroll employee eligibility semantics
- alter employee database schema
- replace payroll SPs
- create a generic dynamic lookup framework
