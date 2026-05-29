# Modernization Execution Roadmap

## Purpose

This note captures the frozen implementation roadmap for the ongoing `PayTrakWeb` modernization effort.

This roadmap is not sequenced by legacy menu order. It is sequenced by:

- dependency pressure
- architectural risk reduction
- proof-oriented milestone closure

Guiding principle:

```text
Build reusable foundations first
    ->
prove difficult patterns early
    ->
then scale across modules
```

## Phase 0 - Platform Stabilization

Purpose:

- freeze cross-cutting rules

Deliverables:

- navigation facade principle
- `WorkflowFamily`
- `WorkspaceHostType`
- `ChangeMode`
- coding conventions
- phase completion gates

Done when:

```text
Cross-cutting contracts frozen
```

## Phase 1 - Shared Execution Contracts

Purpose:

- define architectural primitives only
- do not build feature behavior yet

Deliverables:

- `BaseExecutionContext`
- `ImportExecutionContext`
- `OperationalContext`
- execution resolver pattern
- execution definition pattern
- audit contracts
- session ownership contracts

Done when:

```text
Resolver pipeline can execute
without module-specific branching
```

## Phase 2 - Import Platform Hardening

Purpose:

- normalize existing import infrastructure

Deliverables:

- `ImportSession`
- `ImportWorkflowRegistry`
- validation pipeline
- `ImportExecutionLog`
- commit strategy resolution

Proving slice:

- `Master Import`

Done when:

```text
One workflow runs:

Workbook
-> staging
-> validation
-> review
-> commit
-> audit
```

## Phase 3 - Employee Platform Proving Slice

Implement:

- `NewJoinee`
- `ExistingEmployee`
- `EmployeeOtherInformation`

Validate:

- insert semantics
- patch semantics
- shared staging

Done when:

```text
One insert
+ 
One patch workflow

complete successfully
```

## Phase 4 - Paired Workflow Proving Slice

Implement:

- `Tax Declaration`
- `Tax Proof`
- `Rent Declaration`
- `Rent Proof`

Validate:

- shared staging
- different commit strategies

Done when:

```text
Two paired workflows
share infrastructure
but execute differently
```

## Phase 5 - Operational Context Platform

Purpose:

- operationalize shared context

Implement:

- `EmployeeSelectionHost`
- pay-group resolver
- period resolver
- `OperationalExecutionResolver`

Done when:

```text
Multiple viewers can reuse
the same operational context
```

## Phase 6 - Output / Document / Distribution Engine

Implement:

- `DocumentExecutionService`
- PDF generation
- Excel generation
- attachment byte generation
- download pipeline
- preview pipeline
- bulk packaging hooks

Done when:

```text
One execution request can generate:

Preview
Download
Attachment output
```

## Phase 7 - Hybrid Workspace Foundation

Implement:

- `ComponentMetadataResolver`
- `DynamicSchemaBuilder`
- `WorkspaceContextProvider`

Done when:

```text
Dynamic metadata
can generate workspace behavior
```

## Phase 8 - Salary Workspace

Implement:

- `Fixed Salary`
- `Variable Earnings`
- `Variable Deductions`
- `Variable Others`
- `Salary Adjustment`

Done when:

```text
Dynamic schema
+
hybrid import behavior
operate together
```

## Phase 9A - Utilities Operational Viewers

Implement:

- `View Salary Data`
- `View Tax Data`
- `Pay Reconciliation`

Done when:

```text
Operational viewers run through
OperationalContext
```

## Phase 9B - Report / Document Workspaces

Implement:

- `Payslip`
- `Taxsheet`
- `Form16`
- `Report Browser`

Done when:

```text
All outputs use
DocumentExecutionService
```

## Phase 9C - Communication Workspace

Implement:

- `Mail Employees`

Done when:

```text
Documents can be generated
and distributed from one workflow
```

## Phase 10 - Deferred Modules

Implement only after validation:

- `LIC`
- `LOP`
- `LOP Delete`
- `LOP Repay`

## Phase 11 - Expanded Parity Suite

Parity is not terminal-only. It starts from `Phase 3` and continues throughout execution.

Per workflow capture:

- input
- validation output
- inserted rows
- skipped rows
- errors
- rendered output

Done when:

```text
Behavior matches legacy expectations
```

## Permanent Delivery Rules

### Rule 1

```text
Preserve analyst-facing navigation
```

### Rule 2

```text
No module implementation
before classification
```

Classification set:

- pure import
- hybrid workspace
- paired workflow
- dynamic schema
- insert/patch

### Rule 3

```text
No phase closes
without exit criteria
```

### Rule 4

```text
Parity is continuous
not terminal
```

## Final Position

This roadmap should be treated as the current implementation authority for modernization sequencing.

The remaining uncertainty is expected to come from legacy runtime discovery and parity behavior, not from roadmap structure.
