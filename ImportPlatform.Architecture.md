# Import Platform Architecture

## Scope Of This Note

This note now reflects the broader legacy import estate discovered across:

- [D:\CODEX\PaytrakWeb\UTILITIES MENU EXCEL IMPORT SUBMENUS.pdf](D:\CODEX\PaytrakWeb\UTILITIES MENU EXCEL IMPORT SUBMENUS.pdf)
- legacy WinForms source in `D:\CODEX\PayTrak\PayTrak`
- legacy import runtime registration in `D:\CODEX\PayTrak\PayTrak\AppConf.xml`

The PDF confirms that the import platform is not a single screen conversion problem. It is a menu-level operational subsystem with multiple workflow families that share infrastructure but diverge heavily in validation and commit behavior.

## Bounded Contexts

| Context | Responsibility |
| --- | --- |
| Transaction Platform | Interactive payroll entry and row-snapshot transaction persistence |
| Adjustment Workflow | Payroll correction workflows and revision-oriented adjustment behavior |
| Import Platform | Operational ingestion, staging, validation, review, and commit orchestration |

## Legacy Import Estate

### Utilities Menu Taxonomy

The legacy Utilities menu exposes three related but distinct branches:

1. `Salary Import`
2. `Import Employee Set Up Data`
3. `Import Employee New Joinee Data` / `Import Existing Employee Master Data`

There is also a separate `Import Setup Data` branch backed by `frmFileMasterImport.cs`, which is already the legacy master import execution workspace and should remain distinct from employee and salary imports.

### Salary Import Menu

Recovered from the PDF:

- `Fixed Salary`
- `Variable Salary - Earning`
- `Variable Salary - Deduction`
- `Variable Salary - Others`
- `Tax Declaration`
- `Tax Proof`
- `Rent Declaration`
- `Rent Proof`
- `Employees Other Information`
- `Tax Adjustment`
- `Salary Adjustment`
- `Form 16 Data`

### Import Employee Set Up Data Menu

Recovered from the PDF:

- `LIC Details`
- `Leave Balance`
- `Leave Entry`
- `Loss Of Pay`
- `Loss Of Pay Deletion`
- `Loss Of Pay Repay`
- `Reimbursement Eligibility`
- `Reimbursement Claim`
- `Pre.Year Balance`
- `Land Lord Detail`
- `Bank Detail - Intrest on HLoan`

### Employee Master Import Pair

Recovered from the PDF and already analyzed separately:

- `Import Employee New Joinee Data`
- `Import Existing Employee Master Data`

## Legacy Registration Backbone

`AppConf.xml` is the most visible technical registry in the legacy system, but it is not the entire business registry.

Business registration is actually scattered across:

- Utilities menu topology
- screen-to-workflow intent
- `ImportMapping`
- `AppConf.xml`
- screen-owned validation and commit logic

`AppConf.xml` mainly binds:

- `Screen_Name`
- JSON schema file
- dump table

So the legacy platform is not driven by a single source of truth. It behaves more like a distributed import definition:

```text
ImportDefinition
{
    Workflow
    Sheet
    Schema
    DumpTable
    ValidationStrategy
    CommitStrategy
}
```

Legacy simply scatters this definition across configuration, mappings, and screen code.

This still means the import platform is workbook-first and registration-driven:

```text
Workbook
-> Sheet mapping
-> Screen/workflow registration
-> Schema validation
-> Dump staging
-> SQL validation
-> Review
-> Commit
```

### Confirmed Registered Workflows

