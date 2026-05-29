# Modernization Implementation Architecture

## Purpose

This note records the **target implementation architecture and the implemented structural direction** of the modernization effort.

It is intentionally **not** a phase-completion report and **not** a production-readiness statement.

It should be read alongside:

- [Modernization.ExecutionRoadmap.md](D:\CODEX\PaytrakWeb\Modernization.ExecutionRoadmap.md)
- [Modernization.ImplementationStatus.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationStatus.md)
- [Modernization.Compliance.md](D:\CODEX\PaytrakWeb\Modernization.Compliance.md)
- [Navigation-Facade.Architecture.md](D:\CODEX\PaytrakWeb\Navigation-Facade.Architecture.md)
- [ImportPlatform.Architecture.md](D:\CODEX\PaytrakWeb\ImportPlatform.Architecture.md)
- [Utilities-Statutory-Reports.Architecture.md](D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md)

## Reading Rule

When this document says a pattern or service "exists", that means one of the following:

- the architectural contract is defined and in active use
- a foundation implementation exists
- a proving-slice implementation exists

It does **not** mean:

- full legacy parity is complete
- all module behavior is production-hardened
- all deferred lifecycle semantics are implemented

Questions of delivery depth belong in [Modernization.ImplementationStatus.md](D:\CODEX\PaytrakWeb\Modernization.ImplementationStatus.md). Questions of rules adherence belong in [Modernization.Compliance.md](D:\CODEX\PaytrakWeb\Modernization.Compliance.md).

## Governing Pattern

The modernization is governed by the following analyst-to-runtime seam:

`Navigation Facade -> Workspace Host -> Execution Context -> Execution Resolver -> Services -> Repositories`

This preserves analyst vocabulary while allowing implementation modernization behind the workspace boundary.

## External Versus Internal Contract

### Analyst-Facing Contract

The following are treated as stable product vocabulary:

- `Processing`
- `Import`
- `Utilities`
- `Statutory`
- `Reports`

And module names such as:

- `Pay Sheet`
- `Tax Sheet`
- `Payslip`
- `Taxsheet`
- `Form16`
- `Mail Employees`

### Internal Execution Contract

Behind the facade, execution is modernized through:

- context-driven workspaces
- resolver-owned policy
- shared services
- reusable rendering/output flows
- repository-driven persistence

The implementation is therefore intentionally **not** organized by legacy menu structure internally.

## Core Execution Models

### Import Execution

Import workflows use:

- `ImportExecutionContext`
- `ImportExecutionResolver`
- `ImportExecutionDefinition`

This model is responsible for:

- workflow identity
- workflow family
- change mode
- validation routing
- commit strategy routing
- session-scoped execution behavior

### Operational Execution

Utilities, statutory, report, and communication-style workflows use:

- `OperationalContext`
- `OperationalExecutionResolver`
- `OperationalExecutionDefinition`

This model is responsible for:

- pay-group context
- wage-period context
- employee-selection context
- execution mode
- workspace-oriented output behavior

## Stable Architectural Decisions

### 1. Preserve Navigation, Modernize Internals

Analyst-facing navigation remains stable even when workspaces are redesigned internally.

### 2. Resolver-Owned Policy

Controllers and UI surfaces should not choose:

- validation profile
- commit strategy
- renderer
- distribution policy

These belong to resolver-owned execution definitions.

### 3. Business Family And Host Shape Stay Separate

Business classification and workspace hosting shape are separate concerns.

Examples:

- `SalaryImport` is a business family
- `HybridOperationalWorkspace` is a host shape

This separation prevents category drift.

### 4. Prove Hard Patterns Early

The roadmap intentionally proves difficult patterns before broad rollout:

- insert vs patch
- paired workflows
- dynamic schemas
- hybrid workspaces
- shared output/distribution flows

### 5. Do Not Fake Parity

Where destructive payroll semantics or delivery infrastructure are not yet fully proven, the architecture prefers:

- review workspaces
- safe handoffs
- explicit deferral

instead of unsafe parity claims.

## Platform Shape

### Shared Execution Layer

A shared execution layer exists conceptually and in code structure for:

- base execution context
- base execution definition
- session ownership
- execution resolvers

This is the common architectural seam for both import and non-import modules.

### Import Platform Shape

The import platform is structured around:

- session-based workflow execution
- staging-backed validation/review
- resolver-owned workflow behavior
- explicit handling of insert and patch semantics
- support for paired workflows
- support for hybrid/dynamic-schema workflows

### Operational Platform Shape

The operational platform is structured around:

- reusable pay-group and period context
- reusable employee-selection context
- shared operational resolution
- facade workspaces for utilities, reports, and communication

### Output And Distribution Shape

Document/report-style execution is structured around a shared output engine capable of supporting:

- preview
- download
- attachment generation
- packaging

The architectural intent is reuse across reports, rendered documents, and communication workflows.

## Phase Interpretation

The roadmap phases should be interpreted as:

- architecture and proving milestones first
- implementation deepening second
- parity and production hardening as ongoing work

Therefore, a phase being "executed" or "closed" in roadmap terms should not be read as an automatic claim that all parity, lifecycle, and operational edge cases are complete.

## Current Truth Boundary

The strongest truth this note claims is:

- the modernization architecture is stable
- the execution seam is coherent
- the main platform patterns have concrete implementation direction
- multiple proving slices have been established

This note does **not** claim:

- full legacy parity across all workflows
- complete production readiness across all modules
- closure of all deferred lifecycle semantics

## Recommended Use

Use this note when answering:

- What is the intended implementation architecture?
- What runtime seam governs modernization work?
- Which architectural decisions are frozen?
- How should future modules align with the platform?

Do **not** use this note alone to answer:

- Is module X production-complete?
- Is parity complete for workflow Y?
- Is phase Z fully signed off operationally?

Those questions require the companion status and compliance notes.
