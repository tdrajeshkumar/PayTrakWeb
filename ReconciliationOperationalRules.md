# Reconciliation Operational Rules

The reconciliation workspace is a payroll semantic projection layer. It is not a reporting engine, a generic query framework, or an in-memory normalization surface.

See `PayrollOperationalAuthority.SemanticFreeze.md` for the consolidated lifecycle and shared authority contracts across Reconciliation, Confirm, and Reopen.

## Core Rules

- Normalize reconciliation data in SQL before filtering, paging, DTO projection, or UI consumption.
- Keep Gross, Component, and Tax variance semantics explicit. Do not replace them with a generic dynamic report engine.
- Apply pay group isolation through `EmployeeView.PayGroupId = @PayGroupId` as the modern operational boundary.
- Use `COLLATE DATABASE_DEFAULT` when reconciliation joins or filters cross legacy tables, temp tables, or dynamic SQL projections.
- Apply SQL-side `OFFSET/FETCH` only after normalized reconciliation rows and operational filters have been produced.
- Keep the repository role as reconciliation query provider, not stored procedure adapter.

## Diagnostics Contract

- `RawRows` means the employee-level source population for the workspace before component expansion.
- `NormalizedRows` means the row count after workspace semantic normalization and before operational filters such as changed-only, threshold, and paging.
- `TotalRows` means the filtered row count after operational filters and before paging.
- `ReturnedRows` means the current page row count returned to the UI.
- `ExecutionMilliseconds` measures repository query execution and materialization time for the reconciliation request.

Workspace-specific `RawRows` semantics:

- GrossVariance: employees projected from the current temporary payroll run for the selected pay group and wage period.
- ComponentVariance: employees from the previous/current payroll semantic projection after pay group isolation and DOL inclusion rules.
- TaxVariance: employees anchored through `EmployeeView` for the selected pay group, preserving the legacy tax variance employee population.

## Shared Operational Filters

- Employee filter narrows the employee source population as early as the workspace SQL semantics safely allow.
- Component filter narrows the component metadata/projection before normalization where possible.
- Changed-only excludes normalized rows where difference is zero.
- Changed-only defaults to ON for ComponentVariance and TaxVariance because validation proved those workspaces are operationally noisy without signal reduction.
- Changed-only defaults to OFF for GrossVariance to preserve the broader gross reconciliation review.
- Threshold applies to the absolute variance amount after normalization.
- Threshold and changed-only combine with AND semantics.
- Invalid employee, component, or pay group filters must return empty result sets without falling back to broader data.

## Period Authority

- Payroll previous-period values come from finalized payroll data in `FinalPaySheet`.
- Payroll current-period values come from the active temporary payroll run in `TemporarySalaryPaySheet`.
- Tax previous-period values come from finalized tax data in `FinalTaxRegister`.
- Tax current-period values come from active tax data in `TaxRegister`.
- Reconciliation compares the previous finalized wage period with the current temporary/current operational period before payroll confirmation.

## Employee Inclusion

Payroll reconciliation must preserve the legacy DOL inclusion rule:

```sql
(
    C.DOL between dateadd(month, -1, @WagePeriodStartDate) and @WagePeriodEndDate
    or C.DOL is null
    or @WagePeriodStartDate < C.DOL
)
```

This is operational payroll eligibility logic, not incidental filtering.

## Gross Variance Semantics

GrossVariance is a payroll summary reconciliation workspace.

- It compares previous finalized payroll with the current temporary payroll run.
- It projects pseudo-components such as gross earnings, gross deductions, and net pay.
- It is useful for high-level payroll movement review before deeper component or tax investigation.
- It remains part of the shared reconciliation workspace and should not become a report screen.

## Component Variance Semantics

ComponentVariance projects payroll component identity as first-class reconciliation data:

- Fixed component: `<ShortName>_EAA`
- Formula component: `<ShortName> + <ShortName>_Adjustments`
- Variable component: `<ShortName>`

The normalized row must carry employee identity, component identity, previous amount, current amount, difference amount, variance reason/direction, and adjustment impact indicators.

ComponentVariance is not a dynamic-column report. It is payroll component semantic reconciliation.

## Tax Variance Semantics

TaxVariance is tax-domain reconciliation, not ComponentVariance for tax.

- Tax component authority comes from `TaxComponentMaster` where `ShowInTaxReg = 1`.
- Tax values are direct tax register values, not payroll `_EAA` or `_Adjustments` component projections.
- Previous values come from `FinalTaxRegister`; current values come from `TaxRegister`.
- Employee population follows the legacy tax variance shape anchored through `EmployeeView`.
- Tax adjustment impact is identified through `TaxAdjustmentsDecl` and `TaxAdjustmentChk` for the component being normalized.

TaxVariance should keep statutory/tax-domain semantics explicit even though it shares the same normalized workspace model.

## Workspace Capabilities

`ReconciliationWorkspaceCapabilities` is the UI and service boundary for workspace divergence.

- Shared capabilities should drive generic UX behavior such as filters and changed-only defaults.
- Workspace-specific SQL builders should own payroll and tax semantic projection.
- Future specialization should be capability-driven and operationally justified.
- Do not split GrossVariance, ComponentVariance, and TaxVariance into unrelated applications unless validation proves the shared workspace model can no longer support the workflow.

## Performance Posture

The current SQL normalization-before-paging architecture has been validated across GrossVariance, ComponentVariance, and TaxVariance on restored production-like data.

Known future indexing candidates if operational timings justify tuning:

- `FinalPaySheet(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `TemporarySalaryPaySheet(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `FinalTaxRegister(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `TaxRegister(WagePeriodStartDate, WagePeriodEndDate, EmpCode)`
- `TaxAdjustmentsDecl(PayGroupId, FYDateFrom, FYDateTo, EmpCode)`

Avoid premature optimization. Add indexes or projection changes only after observed operational pressure.

## UX Consolidation

The reconciliation UX should remain investigation-first:

- Filter
- Investigate
- Drill down
- Review
- Confirm payroll

Avoid export-first, dashboard-first, print-first, or chart-heavy divergence at this phase. The workspace should continue to evolve as operational payroll investigation infrastructure.
