# TODO: Salary Detail Engine Integration Tests

## Status

Backlog item. Not implemented as part of the current salary-engine delivery.

## Why this matters

`SalaryDetail` is now a shared processing engine and is intended to become the common path for:

- Fixed Others
- Variable Earnings
- Variable Deductions
- Variable Others
- Adjustment Entries
- Tax Entry
- Tax Adjustments

Future changes to shared controller/service/repository flow should not silently break existing modes.

## Current engine scope to protect

Main implementation entry points:

- `PayTrakWeb.Web/Controllers/SalaryDetailController.cs`
- `PayTrakWeb.Business/Services/SalaryDetailService.cs`
- `PayTrakWeb.Data/Repositories/SalaryDetailRepository.cs`
- `PayTrakWeb.Web/wwwroot/js/salary-detail-engine.js`

Current validated modes:

- `FixedEarning`
- `FixedDeduction`

## Recommended test type

Add lightweight integration tests rather than unit-only tests.

Recommended coverage shape:

- ASP.NET Core endpoint-level tests for controller contracts
- Service/repository integration against known database fixtures or controlled seed data
- Minimal JS-state tests only if a frontend test harness is later introduced

## Required test scenarios

### 1. `GetLookupMasters()`

Verify:

- returns successfully for a valid mode
- pay groups are populated
- multiple SQL result sets are mapped correctly
- no employee rows are returned

### 2. `Search()`

Verify:

- response contract contains only:
  - `payGroupDescription`
  - `wageFrom`
  - `wageTo`
- no employee payload is returned
- valid pay group returns populated metadata

### 3. `Retrieve(All)`

Verify:

- employee payload count is greater than zero
- salary detail row count is greater than zero
- dynamic component keys are present
- component values are populated

### 4. `Retrieve(Selection)`

Verify:

- returned employee payload contains only selected employees
- returned salary rows contain only selected employees
- no unselected employee codes leak into response

### 5. `Save()`

Verify:

- transaction begins
- existing `EmpToProcess` rows for pay group are deleted
- new rows are inserted
- commit completes on success
- rollback preserves previous rows on failure

### 6. `GetSelectedEmployees()`

Verify:

- previously saved employee codes reload correctly
- returned rows are flagged as selected

## Important regression rules

Tests should protect these engine guarantees:

- single shared salary engine remains mode-driven
- no hardcoded payroll component names drive logic
- dynamic columns remain data-driven
- transaction save flow remains atomic
- search/retrieve separation remains intact

## Non-goals for this backlog item

Do not expand test work into:

- redesigning the engine
- changing repository structure
- changing transaction strategy
- converting to a different ORM/data access pattern

## Suggested future structure

If a test project is introduced later, consider:

- `PayTrakWeb.Tests`
- endpoint tests for `SalaryDetailController`
- integration tests grouped by mode and behavior

