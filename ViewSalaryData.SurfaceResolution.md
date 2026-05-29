# View Salary Data Surface Resolution

Status:
Implemented and Governance-Frozen

Ownership:
`Utilities/ViewSalaryData`

Change policy:
Resolver rules must be updated together with:

- contract tests in `D:\CODEX\PaytrakWeb\PayTrakWeb.ParityTests\Utilities\ViewSalaryDataSurfaceResolverParityTests.cs`
- the resolution table in this document
- ADR impact notes when authority changes

## Architectural Decision Record

Decision:
Replace UI-carried viewer authority with resolver-derived authority.

Reason:
Legacy authority was `ComponentType + CalculationType`.

Impact:
All future `ViewSalaryData` routing must resolve internally from legacy analyst selections and current payroll context.

## Purpose

This document freezes the internal routing rules for `Utilities -> View Salary Data`.

Legacy analyst authority is:

- `Component Type`
- `Calculation Type`

Modernized web-only concepts such as `Salary Data Surface` are internal execution details and must not be exposed as user-facing authority.

## Resolution Contract

Input authority:

- `ComponentTypeId`
- `CalculationTypeId`
- `PayGroupId`
- `WagePeriodFrom`
- `WagePeriodTo`

Resolver output:

- `ResolutionStatus`
- `ResolutionMode`
- `SurfaceKind`
- `ModuleKey`

## Resolution Table

| Component | Calculation | Resolution Status | Resolution Mode | Surface Kind | Module Key |
| --- | --- | --- | --- | --- | --- |
| Earning | Fixed | Success | Execute | FixedSalaryDetail | `fixed-earning` |
| Deduction | Fixed | Success | Execute | FixedSalaryDetail | `fixed-deduction` |
| Others | Fixed | Success | Execute | FixedSalaryDetail | `fixed-other` |
| Earning | Variable | Success | Execute | VariableTransactionWorkspace | `variable-earning` |
| Deduction | Variable | Success | Execute | VariableTransactionWorkspace | `variable-deduction` |
| Others | Variable | Success | Execute | VariableTransactionWorkspace | `variable-other` |
| Earning | Formula | Success | Execute | FormulaSharedHost | `formula-earning` |
| Deduction | Formula | Success | Execute | FormulaSharedHost | `formula-deduction` |
| Others | Formula | Success | Execute | FormulaSharedHost | `formula-other` |
| All | Any | FilterMode | Filter | Unknown | n/a |
| Any | All | FilterMode | Filter | Unknown | n/a |

## Formula Rule

Formula is restored only inside the shared `View Salary Data` host.

Warning:
Formula shares a host only. Formula does not collapse subtype semantics.

Formula must not create:

- a `SalaryWorkspace -> Formula` node
- a formula transaction family
- a formula `SalaryProcessingMode` family

Legacy `USP_GetViewSalaryData` is component-subtype sensitive for Formula.

Validated behavior:

- `Formula + Earning` uses formula earnings columns and adjustments
- `Formula + Deduction` uses formula deduction columns
- `Formula + Others` uses formula other-component columns

So Formula remains a shared host, but it is not subtype-agnostic.

## Migration Notes

The resolver is the routing authority.

`selectedViewerKey` has been removed from the `View Salary Data` page flow. Surface selection is now derived internally from legacy analyst inputs:

1. `Component Type`
2. `Calculation Type`
3. current pay-group and wage-period context

## Non-goals

- No Formula workspace
- No Formula `SalaryProcessingMode` family
- No Formula transaction module
- No viewer selection hidden state as long-term authority
- No UI exposure of salary surfaces as analyst-facing navigation
- No persisted client-side surface authority (cookie/localStorage/querystring/hidden fields)

## Filter Mode Rule

`FilterMode` never triggers execution routing.

Selections involving `All` remain available for analyst filtering and discovery only. They must not auto-launch the first matching surface.

## Export Scenarios

The following scenarios require dedicated verification because shared-host models often drift first in export behavior:

| Scenario | Expected |
| --- | --- |
| Formula + Earning export | Correct formula-earning columns |
| Formula + Deduction export | Correct formula-deduction columns |
| Formula + Others export | Correct formula-other columns |
| Formula + All | Filter behavior only |