| Workflow | Schema | Dump Table |
| --- | --- | --- |
| `NewJoinee` | `EmployeeImportDump.json` | `EmployeeImportDump` |
| `ExistingEmployee` | `EmployeeImportDump.json` | `EmployeeImportDump` |
| `FixedSalaryImport` | `EmpFixedSalaryMasterDump.json` | `EmpFixedSalaryMasterDump` |
| `VariableSalaryEarning` | `VariableEarningDump.json` | `VariableEarningDump` |
| `VariableSalaryDeduction` | `VariableDeductionDump.json` | `VariableDeductionDump` |
| `VariableSalaryOthers` | `VariableOthersDump.json` | `VariableOthersDump` |
| `TaxDeclaration` | `TaxDeclProofDump.json` | `TaxDeclProofDump` |
| `TaxProof` | `TaxProofDump.json` | `TaxDeclProofDump` |
| `RentDeclaration` | `RentDeclProofDump.json` | `RentDeclProofDump` |
| `RentProofSubmission` | `RentProofDump.json` | `RentDeclProofDump` |
| `EmployeeOtherInformation` | `EmployeeImportDump.json` | `EmployeeImportDump` |
| `TaxAdjustment` | `TaxAdjustmentDeclDump.json` | `TaxAdjustmentDeclDump` |
| `MasterImport` | `MasterImport.json` | `MasterImportDump` |
| `LICDetails` | `LICDeductDetailsDump.json` | `LICDeductDetailsDump` |
| `LeaveBalance` | `LeaveBalanceMasterDump.json` | `LeaveBalanceMasterDump` |
| `LeaveEntry` | `LeaveEntryDump.json` | `LeaveEntryDump` |
| `LossOfPay` | `LossOfPayDump.json` | `LossOfPayDump` |
| `LossOfPayDeletion` | `LossOfPayDeletionDump.json` | `LossOfPayDeletionDump` |
| `LossOfPayRepay` | `LossOfPayRepayDump.json` | `LossOfPayRepayDump` |
| `ReimbursementEligiblity` | `ReimbursementEligibilityDump.json` | `ReimbursementEligibilityDump` |
| `ReimbursementClaim` | `ReimbursementClaimDump.json` | `ReimbursementClaimDump` |
| `PreYearBalance` | `ReimbursementPreYrBalDump.json` | `ReimbursementPreYrBalDump` |
| `SalaryAdjustment` | `SalaryAdjustmentDump.json` | `SalaryAdjustmentDump` |
| `LandLordProof` | `LandLordProofDump.json` | `LandLordProofDump` |
| `BankLoanProof` | `BankLoanProofDump.json` | `BankLoanProofDump` |
| `FORM16DATA` | `FORM16DATA.json` | `FORM16DATADUMP` |

## Shared Legacy Import Spine

Across almost every workflow, the same structural pattern appears:

- workbook path and sheet come from `ImportMapping`
- schema file and dump table come from `AppConf.xml`
- `ImportManager` and `ExcelImport` handle worksheet header validation and dump insertion
- each screen owns a `BuildUpdateQuery()` method that defines its validation script
- validation writes row-level flags and diagnostics back into the dump table
- the UI shows:
  - file context
  - paygroup or financial period context when needed
  - tabs such as `Select Headers`, `Employee Detail`, `Show Record`
  - counters for inserted / skipped / valid / error
  - activity log
- final commit is screen-owned and usually raw SQL or semi-typed repository logic

### Core Shared Mechanisms

- workbook-to-screen mapping through `ImportMapping`
- staging through dump tables
- full-header versus partial-header validation
- row-level `IsError` / `ErrorDesc` style diagnostics
- save-activity-log UX
- import status persistence back to `ImportMapping.IsProcessed`

### Import Dump Is More Than Staging

The legacy `Import Dump` concept is better understood as import workspace state, not just a transient landing table.

In practice the dump tables appear to carry:

- imported row data
- validation errors
- process flags
- ownership and workflow context
- progress status across import steps

The modern equivalent should therefore center on an explicit import session model:

```text
ImportSession
{
    SessionId
    Workflow
    Context
    Owner
    Status
    StageRows
    ValidationResults
}
```

This is broader than a plain staging table and better matches the operator experience shown in the PDF.

## Common UI Patterns

The PDF and designer files show a strong visual standard.

### Standard Import Shell

Most workflows use a variation of:

- `Excel File Name`
- `Pay Group` or `Financial Year` or `Wage Period`
- `Mode of Changes`
  - typically `Insert`
  - `Edit`
  - sometimes `Revision`
- `Import Dump`
- `Import Masters`
- sometimes `Update`
- tabs:
  - `Select Headers`
  - `Employee Detail`
  - `Show Record`
