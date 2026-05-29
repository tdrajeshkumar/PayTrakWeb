# Payroll Data Entry Engine Template

## Status

Baseline module:

- `Salary Details -> Fixed Earnings`

State:

- Implemented
- Verified
- Architecture Accepted
- Approved as template baseline

---

## Purpose

This document captures the reusable implementation pattern validated by the `Fixed Earnings` module so upcoming payroll entry modules do not rediscover architecture decisions or drift into screen-by-screen custom design.

Use this as the baseline for:

- Fixed Deduction
- Fixed Others
- Variable Earnings
- Variable Deductions
- Variable Others
- Adjustment Entry
- Tax Entry

---

## Engine Structure

```text
PayrollDataEntryEngine
|
+-- Mode Configuration
|      ComponentType
|      CalculationType
|      StoredProcedure
|      IsMasterModule
|
+-- Employee Selection
|      Typeahead
|      Select All
|      Save/Load Process List
|
+-- Dynamic Grid
|      Dictionary<string, decimal?>
|      Dynamic columns
|
+-- Repository
|      SP execution only
|
+-- Service
|      DataTable -> DTO mapping
|      Column normalization
|
\-- UI
       Bootstrap split layout
       Independent scroll containers
```

---

## Validated Design Rules

### 1. Mode configuration drives module behavior

Each payroll entry module should be activated through a `PayrollDataEntryMode` configuration object instead of spreading mode-specific values across controller, JS, and repository code.

Current validated fields:

- `Mode`
- `ComponentType`
- `CalculationType`
- `StoredProcedure`
- `IsMasterModule`

Only `FixedEarning` is registered today.

Do not register additional modes until the next module is actively being implemented.

Recommended future contract:

```csharp
public class PayrollDataEntryMode
{
    public string Mode { get; set; } = string.Empty;

    public int ComponentType { get; set; }

    public int CalculationType { get; set; }

    public string StoredProcedure { get; set; } = string.Empty;

    public bool IsMasterModule { get; set; }

    public bool AllowSave { get; set; }

    public bool AllowLoad { get; set; }

    public bool IsEmployeeSelectionRequired { get; set; }
}
```

Reason:

- future modules such as `Tax Entry` and `Adjustment Entry` may not behave identically
- controller and UI branching should come from mode configuration where possible
- capability flags are cleaner than scattering conditional logic across modules

---

### 2. Repository remains SQL-focused

Repository responsibilities:

- Execute stored procedures
- Return raw `DataTable`
- Persist `EmpToProcess`
- Use transaction boundaries for delete + insert save flow
- Log DB and SP failures

Repository should not:

- Build UI models
- Normalize `EmpName` vs `Name`
- Hardcode component columns

---

### 3. Service owns mapping and normalization

Service responsibilities:

- Convert `DataTable` to DTOs
- Normalize database naming inconsistencies
- Exclude identity columns from dynamic component generation
- Preserve stored procedure column order
- Validate search/save requests
- Return typed operation results
- Log mapping and save failures

Normalization rule already validated:

- Repository may return `Name` or `EmpName`
- Service maps both into a single DTO field

This rule must remain inside Service, not UI or Repository.

---

### 4. Dynamic component grid stays data-driven

Do not hardcode payroll components such as:

- `BASIC`
- `HRA`
- `CONVEYANCE`

Grid columns must come from SP output.

Validated behavior:

- Exclude `EmpCode`
- Exclude employee name fields
- Render remaining columns dynamically
- Preserve SP column order
- Render `null` as empty
- Render explicit numeric `0` as `0.000`

Recommended DTO shape:

```csharp
public class FixedEarningRowDto
{
    public string EmpCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public Dictionary<string, decimal?> Components { get; set; } = new();
}
```

This same pattern should be reused by the next payroll entry modules unless a later module proves a stricter type model is necessary.

Reserved identity and non-component columns should be centralized rather than hardcoded ad hoc in service or UI logic.

Recommended shared contract:

```csharp
public static class PayrollGridReservedColumns
{
    public static readonly HashSet<string> Columns =
    [
        "EmpCode",
        "Name",
        "EmpName",
        "EmployeeName",
        "Id"
    ];
}
```

