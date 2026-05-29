# Adjustment Entry Operational Rules

Adjustment Entry Earnings, Deductions, and Others are modern transaction workspaces over the legacy salary adjustment core. They are not payroll calculation rewrites, ledger redesigns, or inferred CRUD screens.

## 4F.1 Scope

- Activate `TransactionModuleType.AdjustmentEarning` through the shared transaction workspace.
- Activate `TransactionModuleType.AdjustmentDeduction` through the shared transaction workspace.
- Activate `TransactionModuleType.AdjustmentOthers` through the shared transaction workspace.
- Preserve employee selection staging through `EmpToProcess`.
- Preserve retrieval through `SalaryAdjustmentView`.
- Preserve earnings semantics through `ComponentTypeId = 2`.
- Preserve deductions semantics through `ComponentTypeId = 1`.
- Preserve others semantics through `ComponentTypeId = 3`.
- Keep the transaction grids retrieval-only because direct grid persistence is not owned by these legacy entry screens.

## Legacy Authority Boundary

The legacy forms `frmAdjustmentEntryEarning.cs`, `frmAdjustmentEntryDeduction.cs`, and `frmAdjustmentEntryOthers.cs` use:

- `USPGetEmployeeDetail` for employee selection.
- `EmpToProcess` for saved employee staging.
- `SalaryAdjustmentView` for adjustment retrieval.
- `ComponentTypeId = 2` for earnings.
- `ComponentTypeId = 1` for deductions.
- `ComponentTypeId = 3` for others.

The visible Save action persists employee selection only. Adjustment value persistence belongs to the import/adjustment transaction pipeline writing to `SalaryAdjustment`, which is payroll operational input consumed during payroll processing.

These are treated as authority semantics for 4F.1A.

## Explicit Non-Goals

- Do not enable inline grid edit.
- Do not enable direct grid save.
- Do not invent adjustment update SQL.
- Do not reinterpret salary adjustment component semantics.
- Do not replace the existing import/manual adjustment persistence flows.

## Deferred Discovery

Future save/edit enablement requires explicit persistence design:

- A typed, audited `SalaryAdjustment` adapter boundary.
- Clear ownership of `SalaryAdjustment.IsProcessed` lifecycle.
- Proof that web editing will not bypass payroll operational controls.