- activity log and duration area

`Mode of Changes` should not be treated as a cosmetic field. The repeated presence of `Insert`, `Edit`, and `Revision` across the PDF strongly suggests that import execution semantics are partially driven by change mode.

### Two Distinct Legacy Shapes

#### Shape A: Dedicated Import Form

Examples:

- `frmImportTaxDeclaration`
- `frmImportTaxProof`
- `frmImportTaxAdjustments`
- `frmImportSalaryAdjustment`
- `frmImportLeaveBalanceMaster`
- `frmImportLeaveEntry`
- `frmImportReimbursementEligibility`
- `frmImportReimbursementClaim`
- `frmImportReimbursementPreYrBalDump`
- `frmImportLandLordDetail`
- `frmImportBankPANDetail`
- `frmImportRentDeclProof`
- `frmImportRentProof`
- `frmImportForm16Data`
- `frmDataImport`
- `frmImportExistingEmployee`

These are clearly import-centric screens.

#### Shape B: Hybrid Operational Screen With Embedded Import Mode

Examples:

- `frmEmpFixedSalaryMaster`
- `frmVariableEarning`
- `frmVariableDeduction`
- `frmVariableOthers`
- `frmLicDeductionDetail`
- `frmlossOfPay`
- `frmLossOfPayDeletion`
- `frmLossOfPayRepay`

These are important because the menu makes them look like import modules, but the code shows they are not import-only screens. They are operational workspaces that also expose import workflow behavior.

This hybrid shape matters for web design. These should not automatically be rebuilt as isolated “upload-only” screens if the legacy authority actually lives inside a broader operational workspace.

## Functional Families

### 1. Master Import Family

Legacy anchor:

- `frmFileMasterImport.cs`

Purpose:

- import code-name master records
- driven by `MasterImport.json`
- registered independently from employee and salary imports

Current web status:

- already partially implemented as `Master Import`
- should remain the authority for generic master code-name imports

### 2. Employee Master Import Family

Legacy anchors:

- `frmDataImport.cs`
- `frmImportExistingEmployee.cs`

Shared characteristics:

- same dump table: `EmployeeImportDump`
- same schema: `EmployeeImportDump.json`
- same workbook mapping path
- same review/error shell

Divergence:

- `NewJoinee` is an insert workflow into `Employees`
- `ExistingEmployee` is a selective patch workflow over `Employees`

This pair should remain two distinct workflows on one shared employee import platform.

### 3. Salary Component Import Family

Legacy anchors:

- `frmEmpFixedSalaryMaster.cs`
- `frmVariableEarning.cs`
- `frmVariableDeduction.cs`
- `frmVariableOthers.cs`
- `frmImportSalaryAdjustment.cs`

Shared characteristics:

- paygroup-aware
- wage-period-aware
- component-driven column generation
- component selection grid creates JSON schema dynamically via `CreateJson()`
- supports partial imports for selected components

Important architectural finding:

- fixed and variable salary imports are not merely static workbook-to-table loads
- they are tied to paygroup component configuration at runtime
- therefore a modern implementation needs a component metadata resolver before validation and staging
- in practice these workflows behave more like `FixedSalaryImport(paygroup)` and `VariableSalaryImport(paygroup, component-set)` than a single static definition

### 4. Tax Import Family

Legacy anchors:

- `frmImportTaxDeclaration.cs`
- `frmImportTaxProof.cs`
- `frmImportTaxAdjustments.cs`
- `frmImportForm16Data.cs`
- `frmImportLandLordDetail.cs`
- `frmImportBankPANDetail.cs`

Important sub-patterns:

- `TaxDeclaration` and `TaxProof` are paired workflows sharing `TaxDeclProofDump`
- commit behavior is partitioned by declaration/proof semantics rather than by separate dump infrastructure
- `TaxAdjustment` is financial-year based and behaves more like a transaction adjustment grid import
- `LandLordProof` and `BankLoanProof` belong to the tax-proof ecosystem even though they appear under employee setup data

### 5. Rent Import Family

Legacy anchors:

