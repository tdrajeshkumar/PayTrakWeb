# Utilities, Statutory, and Reports Architecture Note

## Purpose

This note captures the legacy fact-finding for the pending modules surfaced through the `Utilities`, `Statutory`, and `Reports` menus represented in [Utilities-Statutory-Report-Menus.pdf](D:\CODEX\PaytrakWeb\Utilities-Statutory-Report-Menus.pdf). The goal is to model the full remaining scope holistically instead of porting screen-by-screen.

This set is not an import family. It is a mixed operational estate containing:

- viewer workspaces
- metadata/configuration workspaces
- report preparation and export workspaces
- document rendering workspaces
- communication workspaces
- one true import workflow (`Form16 Data`)
- a few legacy stubs or weakly implemented menu targets

## Source Basis

Primary evidence came from:

- menu wiring in `D:\CODEX\PayTrak\PayTrak\frmMain.cs`
- permissions wiring in `D:\CODEX\PayTrak\PayTrak\frmMain.cs`
- legacy form code and designer files under `D:\CODEX\PayTrak\PayTrak`
- visual grouping from [Utilities-Statutory-Report-Menus.pdf](D:\CODEX\PaytrakWeb\Utilities-Statutory-Report-Menus.pdf)

The PDF is useful for scope confirmation and screen grouping, but its text layer is largely image-based, so code remains the stronger functional authority.

## Executive Reading

The strongest finding is that these menus do not represent one subsystem. They represent several subsystem families that share some selection and export patterns but diverge heavily at execution time.

The right web target is not:

```text
Utilities Menu Port
Statutory Menu Port
Reports Menu Port
```

The right target is closer to:

```text
Operational Viewer Platform
Metadata Configuration Platform
Document Execution and Rendering Platform
Report and Export Workspace Platform
Bulk Communication Platform
Import Platform integration
```

This family also exposes a reusable execution spine outside the import platform:

```text
OperationalContext
    →
Viewer / Report / Document / Communication execution
```

That should play for these modules the same architectural role that `ImportExecutionContext` now plays for imports.

## Legacy Inventory

### Utilities

| Menu Item | Legacy Form | Functional Classification | Confidence |
| --- | --- | --- | --- |
| Copy Component | `frmCopyComponentNew` | metadata copy/configuration workspace | high |
| View Salary Data | `frmViewSalaryData` | operational salary viewer | high |
| View Tax Data | `frmViewTaxData` | operational tax viewer | high |
| View Log | no meaningful form launch found | stub / unresolved utility | low |
| Pay Sheet Header Setting | `frmPaySheetHeaders` | metadata configuration workspace | high |
| Tax Sheet Header Setting | `frmTaxSheetHeaders` | metadata configuration workspace | high |
| Pay Sheet | `frmPaySheet` | report preparation + preview + export workspace | high |
| Tax Sheet | `frmTaxSheet` | tax register/tax sheet preparation + export workspace | high |
| Pay Reconciliation Statement | `frmPayReconciliation` | reconciliation analysis/export workspace | high |
| Tax Component Tree | no meaningful form launch found | stub / unresolved utility | low |
| Mail Employees | `frmEmailToEmployees` | bulk communication workspace | high |

### Statutory

| Menu Item | Legacy Form | Functional Classification | Confidence |
| --- | --- | --- | --- |
| PDF Writer | `frmPDFWriter` | weak / likely abandoned document export shell | low |
| Statutory Report | `frmStatutoryReport` | statutory export workspace | high |

### Reports

| Menu Item | Legacy Form | Functional Classification | Confidence |
| --- | --- | --- | --- |
| Payslip | `frmRDLC` | document rendering workspace | high |
| Taxsheet | `frmTaxsheetPdf` | document rendering + export workspace | high |
| Form16 | `frmForm16` | document rendering workspace | high |
| Report Browser | `frmConsolidatePaysheet` | operational export workspace / multi-period export workspace | high |
| Form16 Data | `frmImportForm16Data` | pure import execution workflow | high |

## Cross-Cutting Operational Host

The repeated `Pay Group + Period + Employee Selection + Mode` structure is more than a shared UI pattern. It is a shared runtime context.

### OperationalContext

Recommended web abstraction:

```csharp
OperationalContext
{
    int? PayGroupId;
    WagePeriodContext WagePeriod;
    EmployeeSelectionContext EmployeeSelection;
    string ExecutionMode;
}
```

### EmployeeSelectionContext

Recommended web abstraction:

