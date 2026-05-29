# Modernization Session Regain Context

## Purpose

This note is a high-signal regain summary for future chat sessions. It captures the most important architecture, design, implementation-state, and delivery-governance decisions established during the recent modernization work.

Read this first when restarting context.

## 1. Product-Level Principle

The analyst-facing legacy navigation is a product contract and should be preserved unless there is a strong product reason to change it.

Frozen pattern:

`Navigation Facade -> Workspace Host -> Execution Context -> Execution Resolver -> Services -> Repositories`

Meaning:

- preserve legacy top-level menus such as `Processing`, `Import`, `Utilities`, `Statutory`, `Reports`
- preserve familiar analyst vocabulary such as `Payslip`, `Taxsheet`, `Mail Employees`, `Pay Reconciliation`, `Pay Sheet`
- modernize internal execution aggressively behind the workspace boundary

Primary note:

- [Navigation-Facade.Architecture.md](D:\CODEX\PaytrakWeb\Navigation-Facade.Architecture.md)

## 2. Two Execution Spines Govern The Modernized System

### Import Spine

Import workflows follow:

`ImportExecutionContext -> ImportExecutionResolver -> ImportExecutionDefinition -> Validation / Commit pipeline`

Key concepts:

- `WorkflowFamily`
- `WorkspaceHostType`
- `ChangeMode`
- resolver-owned validation and commit policy
- session-oriented staging, review, and commit flow

### Operational Spine

Utilities / statutory / reports / communication workflows follow:

`OperationalContext -> OperationalExecutionResolver -> OperationalExecutionDefinition -> Viewer / Report / Document / Communication services`

Key concepts:

- pay-group context
- wage-period context
- employee-selection context
- execution mode

This is the non-import equivalent of the import execution seam.

## 3. Imports Were Reframed As A Platform

The import estate should not be ported screen-by-screen from WinForms. It should be treated as a shared platform with workflow families and proving slices.

Key discoveries:

- `NewJoinee` and `ExistingEmployee` are related but should remain separate workflows
- salary-related imports exposed **hybrid operational workspaces**
- some workflows use **dynamic schema generation** driven by pay-group/component metadata
- declaration/proof pairs are a recurring platform pattern
- `Insert`, `Edit`, and `Revision` are execution semantics, not cosmetic UI modes

Primary notes:

- [ImportPlatform.Architecture.md](D:\CODEX\PaytrakWeb\ImportPlatform.Architecture.md)
- [Phase6.ImportPlatform.ImplementationNotes.md](D:\CODEX\PaytrakWeb\Phase6.ImportPlatform.ImplementationNotes.md)

## 4. Utilities / Statutory / Reports Are A Module Ecosystem

These menus are not one subsystem. They split into several families:

- operational viewers
- metadata configuration
- report/export workspaces
- document rendering workspaces
- communication workspace
- import-platform consumers

Major shared discovery:

- `EmployeeSelectionContext` / `OperationalContext` is the shared host pattern across many of these modules

Primary note:

- [Utilities-Statutory-Reports.Architecture.md](D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md)

## 5. Frozen Modernization Roadmap

Implementation sequencing should follow:

- dependency pressure
- architectural risk reduction
- proof-oriented milestones

Not legacy menu order.

Frozen roadmap:

- `Phase 0`: Platform stabilization
- `Phase 1`: Shared execution contracts
- `Phase 2`: Import platform hardening
- `Phase 3`: Employee platform proving slice
- `Phase 4`: Paired workflow proving slice
- `Phase 5`: Operational context platform
- `Phase 6`: Output / document / distribution engine
- `Phase 7`: Hybrid workspace foundation
- `Phase 8`: Salary workspace
- `Phase 9A`: Utilities operational viewers
- `Phase 9B`: Report / document workspaces
- `Phase 9C`: Communication workspace
- `Phase 10`: Deferred modules
- `Phase 11`: Expanded parity suite

Primary note:

- [Modernization.ExecutionRoadmap.md](D:\CODEX\PaytrakWeb\Modernization.ExecutionRoadmap.md)

## 6. Permanent Delivery Rules

These rules are the working delivery guardrails:

### Rule 1

`Preserve analyst-facing navigation`

### Rule 2

`No module implementation before classification`

Practical classification set for ongoing work:

- `Pure Import Workspace`
- `Hybrid Operational Workspace`
- `Paired Workflow`
- `Dynamic Schema Workflow`
- `Insert/Patch Workflow`
- `Operational Viewer`
- `Report/Document Workspace`
- `Communication Workspace`
- `Lifecycle Review Workspace`

### Rule 3

`No phase closes without exit criteria`

### Rule 4

`Parity is continuous, not terminal`

Primary compliance note:

- [Modernization.Compliance.md](D:\CODEX\PaytrakWeb\Modernization.Compliance.md)

## 7. Documentation Was Split For Honesty

Project-level modernization notes were intentionally split so architecture, implementation depth, and compliance do not get blurred together.

Use:

- [Modernization.ImplementationArchitectureAndCompliance.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationArchitectureAndCompliance.md)
- [Modernization.ImplementationStatus.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationStatus.md)
- [Modernization.Compliance.md](D:\CODEX\PaytrakWeb\Modernization.Compliance.md)

Interpretation:

- architecture note = stable implementation architecture and governing design decisions
- status note = foundation/proving-slice/parity/production-confidence reality
- compliance note = permanent-rules audit

## 8. Truth Boundary For Future Chats

The strongest safe project-level claim after this work is:

- modernization architecture is strong and stable
- shared execution seams are defined and materially implemented
- multiple workflow families have foundations or proving slices
- parity completion is still ongoing
- some lifecycle behaviors remain intentionally conservative or deferred

Avoid claiming:

- universal full implementation
- universal production parity
- closure of all deferred destructive payroll semantics

## 9. Database / Runtime Testing Constraint

The web app can use the **same legacy database** for side-by-side testing with WinForms, but additive web support tables may be created.

Important nuance:

- business commits were intended to target the same legacy business tables / proc paths where possible
- the web platform may introduce additive session/stage/audit tables
- those additive objects should not break the WinForms ADO.NET application because they do not replace legacy tables

This matters for parity testing and shared-environment decisions.

## 10. Recovery Order For A New Chat

When resuming in a fresh session:

1. read this note
2. read the module-specific architecture note for the active work area
3. check [Modernization.ImplementationStatus.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationStatus.md) before assuming a module or phase is production-complete
4. check [Modernization.Compliance.md](D:\CODEX\PaytrakWeb\Modernization.Compliance.md) before claiming rules compliance

## 11. Most Important Current Notes

- [Navigation-Facade.Architecture.md](D:\CODEX\PaytrakWeb\Navigation-Facade.Architecture.md)
- [ImportPlatform.Architecture.md](D:\CODEX\PaytrakWeb\ImportPlatform.Architecture.md)
- [Utilities-Statutory-Reports.Architecture.md](D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md)
- [Modernization.ExecutionRoadmap.md](D:\CODEX\PaytrakWeb\Modernization.ExecutionRoadmap.md)
- [Modernization.ImplementationArchitectureAndCompliance.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationArchitectureAndCompliance.md)
- [Modernization.ImplementationStatus.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationStatus.md)
- [Modernization.Compliance.md](D:\CODEX\PaytrakWeb\Modernization.Compliance.md)