- `frmImportRentDeclProof.cs`
- `frmImportRentProof.cs`

Important sub-pattern:

- shared dump table: `RentDeclProofDump`
- declaration and proof are distinct commit modes over one staging model

### 6. Leave / LOP Import Family

Legacy anchors:

- `frmImportLeaveBalanceMaster.cs`
- `frmImportLeaveEntry.cs`
- `frmlossOfPay.cs`
- `frmLossOfPayDeletion.cs`
- `frmLossOfPayRepay.cs`

Important finding:

- these sit under the import platform operationally
- but LOP-related screens are also payroll-impacting operational workflows
- do not assume they can be reduced to generic row-copy import pages

### 7. Reimbursement Import Family

Legacy anchors:

- `frmImportReimbursementEligibility.cs`
- `frmImportReimbursementClaim.cs`
- `frmImportReimbursementPreYrBalDump.cs`

Purpose:

- reimbursement setup and claim-related bulk loads
- still use the same dump-validate-review-commit shell

### 8. LIC Import Family

Legacy anchor:

- `frmLicDeductionDetail.cs`

Important finding:

- launched from the employee setup import menu
- but implemented as a larger operational form with embedded import semantics

## Validation Pattern Findings

The legacy validation model is broader than a single validation method. It behaves like a pipeline.

### Validation Pipeline Shape

The most consistent interpretation is:

1. workbook validation
2. schema/header validation
3. dump staging validation
4. business SQL validation
5. duplicate detection
6. commit-time validation

Several workflows appear to validate the same imported rows multiple times before commit, using different context at each phase.

This suggests the modern design should expose a first-class validation pipeline abstraction rather than one generic validator service.

### Full Header vs Partial Header

This is a core platform distinction.

- `ValidateFullHeaders(...)`
  - used when the workflow expects the workbook to match the active schema fully
- `ValidatePartialHeaders(...)`
  - used when the operator selects a subset of component columns or fields

This distinction is fundamental to the future web import platform and should be first-class, not buried inside a screen.

### Dynamic Schema Generation

Some imports do not validate against a static schema alone.

Examples:

- `frmEmpFixedSalaryMaster`
- `frmVariableEarning`
- `frmVariableDeduction`
- `frmVariableOthers`

These screens generate JSON schemas dynamically from selected or active components using `CreateJson()`.

Implication:

- the future web platform needs both:
  - static schema profiles
  - dynamic schema builders driven by paygroup/component metadata

### Screen-Owned SQL Validation

Each workflow typically builds an ordered list of SQL update statements inside `BuildUpdateQuery()`.

These validations commonly cover:

- duplicate employee codes
- employee existence within paygroup
- component existence
- date / financial year coherence
- domain-specific duplicate keys
- master lookup resolution

This is the legacy source of truth for many business rules. It should be extracted into typed validation strategies over time, but not casually replaced without parity testing.

## Commit Pattern Findings

### Change Mode Is A First-Class Execution Dimension

The repeated `Mode of Changes` control seen across the PDF implies commit semantics likely vary by change mode:

- `Insert`
  - create new target rows
- `Edit`
  - patch existing rows
- `Revision`
  - preserve prior state and create a revised version or revision-aware update path

So the future design should not model commit behavior as only workflow-specific.

It more likely needs:

```text
CommitStrategy
+ ChangeModeStrategy
```

This is especially relevant for salary and transaction-oriented workflows where revision semantics may be domain-significant.

### Insert-Only Commit

Examples:

- `NewJoinee`
- `MasterImport`
- many dump-to-target bulk append flows

### Selective Patch Commit

Examples:

- `ExistingEmployee`
- `TaxDeclaration`
- `TaxProof`
- `RentDeclaration`
- `RentProof`
- `TaxAdjustment`
- `SalaryAdjustment`
- fixed/variable salary hybrid screens

Shared characteristic:

- user-selected columns matter
- blank workbook values often mean `do not overwrite`
- commit keys are domain-specific, not always just `EmpCode`

### Paired Workflow Commit Over Shared Dump

Examples:

- `TaxDeclaration` / `TaxProof`
- `RentDeclaration` / `RentProof`