```csharp
EmployeeSelectionContext
{
    string SelectionMode;
    IReadOnlyList<string> EmployeeCodes;
    string ActiveState;
    IReadOnlyDictionary<string, object> FilterCriteria;
}
```

Execution shape:

```text
OperationalContext
      ↓
Viewer / Report / Document / Communication module
      ↓
Execution service
```

Without this, selection semantics, period handling, active-state rules, and employee filtering will get reimplemented repeatedly across modules.

## Module Findings

### Copy Component

Legacy form: `frmCopyComponentNew`

Observed behavior:

- source pay group + target pay group selection
- component lists loaded for both contexts
- dual-grid transfer pattern with `>`, `<`, `>>`, `<<`
- save persists selected source component definitions into target pay group
- behaves like a metadata-copy operation, not a report

Web implication:

- this should become a focused admin/configuration workspace
- the dual-list/grid transfer shell is reusable for other metadata assignment screens

### View Salary Data

Legacy form: `frmViewSalaryData`

Observed behavior:

- pay group selection
- month/year selection
- calculation type selection
- component type selection
- employee selection through three modes:
  - all
  - selected employee codes
  - filter-by master attribute
- executes `USP_GetViewSalaryData`
- result grid is an operational salary detail viewer

Web implication:

- this is not a report export screen
- it belongs to an `Operational Viewer` family
- it shares a selection shell with `View Tax Data`, `Payslip`, `Taxsheet`, `Form16`, and parts of `Pay Sheet` / `Tax Sheet`

### View Tax Data

Legacy form: `frmViewTaxData`

Observed behavior:

- pay group + month + year context
- employee selection through the same pattern as salary-related screens
- operator must select exactly one employee before load
- executes `GetViewTaxData`
- loads tax details into a grid

Web implication:

- this is a single-record operational viewer/editor-style screen
- it should share the employee-selection host with `View Salary Data`, but its execution contract is different because it is single-employee scoped

### Pay Sheet Header Setting

Legacy form: `frmPaySheetHeaders`

Observed behavior:

- pay group-scoped configuration
- dual-grid source/selected columns pattern
- missing columns sourced by `USPGetPaySheetMissingColumn`
- current configuration loaded from `PaySheetHeaderSettingMaster`
- ordered column selection matters

Web implication:

- this is a metadata configuration module
- should not be implemented inside a report page
- dual-list transfer UI is reusable with `Copy Component`

### Tax Sheet Header Setting

Legacy form: `frmTaxSheetHeaders`

Observed behavior:

- grid-based header configuration
- sequence order and inclusion flags maintained in table form
- backup then replace semantics on save
- writes to `TaxHeaderSettingMaster`

Web implication:

- same business family as `Pay Sheet Header Setting`
- different UI shape from pay sheet header settings
- deserves a shared `Header Settings` service layer with separate screen hosts

### Pay Sheet

Legacy form: `frmPaySheet`

Observed behavior:

- large report-preparation hub
- pay group + month + year + employee-selection context
- same three employee selection modes seen elsewhere
- supports both preview-style loading into a grid and direct export
- report types include:
  - `COMPONENT MASTER`
  - `EMPLOYEEE MASTER DETAILS`
  - `FIXED SALARY DETIALS`
  - `FORM 16 DATA`
  - `IT DEDUCTED`
  - `PAY REGISTER`
  - `REIMBURSEMENT REGISTER`
  - `TAX DECLARATION`
  - `RENT DECLARATION`
  - `EMPLOYEES OTHER INFORMATION`
  - `SALARY JV`
  - `RENT PROOF`
  - `TAX PROOF`
  - `ESI`
  - `PT LOCATION`
  - `LWF`
  - `PF`
  - `BANK DETAIL`
  - `PT LOCATION STATEWISE`
- mixes `DataTable` previewing with direct CSV/Excel generation and dataset-based multi-sheet exports

Important nuance:

- `frmPaySheet` is not one report
- it is an overloaded export workspace aggregating many report and extraction behaviors

Web implication:

- do not port this as one giant dropdown screen
- break it into report families under a shared report-generation host
- likely family grouping:
  - payroll register/report exports
  - employee master/data exports
  - declaration/proof exports
  - statutory contribution exports
  - bank/PT/LWF utility exports

### Tax Sheet

Legacy form: `frmTaxSheet`

Observed behavior:

- pay group + month + year + employee-selection shell
- supports active/inactive switch
- supports:
  - tax register preparation into grid
  - tax register Excel export
  - tax sheet Excel export for current employee
  - employee-wise tax sheet preparation
