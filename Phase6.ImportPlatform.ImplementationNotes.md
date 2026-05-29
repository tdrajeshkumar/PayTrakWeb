# Phase 6 Import Platform Implementation Notes

## Purpose

This note records what was actually implemented during Phase 6 of the import-platform roadmap, why key decisions were taken, and which areas remain intentionally deferred.

It is a companion to:

- [ImportPlatform.Architecture.md](D:\CODEX\PaytrakWeb\ImportPlatform.Architecture.md)

This document is implementation-facing, not discovery-facing.

## Core Outcome

Phase 6 was implemented by **normalizing and extending the existing web import platform**, not by building a second framework beside it.

That decision was important because the web application already contained the right architectural seeds:

- import session persistence
- workflow definition registration
- orchestration
- validation pipeline
- file upload and workbook parsing
- emerging hybrid transaction workflows

The final Phase 6 execution path was:

`ExecutionContext -> ExecutionResolver -> ExecutionDefinition -> Validation Pipeline -> Commit Strategy`

With runtime identity expressed through:

- `Workflow`
- `WorkflowFamily`
- `ChangeMode`
- `WorkspaceHostType`

## What Was Implemented

### Phase 6A - Platform Normalization

Extended the existing platform so execution identity is first-class.

Implemented concepts:

- `ChangeMode`
- `WorkflowFamily`
- `WorkspaceHostType`
- `ImportExecutionContext`
- `ImportExecutionDefinition`
- `ImportExecutionResolver`

Extended existing platform behavior:

- import session persistence
- orchestration/session creation
- runtime definition resolution
- controller/session DTO flow

Important decision:

- `ValidationProfile` and `CommitStrategy` are **resolved by platform policy**, not caller-supplied.

Why:

- avoids UI/pipeline policy leakage
- prevents future `if workflow == ...` growth
- keeps execution behavior registry-owned

### Phase 6B - Proving Slices

#### Master Import

Kept as a platform-hardening slice, not proof that all import families are solved.

It validates:

- session creation
- workbook handling
- staging/review
- commit pipeline

#### Employee Import Platform

Implemented as a shared employee import platform with separate commit behaviors.

Shared:

- session/upload/validate/stage/review shell
- employee staging repository/table

Separate commit strategies:

- `NewJoinee`
- `ExistingEmployee`
- `EmployeeOtherInformation`

Important decision:

- `NewJoinee` was **not** merged with `ExistingEmployee`
- `EmployeeOtherInformation` was treated as a patch-style workflow from day one

Why:

- shared dump semantics do not imply shared commit semantics
- insert and patch behavior are materially different

### Phase 6C.1 - Paired Workflow Infrastructure

Implemented paired workflow hosting for:

- `Tax Declaration`
- `Tax Proof`
- `Rent Declaration`
- `Rent Proof`

Shared:

- session flow
- staging family
- validation shell

Separate:

- declaration commit behavior
- proof commit behavior

Important decision:

- paired workflows were modeled as **shared staging with distinct commit strategies**

Why:

- legacy shows operational pairing, not persistence equivalence
- validation pipeline structure is implemented, but full legacy business-rule parity is still ongoing

### Phase 6C.2 - Leave And Reimbursement Family

Implemented:

- `LeaveBalance`
- `LeaveEntry`
- `ReimbursementEligibility`
- `ReimbursementClaim`
- `PreviousYearBalance`

Shared:

- normalized platform flow
- stage/review/commit shell

Important decision:

- `LeaveEntry` import commit reuses existing leave workspace/service behavior where possible

Why:

- aligns import and operational behavior
- reduces risk of a second transaction semantic path
- validation pipeline structure is implemented, but full legacy SQL-rule parity is still ongoing

### Phase 6D - Hybrid Workspace Foundation

Implemented the shared hybrid foundation required before building salary-family hosting.

Added:

- `ComponentMetadataResolver`
- `DynamicSchemaBuilder`
- `TransactionImportHost`
- `WorkspaceContextProvider`
- `ValidationContextResolver`

Important decision:

- foundation services were extracted as reusable hybrid services, not embedded inside one salary screen

Why:

- dynamic salary import behavior is metadata-driven
- the same host pattern will matter beyond one module

### Phase 6E - Salary Workspace Delivery

Implemented a salary-family shell that composes existing working surfaces instead of rewriting them.

Delivered:

- `Salary Workspace` controller/view shell
- module rail for:
  - `Fixed Salary`
  - `Variable Earnings`
  - `Variable Deductions`
  - `Variable Others`
  - `Salary Adjustment`
- hybrid context loading using the Phase 6D foundation
- navigation entry in Transactions

Important decisions:

- the salary workspace is a **federating shell**
- it points to real working manual/import/history surfaces
- it does **not** fake full parity where execution is not yet present

Why:

- fixed salary, variable salary, and adjustments already exist as different operational shapes
- Phase 6E needed to unify navigation and module language, not destroy working slices

Important correction made during implementation:

- pay-group wage period values currently come back as strings in the existing app contract, so the workspace parses them before binding hybrid context

Dependency note:

- the salary workspace depends on `ComponentMetadataResolver`, `DynamicSchemaBuilder`, and `ValidationContextResolver`

### Phase 6F - LIC / LOP Shared Track

Implemented as a **shared operational track with UI shape intentionally deferred**.

Delivered:

- `Employee Financial Track` hub
- explicit cards for:
  - `LIC Details`
  - `Loss Of Pay`
  - `LOP Delete`
  - `LOP Repay`
- navigation entry
- backlinks from current `LIC` and `Leave / LOP` workspaces

Important decisions:

- `LIC` remains a declaration-style operational workspace
- `LOP` continues through the existing leave-entry operational model
- `LOP Delete` and `LOP Repay` were **not faked**

Why:

- the current web layer supports trusted `LIC` maintenance
- the current web layer supports trusted `LOP` create/update
- the current web layer does **not yet** expose the downstream payroll lifecycle semantics needed for safe delete/repay implementation

This phase intentionally preserves architectural honesty over superficial parity.

## Runtime Decisions That Should Not Be Reopened Casually

### 1. Extend Existing Platform, Do Not Rebuild

Do not create `ImportPlatformV2`.

Continue extending the existing imports infrastructure under:

- `PayTrakWeb.Business/Imports`
- `PayTrakWeb.Data/Repositories/Imports`

### 2. Keep Execution Policy Platform-Owned

Do not let controllers or UI supply:

- validation profile names
- commit strategy names
- schema builder identity

Those should continue to be resolved by registry/resolver policy.

Future-proofing note:

- `ImportExecutionDefinition` should be treated as versionable policy

Recommended evolution:

- add a `Version` field before workflow behavior starts diverging materially across payroll years or policy revisions

### 3. Keep Business Family Separate From Host Shape

Do not merge:

- business family classification

with:

- delivery/workspace shape

Continue treating these separately:

- `WorkflowFamily`
- `WorkspaceHostType`

### 4. Keep Insert/Patch/Revision Semantics Explicit

Do not collapse:

- `NewJoinee`
- `ExistingEmployee`
- declaration vs proof
- LOP lifecycle variants

into generic "employee import" or "leave import" behavior.

### 5. Do Not Over-Consolidate Hybrid Workspaces Prematurely

The following are intentionally **not** treated as one final merged screen:

- `LIC`
- `LOP`
- `LOP Delete`
- `LOP Repay`

They share an implementation track, not yet a final host workspace.

### 6. Strengthen Session Ownership Before Large-Scale Parallel Usage

Legacy repeatedly used session-scoping ideas such as:

- operator/IP ownership
- not-processed state
- target workflow context

The current platform already has a workable session model, but abandoned-session and collision handling should be strengthened before assuming broad concurrent usage.

Recommended evolution:

- add stronger owner/session-scope semantics to `ImportSession`
- make recovery/abandonment behavior explicit per workflow family

## Database Impact

### Existing Business Tables / Paths Reused

Where possible, business commits were routed into existing tables or existing service/repository transaction paths.

Examples:

- employee save path
- leave entry / loss of pay path
- declaration/tax/rent transaction paths
- reimbursement/leave balance business tables

### Additive Support Tables Were Introduced

The web import platform creates/supports additive metadata tables such as:

- `ImportSession`
- `ImportAuditLog`
- `ImportWorkflowDefinition`
- `ImportWorkflowRegistryState`
- `EmployeeImportStage`
- `PairedImportStage`
- `LeaveReimbursementImportStage`

These are support objects for the web platform.

Important decision:

- support-table creation was accepted because it is additive and does not break the legacy WinForms app

Why:

- the goal was same-business-DB behavioral testing, not zero-schema-change purity

## What Is Live Versus Deferred

### Live

- platform execution identity and registry normalization
- master import proving slice
- employee import platform
- paired tax/rent workflows
- leave/reimbursement import family
- hybrid metadata/schema foundation
- salary workspace shell
- employee financial track hub
- LIC operational workspace
- leave / LOP create-update operational workspace

### Deferred Or Intentionally Thin

- variable salary dedicated import execution parity
- full legacy SQL-rule parity for all validation families
- dedicated `LOP Delete` lifecycle implementation
- dedicated `LOP Repay` lifecycle implementation
- final consolidated workspace decision for the LIC/LOP family
- polished UI workspaces for all backend-first pure import families

## Why Some Areas Stayed Conservative

### Variable Salary Import Execution

The hybrid foundation now understands the metadata and schema shape, but that does not automatically mean the web app should expose a fake "complete" variable-salary import executor.

The workspace currently tells the truth:

- manual workspace is live
- import foundation is ready
- full execution parity is still follow-on work

### LOP Delete / Repay

Legacy separates these for a reason.

That suggests payroll-processing-state dependencies such as:

- processed vs unprocessed rows
- deletion markers
- reopen/repay timing
- downstream payroll effects

Until those semantics are ported deliberately, it is safer to expose them as deferred first-class track items than to guess.

## Recommended Next Work After Phase 6

1. Create a small implementation follow-up for variable salary import execution if business priority is high.
2. Perform legacy parity analysis specifically for `LOP Delete` and `LOP Repay` lifecycle rules.
3. Add targeted acceptance notes per implemented workflow family where behavior now depends on web-side approximations rather than legacy SQL batches.
4. Add UI refinement only after semantic parity decisions are stable.
5. Build an acceptance parity suite per workflow family covering workbook input, validation output, inserted rows, skipped rows, and error rows.

## Verification Status

Each implemented Phase 6 slice was build-verified during execution.

Final status at the end of Phase 6:

- `dotnet build D:\CODEX\PaytrakWeb\PayTrakWeb.sln`
- result: `0` errors, `0` warnings

## Final Position

Phase 6 platform architecture should be considered **stable**.

The normalized execution model, workflow-family handling, hybrid foundation, and shared-track decisions are now in place.

What remains is no longer core platform redesign. It is:

- behavioral parity refinement
- lifecycle completion
- workflow deepening
- selective UI deepening

This distinction matters.

Platform foundation:

- implemented and stable

Workflow parity:

- partially complete

Operational parity:

- ongoing

Future changes should build on this platform shape, not reopen the core architecture unless a new legacy discovery clearly contradicts it.