Implication:

- workflow identity and commit mode must be modeled independently from the dump table

## Current Web Alignment

The current web solution already contains an emerging import platform that aligns well with the legacy discoveries.

### Already Aligned

- workflow registration in `ImportWorkflowRegistryService`
- workbook mapping persistence in `ImportWorkflowDefinition` / `ImportWorkflowRegistryState`
- upload/session/state management
- NPOI workbook parsing
- master import workflow shell
- initial workflow registrations for many legacy import names, including:
  - `NewJoinee`
  - `ExistingEmployee`
  - `FixedSalaryImport`
  - `VariableSalaryEarning`
  - `VariableSalaryDeduction`
  - `VariableSalaryOthers`
  - `SalaryAdjustment`
  - `TaxDeclaration`
  - `TaxAdjustment`
  - `RentDeclaration`
  - `RentProof`
  - `LandLordProof`
  - `BankLoanProof`
  - `LicDetails`
  - `LeaveBalance`
  - `LeaveEntry`
  - `LossOfPay`
  - `LossOfDeletion`
  - `LossOfPayRepay`
  - `ReimbursementEligibility`
  - `ReimbursementClaim`
  - `PreviousYearBalance`
  - `EmployeeOtherInformation`

### Still Missing Architecturally

- typed employee import staging model
- import session workspace model beyond raw staging
- salary component metadata-driven schema builder
- paired declaration/proof workflow abstractions
- selective-patch commit strategies
- domain-specific validation pipelines per workflow family
- change-mode-aware commit orchestration
- hybrid operational workspace strategy for import-enabled transaction screens

## Modernization Doctrine For Imports

Do not convert these screens one-by-one as isolated UI rewrites.

Treat the import subsystem as:

```text
Shared import platform
-> workflow family
-> workflow definition
-> execution context
-> execution resolver
-> validation profile
-> commit strategy
-> optional dynamic schema builder
-> optional operational workspace host
```

The stronger framing after reviewing the PDF is:

```text
This is not:
Excel Upload System

This is:
Payroll Import Operating Platform
```

### Shared Platform Concerns

- workbook upload and storage
- sheet resolution from workflow registry
- execution resolution from workflow + family + change mode
- parser boundary
- schema validation boundary
- import session and workspace state
- staging persistence
- error review
- audit log
- session state and recoverability

### Workflow-Specific Concerns

- target key semantics
- overwrite rules
- domain validation rules
- period semantics:
  - wage period
  - financial year
  - no-period master import
- commit execution and reconciliation

## Recommended Web Implementation Structure

### First-Class Workflow Families

Build separate business families under the shared import platform:

- `MasterImport`
- `EmployeeImport`
- `SalaryImport`
- `TaxImport`
- `LeaveImport`
- `ReimbursementImport`

These families represent business semantics, not UI shape.

### Workspace Host Types

Model delivery shape separately from business family:

- `PureImportWorkspace`
- `HybridOperationalWorkspace`

This separation matters because a workflow such as `FixedSalaryImport` is:

- family: `SalaryImport`
- host: `HybridOperationalWorkspace`

while a workflow such as `TaxDeclaration` is:

- family: `TaxImport`
- host: `PureImportWorkspace`

The business families still matter because these workflow groups often share:

- employee identity
- period semantics such as wage period or financial year
- change mode behavior
- revision-oriented update rules

while `MasterImports` do not.

### Special Treatment Required

#### Employee Imports

- `NewJoinee` and `ExistingEmployee` share platform infrastructure
- they must remain separate commit strategies

#### Fixed / Variable Salary Imports

- these should likely live as import-enabled transaction workspaces, not plain upload pages
- they require component selection and dynamic schema generation

#### LIC / LOP Family

- these should be treated as hybrid operational forms with import capability
- not every Utilities import item deserves a standalone import-only web screen

#### Tax / Rent Declaration-Proof Pairs

- model as paired workflows sharing staging families but different commit modes

## Consolidated Design Conclusion

The legacy platform is best understood as:

```text
Distributed import authority
-> workflow-specific workbook sheet
-> static or dynamic schema contract
-> import workspace state
-> ordered validation pipeline
-> review shell
-> workflow-specific commit authority
```

The web target should therefore be:

```text
Shared import platform
-> explicit workflow registry
-> execution context
-> execution resolver
-> explicit import session/workspace model
-> typed staging
-> typed validation strategies
-> explicit commit strategies
-> change-mode strategies
-> hybrid workspace hosting where legacy forms were not import-only
```

That means:

- do not flatten all imports into one generic page
- do not flatten all imports into isolated one-off rewrites either
- group them by workflow family and commit semantics
- preserve hybrid operational workspaces where import is only one capability of the screen

## Immediate Planning Implications

Before implementing more import modules, classify each requested legacy screen into one of these buckets:

1. pure import execution workspace
2. hybrid operational workspace with embedded import
3. paired workflow sharing dump infrastructure
4. dynamic component-schema import
5. employee master insert/patch workflow

This classification should drive the web implementation path more than the old menu location.

## Phase 6 Execution Baseline

This section is the current implementation authority for Phase 6 unless future legacy discoveries invalidate a major assumption.

### Core Execution Model

The platform should execute through this flow:

```text
ImportExecutionContext
-> ImportExecutionResolver
-> ImportExecutionDefinition
-> Validation Pipeline
-> Commit Strategy
```

### ImportExecutionContext

`ImportExecutionContext` is runtime input. It should carry caller and workflow context, but not execution policy.

Suggested shape:

```csharp
public sealed class ImportExecutionContext
{
    public string WorkflowName { get; init; } = string.Empty;
    public WorkflowFamily WorkflowFamily { get; init; }
    public ChangeMode ChangeMode { get; init; }
    public Dictionary<string, object> ContextData { get; init; } = new();
}
```

### ImportExecutionDefinition

`ImportExecutionDefinition` is platform-resolved policy. It should be derived from the registry and resolver, not supplied by UI callers.

Suggested shape:

```csharp
public sealed class ImportExecutionDefinition
{
    public string WorkflowName { get; init; } = string.Empty;
    public WorkflowFamily WorkflowFamily { get; init; }
    public ChangeMode ChangeMode { get; init; }
    public string ValidationProfile { get; init; } = string.Empty;
    public string CommitStrategy { get; init; } = string.Empty;
    public string? SchemaBuilder { get; init; }
    public WorkspaceHostType WorkspaceHostType { get; init; }
}
```

### Execution Policy Ownership

Execution policy must remain platform-owned.

Do this:

```text
ExecutionContext
-> ExecutionResolver
-> ExecutionDefinition
-> Validation + Commit pipeline
```

Avoid this:

```text
UI
-> chooses ValidationProfile / CommitStrategy directly
```

### Change Mode

`ChangeMode` is first-class runtime behavior, not a cosmetic field.

Supported modes:

- `Insert`
- `Edit`
- `Revision`

`ChangeMode` must flow through:

- session creation
- staging metadata
- validation context
- commit strategy selection
- audit logging

### Workflow Family vs Workspace Host Type

Do not mix business family and UI hosting shape.

Business family:

- `MasterImport`
- `EmployeeImport`
- `SalaryImport`
- `TaxImport`
- `LeaveImport`
- `ReimbursementImport`

Workspace host type:

- `PureImportWorkspace`
- `HybridOperationalWorkspace`

## Phase 6 Roadmap

### Cross-Cutting Execution Model

This execution model applies to all phases.

```text
ExecutionContext
-> ExecutionResolver
-> ExecutionDefinition
-> Validation Pipeline
-> Commit Strategy
```

Execution identity should be treated as a composite of:

```text
Workflow
+ WorkflowFamily
+ ChangeMode
+ WorkspaceHostType
```

#### Business Classification

`WorkflowFamily` represents business semantics:

- `MasterImport`
- `EmployeeImport`
- `SalaryImport`
- `TaxImport`
- `LeaveImport`
- `ReimbursementImport`

#### Delivery Shape

`WorkspaceHostType` represents delivery shape:

- `PureImportWorkspace`
- `HybridOperationalWorkspace`