- main execution objects:
  - `TaxRegisterReport`
  - `TaxSheetReportExcel`
  - `TaxSheetReport`

Web implication:

- this is both a viewer and an export workspace
- it shares shell patterns with `frmTaxsheetPdf` but is not the same module
- should live in a `Tax Workspace` family with separate tabs or sub-surfaces:
  - register
  - employee-wise sheet
  - export

### Pay Reconciliation Statement

Legacy form: `frmPayReconciliation`

Observed behavior:

- pay group context
- wage-date range context
- report type options:
  - `VARIANCE REPORT`
  - `VARIANCE REPORT EMPLOYEE WISE COMPONENT WISE`
  - `VARIANCE REPORT - IT REPORT`
- preview grid plus export to CSV
- backed by:
  - `[DBO].[PayGroupWiseGrossVarianceReport]`
  - `[DBO].[PayGroupWiseVarianceReport]`
  - `[DBO].[PayGroupWiseVarianceITReport]`

Web implication:

- this is a reconciliation analysis workspace
- it should be grouped with operational audit/reconciliation modules, not with regular payslip/report rendering

### Mail Employees

Legacy form: `frmEmailToEmployees`

Observed behavior:

- multi-pay-group selection grid
- employee selection grid with all / selected codes / filtered employees
- message type modes:
  - payslip
  - tax sheet
  - general message
  - new joinees
  - password
  - forgot password
- supports common message vs employee-wise message behavior
- optional attachment upload for manual mail cases
- generates payslip PDFs via RDLC
- generates tax sheet attachments via report rendering
- reads SMTP settings from `emailsettings`
- queues and sends mail through `MailMessage` and `SmtpClient`

Web implication:

- this is a true communication workspace
- it is not a simple report-export screen
- it should be modeled as a `Document Distribution / Employee Communication` module
- can reuse report-generation services from payslip/taxsheet/form16 families

### PDF Writer

Legacy form: `frmPDFWriter`

Observed behavior:

- designer shows report type choices:
  - `PAY SLIP`
  - `TAX SHEET`
  - `FORM 16`
- code-behind contains almost no meaningful execution logic
- target-folder and refresh logic are effectively unimplemented

Web implication:

- treat this as low-confidence legacy residue
- do not port it as a first-class module unless stronger runtime evidence appears
- likely superseded by dedicated report/document screens and `Mail Employees`

### Statutory Report

Legacy form: `frmStatutoryReport`

Observed behavior:

- pay group + month + year context
- report type options:
  - `PF`
  - `ECR ARREAR`
  - `ECR REGULAR`
  - `PAY SUMMARY`
- direct export behavior rather than rich preview
- backed by:
  - `PFReport`
  - `ECRArrearReport`
  - `ECRArrearRegularReport`
  - `PaySummary`

Web implication:

- this is a statutory export workspace
- strong candidate for a shared export host with report-specific handlers

### Payslip

Legacy form: `frmRDLC`

Observed behavior:

- pay group + month + year + employee-selection shell
- dynamically chooses RDLC path by pay group
- loads main payslip data via `PayGroupWisePaySlips`
- loads component metadata via `[DBO].[PaySlipColumnComponent]`
- dynamic subreport processing for earnings and deductions
- supports render/display and attachment generation

Web implication:

- this is a document rendering module with dynamic layout by pay group
- should be modeled as a `Document Template + Report Data + Renderer` pipeline
- likely shared with `Mail Employees`

### Taxsheet

Legacy form: `frmTaxsheetPdf`

Observed behavior:

- pay group + month + year + employee-selection shell
- active/inactive toggle
- RDLC-based tax sheet rendering
- exports Word/PDF style document output
- report data loaded via `TaxSheetReportpdf`

Web implication:

- document rendering family
- shared renderer pattern with `Payslip` and `Form16`

### Form16

Legacy form: `frmForm16`

Observed behavior:

- pay group + month + year + employee-selection shell
- active/inactive switch
- loads `Form16Report`
- RDLC rendering path
- behaves similarly to payslip/taxsheet document modules

Web implication:

- document rendering family
- should share report host and renderer abstractions with `Payslip` and `Taxsheet`

### Consolidate Paysheet

Legacy form: `frmConsolidatePaysheet`

Observed behavior:

- pay group + employee selection
- start month/year and end month/year
- loops across months and repeatedly calls `usp_getPaySheet`
- concatenates output into one export workbook

Web implication:

- this is a multi-period export utility
- it belongs to the report/export family, but not to single-period payslip rendering

Important naming note:

- the legacy menu label in `frmMain.Designer.cs` is actually `REPORT BROWSER`
- `Consolidate Paysheet` is the form identity, but `Report Browser` is the operator-facing menu concept

### Form16 Data

Legacy form: `frmImportForm16Data`

Observed behavior:

- full import workflow using:
  - `ImportMapping`
  - JSON schema
  - header validation
  - dump table staging
  - validation pass
  - error logging
  - revision/edit modes
- same import spine as the earlier employee/tax/rent import families

Web implication:

- this belongs under the import platform, not under report utilities
- it should be implemented through the normalized import platform already established in Phase 6

## Shared UI Shell Candidates

### Shell 1: Period + Employee Selection Host

Observed across:

- `frmViewSalaryData`
- `frmViewTaxData`
- `frmPaySheet`
- `frmTaxSheet`
- `frmRDLC`
- `frmTaxsheetPdf`
- `frmForm16`
- `frmConsolidatePaysheet`
- parts of `frmEmailToEmployees`

Common elements:

- pay group picker
- month/year or wage period picker
- all / selected codes / filter-by selection modes
- employee result grid
- active/inactive toggle in some cases
- pay group description preview

Web recommendation:

- build one reusable `Employee Selection Host` component
- back it with a first-class `OperationalContext` and `EmployeeSelectionContext`
- allow capability flags:
  - single employee only
  - multi employee
  - active/inactive switch
  - extra context selectors
  - pay-group multi-select for communication workflows

### Shell 2: Metadata Assignment / Dual-List Workspace

Observed across:

- `frmCopyComponentNew`
- `frmPaySheetHeaders`

Common elements:

- source collection
- target collection
- single/multi move operations
- save persistent target selection

Web recommendation:

- build one reusable dual-list/dual-grid assignment component
- support ordered target sequence when needed

### Shell 3: Grid-Based Header Configuration

Observed across:

- `frmTaxSheetHeaders`
- likely adjacent metadata screens later

Common elements:

- tabular editable metadata
- sequence/order fields
- boolean inclusion flags
- replace-on-save semantics

Web recommendation:

- build a simple editable metadata grid host, distinct from dual-list assignment

### Shell 4: Report Preview and Export Host

Observed across:

- `frmPaySheet`
- `frmTaxSheet`
- `frmPayReconciliation`
- `frmStatutoryReport`
- `frmConsolidatePaysheet`

Common elements:

- context selection
- prepare/load action
- optional preview grid
- export to file
- report-type-specific execution service

Web recommendation:

- implement a `Report Workspace Host`
- avoid giant dropdown-based multiplexing where separate route groups are clearer

### Shell 5: Document Rendering Host

Observed across:

- `frmRDLC`
- `frmTaxsheetPdf`
- `frmForm16`
- `frmEmailToEmployees`

Common elements:

- report template selection
- report data loading
- RDLC render pipeline
- output format generation
- attachment byte creation

Web recommendation:

- centralize into `Document Rendering Services`
- route output to:
  - in-browser preview
  - download
  - mail attachment

### Shared Lower Execution Layer

Report/export workspaces and document-rendering workspaces should remain separate at the UI level, but they should share a lower execution layer.

Recommended shared layer:

```text
OperationalContext
      ↓
DocumentExecutionService
      ↓
OutputRenderer
```

That is useful because many of these modules eventually do the same thing:

```text
Context
    →
Dataset generation
    →
Template or export shaping
    →
PDF / Excel / bytes / artifact output
```

### Shell 6: Communication Workspace

Observed across:

- `frmEmailToEmployees`

Common elements:

- recipient selection
- message template selection
- attachment generation or upload
- mail settings resolution
- send queue/history

Web recommendation:

- implement as a dedicated communication workspace, not as an action button inside reports

## Shared Service / Infrastructure Opportunities

### Reuse from Current Web Solution

Existing import platform should be reused for:

- `Form16 Data`

Current web transaction and report services can likely be extended for:

- employee lookup and selection
- pay group context resolution
- document generation output
- file storage / export audit

### New Shared Infrastructure Needed

1. `EmployeeSelectionService`

Responsibilities:

- pay-group employee resolution
- all / selected-code / filtered selection modes
- active/inactive behavior
- optional single-selection enforcement

2. `OperationalContextService`

Responsibilities:

- normalize pay-group, period, employee-selection, and execution-mode context
- provide a consistent runtime contract to viewer, report, document, and communication modules

3. `OperationalViewerService`

Responsibilities:

- `View Salary Data`
- `View Tax Data`
- future read-only operational inspectors

4. `MetadataConfigurationService`