Reason:

- future SP outputs may unexpectedly include helper identity fields
- exclusion logic should stay centralized
- JS should not be responsible for discovering non-component fields

---

### 5. Employee selection flow is independent from salary grid loading

Validated flow:

```text
PayGroup selected
-> Load employee grid only

Selection mode
-> Client-side typeahead filter
-> Select employees

OK
-> Call GetSalaryDetails()
-> Load dynamic salary component grid

Save
-> Persist only PayGroupId + EmpCode to EmpToProcess
```

Important constraints:

- Do not preload salary grid on pay group load
- Do not save component values
- Load should restore saved employee selection only
- Load must not auto-run `OK`

---

### 6. Save behavior must stay atomic

Current validated save model:

```text
Begin transaction
-> Delete existing EmpToProcess rows for pay group
-> Insert selected employee rows
-> Commit
-> Rollback on failure
```

This is mandatory for payroll process safety.

Do not switch to partial updates or incremental patching without a new business requirement.

---

## State Management Rules

Stale page state is a recurring payroll-screen bug class and must be treated as an explicit design concern.

On pay group change, clear:

- employee grid
- salary grid
- selected count
- loaded count
- employee search text
- selected employee cache
- current component cache

On `Clear` button:

- reset all page state

Rule:

```text
No stale state may survive context changes.
```

If a future payroll entry module keeps in-memory caches, those caches must also be cleared during pay group change and clear/reset actions.

---

### 7. UI pattern should remain consistent

Validated UI structure:

- Bootstrap split layout
- Left dynamic salary grid
- Right employee selection grid
- Bottom loaded/selected counts
- Independent scroll containers for both grids
- Horizontal scrolling for dynamic salary columns
- Existing sidebar/menu integration only

Do not introduce a new navigation pattern for each payroll module.

---

## Required API Pattern

Keep the same API response style for payroll entry modules:

- `OperationResultDto`
- `OperationResultDto<T>`

Avoid mixing:

- anonymous `Json(...)` shapes
- `PartialView(...)`
- ad hoc response contracts

unless the surrounding project pattern changes globally.

---

## Logging Requirements

Logging must exist in all three layers:

- Controller: API exceptions
- Service: mapping failures, validation failures, save failures
- Repository: stored procedure failures, transaction failures

Each new payroll entry module should preserve this same logging structure.

---

## Performance Rule for Employee Filtering

Current behavior is acceptable for moderate employee counts:

- client-side employee filtering

Validated operational note:

```text
if employee count <= 2000
    use client-side filtering
else
    switch to API-backed typeahead
```

Do not implement server filtering prematurely.

But every future payroll entry module should carry the same TODO marker so the optimization point is explicit and consistent.

---

## Recommended Next Module

Next module should be:

- `Fixed Deduction`

Reason:

It is the best test of whether the engine abstraction is actually reusable.

If `Fixed Deduction` only changes:

- title
- `ComponentType`
- stored procedure / mode configuration

then the engine design is validated.

If additional structural changes are required, fix the abstraction immediately before copying the pattern into more modules.

Do not clone the `Fixed Earnings` implementation into all remaining modules before validating `Fixed Deduction`.

---

## Module Implementation Checklist

When building the next payroll entry screen, verify:

1. Pay group load fetches employee grid only
2. Selection mode filters client-side unless threshold exceeded
3. OK sends only selected employee codes
4. Dynamic grid excludes identity columns
5. Save persists only `PayGroupId + EmpCode`
6. Save runs inside one SQL transaction
7. Load restores employee selection only
8. Pay group change clears stale state
9. Responses use typed operation result DTOs
10. Only the intended mode is registered in DI

---

## Implementation Advice for Next Modules

When creating the next payroll module:

- Start from the current engine pattern, not from WinForms event code
- Reuse shared structures first
- Add new mode configuration before adding new UI behavior
- Only introduce new abstractions when the second module proves they are necessary

The goal is controlled reuse, not mass duplication.

---

## Standard Classification

Treat this document as:

- `PayTrak Payroll Engine Standard v1`

It is no longer just a `Fixed Earnings` note.

It is a reusable architectural asset for all upcoming payroll data entry modules.