### Phase 6A - Platform Normalization

Goal:

- extend and normalize existing import infrastructure
- do not create a parallel import framework

Extend existing areas:

- `ImportWorkflowRegistryService`
- `ImportValidationPipeline`
- `ImportOrchestrationService`
- `ImportSessionRepository`

Add or normalize:

- `WorkflowFamily`
- `ChangeMode`
- `WorkspaceHostType`
- `ImportExecutionContext`
- `ImportExecutionResolver`
- `ImportExecutionDefinition`
- richer import session context beyond raw staging

Deliverable outcome:

- single runtime execution model

Architecture rules:

- `ValidationProfile` and `CommitStrategy` are resolved values, not caller-supplied values
- change mode must be part of execution identity
- session, audit, and staging records must retain enough context for recovery and replay

### Phase 6B - Low-Risk Proving Slices

#### Master Import

Purpose:

- platform hardening slice

Use it to validate:

- workflow registry resolution
- schema validation
- staging
- review shell
- commit pipeline

#### Employee Import Platform

Implement as a shared platform with separate commit behavior.

Shared:

- employee staging
- review shell
- validation pipeline

Separate strategies:

- `NewJoineeCommitStrategy`
- `ExistingEmployeePatchStrategy`
- `EmployeeOtherInformationPatchStrategy`

Notes:

- do not merge `NewJoinee` and `ExistingEmployee`
- treat `EmployeeOtherInformation` as patch-oriented from day one

Primary architectural tests:

- insert semantics
- patch semantics
- shared employee staging

### Phase 6C.1 - Paired Workflow Infrastructure

Implement paired pure-import workflows first because they test shared staging with distinct commit modes.

Target workflows:

- `TaxDeclaration`
- `TaxProof`
- `RentDeclaration`
- `RentProof`

Add:

- `PairedWorkflowHost`

Capabilities:

- shared staging
- separate commit mode
- shared validation infrastructure

Primary architectural test:

- shared staging with separate commit behavior

### Phase 6C.2 - Leave And Reimbursement Family

Target workflows:

- `LeaveBalance`
- `LeaveEntry`
- `ReimbursementEligibility`
- `ReimbursementClaim`
- `PreviousYearBalance`

This phase should reuse the normalized platform and family-based validation model from earlier phases.

Primary architectural test:

- domain validation families

### Phase 6D - Hybrid Workspace Foundation

Build the prerequisites before constructing hybrid UIs.

Add:

- `ComponentMetadataResolver`
- `DynamicSchemaBuilder`
- `TransactionImportHost`
- `WorkspaceContextProvider`
- `ValidationContextResolver`

Why this matters:

- salary and other hybrid workflows depend on runtime metadata
- the host workspace needs shared transaction context, not just an upload shell

Primary architectural test:

- metadata-driven workspace generation

### Phase 6E - Hybrid Workspace Delivery

Start with the salary family because the current web codebase already has an emerging fixed-salary slice and this family exercises dynamic-schema behavior most clearly.

Target host:

- `Salary Workspace`

Candidate tabs:

- `Manual Entry`
- `Bulk Import`
- `Review`
- `History`

Target workflows:

- `Fixed Salary`
- `Variable Earnings`
- `Variable Deductions`
- `Variable Others`
- `Salary Adjustment`

Dependencies:

- `ComponentMetadataResolver`
- `DynamicSchemaBuilder`
- `WorkspaceContextProvider`

Primary architectural tests:

- dynamic component schemas
- hybrid behavior

### Phase 6F - Shared Track, Workspace Shape TBD

Target candidates:

- `LIC`
- `LOP`
- `LOP Delete`
- `LOP Repay`

Status:

- shared implementation track only
- do not lock UI consolidation yet

Workspace shape is intentionally deferred.

Determine before merging into one workspace:

- operator journey
- permissions
- context overlap
- navigation behavior

## Delivery Rule

Before implementing any import module, classify it as:

1. pure import workspace
2. hybrid operational workspace
3. paired workflow
4. dynamic schema workflow
5. insert/patch workflow

No implementation should begin before classification.