Responsibilities:

- copy component mappings
- paysheet header settings
- taxsheet header settings

5. `ReportExecutionService`

Responsibilities:

- parameterized report execution
- preview dataset loading
- export generation
- multi-sheet export support

6. `DocumentExecutionService`

Responsibilities:

- shared dataset-to-output execution for report and document families
- route execution into renderer-specific outputs

7. `DocumentRenderingService`

Responsibilities:

- payslip rendering
- taxsheet rendering
- form16 rendering
- attachment bytes for mailing

8. `CommunicationService`

Responsibilities:

- resolve recipients
- generate message bodies
- attach rendered documents
- send or queue mails

9. `ReconciliationService`

Responsibilities:

- variance report preparation
- reconciliation export

## Recommended Domain Grouping

These modules should be modeled by business behavior, not by legacy menu.

### Family A: Operational Viewers

- View Salary Data
- View Tax Data

### Family B: Metadata Configuration

- Copy Component
- Pay Sheet Header Setting
- Tax Sheet Header Setting

### Family C: Report and Export Workspaces

- Pay Sheet
- Tax Sheet
- Statutory Report
- Pay Reconciliation Statement
- Report Browser

### Family D: Document Rendering

- Payslip
- Taxsheet
- Form16

### Family E: Communication

- Mail Employees

### Family F: Import Platform Consumers

- Form16 Data

### Family G: Low-Confidence / Deferred

- View Log
- Tax Component Tree
- PDF Writer

## Implementation Guidance

### Do Not Port Menu-by-Menu

The worst likely outcome would be:

```text
UtilitiesController
with ten unrelated screens

ReportsController
with five unrelated screens
```

That would preserve legacy menu clutter instead of extracting coherent web modules.

### Preferred Web Shape

1. `Operations`

- Salary Data Viewer
- Tax Data Viewer
- Reconciliation

2. `Configuration`

- Component Copy
- Paysheet Headers
- Taxsheet Headers

3. `Reports`

- Payroll Exports
- Tax Exports
- Statutory Exports
- Consolidated Exports
 - Report Browser

4. `Documents`

- Payslip
- Taxsheet
- Form16

5. `Communication`

- Employee Mailer

6. `Imports`

- Form16 Data

### Execution Sequencing Recommendation

1. implement `OperationalContext` and shared `Employee Selection Host`
2. implement metadata configuration family
3. implement `DocumentExecutionService`
4. implement document rendering family
5. implement report/export family
6. implement communication workspace on top of document execution services
7. implement `Form16 Data` through the import platform
8. defer low-confidence screens until stronger business evidence exists

## Important Cautions

### `Pay Sheet` Is Overloaded

`frmPaySheet` is a legacy aggregation point, not a clean domain boundary. Several dropdown choices inside it likely belong in separate web destinations.

It behaves more like a `Legacy Reporting Hub` than a single report workspace. Modern decomposition should separate:

- payroll reports
- employee reports
- tax reports
- statutory reports
- finance exports
- utility exports

### `Tax Sheet` Is Not the Same as `Taxsheet Pdf`

One is a register/export workspace and one is a document renderer. They should share services, not become the same screen.

### `Mail Employees` Is a Real Workspace

It should not be reduced to a `send mail` button on payslip/taxsheet screens. Legacy behavior shows it owns recipient selection, attachment strategy, and message mode logic.

### `PDF Writer` Is Weak Evidence

Its designer suggests intent, but code-behind does not support treating it as a mature legacy module. It should remain deferred unless business users confirm active usage.

### `View Log` and `Tax Component Tree` Need Confirmation

They appear in permissions/menu topology but meaningful form execution was not found in the current legacy sweep. Treat them as unresolved requirements, not implemented modules.

## Visual Follow-Up

The current PDF is enough to classify the module families. Additional screenshots would still help later for:

- exact grid/button layouts of the configuration screens
- whether `PDF Writer`, `View Log`, or `Tax Component Tree` were active in another build
- operator flow details inside `Mail Employees`

Those visuals are useful for UI parity, but they are not blocking the current architectural model.

## Final Position

The `Utilities`, `Statutory`, and `Reports` menus do not define one implementation track. They define several reusable web subsystems that should be modeled by behavior:

- operational viewing
- metadata configuration
- report/export execution
- document execution and rendering
- communication
- import platform integration

The architecture risk here is mostly classification risk, not technical feasibility risk. If classification stays clean, the implementation can reuse a large amount of shell, context, rendering, and export infrastructure instead of reproducing legacy menu sprawl.
