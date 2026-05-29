# Navigation Facade Architecture Note

## Purpose

This note freezes a product-level modernization principle for `PayTrakWeb`:

- preserve the analyst-facing navigation contract from legacy
- modernize the internal execution model underneath

This is not a module-specific rule. It applies across:

- `Processing`
- `Import`
- `Utilities`
- `Statutory`
- `Reports`

It also introduces a reusable architecture pattern for the product:

- `Context-Driven Workspace Pattern`

## Frozen Principle

### Analyst-Facing Contract

Preserve:

- menu structure
- menu names
- operational vocabulary

Examples:

- `Utilities -> Pay Sheet`
- `Utilities -> Tax Sheet`
- `Utilities -> Pay Reconciliation`
- `Utilities -> Mail Employees`
- `Reports -> Payslip`
- `Reports -> Taxsheet`
- `Reports -> Form16`
- `Import -> Tax Declaration`

These are part of analyst muscle memory and operational language. They should be treated as a stable navigation contract unless there is a strong product reason to change them.

### Internal Contract

Modernize aggressively:

- workspace hosts
- execution contexts
- execution resolvers
- services
- rendering
- validation
- persistence

Legacy menu grouping must not dictate internal architecture.

## Core Pattern

The governing architecture pattern is:

```text
Navigation Facade
    ->
Workspace Host
    ->
Execution Context
    ->
Execution Resolver
    ->
Services
    ->
Repositories
```

This separates:

- what the analyst sees
- what the web application executes

## Why This Is Needed

Legacy PayTrak evolved around operational menu language, not around clean subsystem boundaries.

That means the user-facing structure is familiar and valuable, while the internal implementation is fragmented.

If we modernize by replacing the menu language with architecture language, we create unnecessary migration cost:

```text
"Where is Tax Sheet?"
"Where is Pay Reconciliation?"
"Where is Mail Employees?"
```

If we preserve legacy navigation but modernize internally, we get:

- low retraining cost
- stable operator experience
- high internal reuse
- freedom to refactor and evolve execution behavior

## Execution Contexts

This principle works because execution context is the seam between facade and implementation.

### Import Modules

Import workflows should continue to use the import platform pattern:

```text
Import Workspace
    ->
ImportExecutionContext
    ->
ImportExecutionResolver
    ->
Validation / Commit services
```

### Operational / Utility / Report Modules

Operational modules should follow the same idea with their own context model:

```csharp
OperationalContext
{
    int? PayGroupId;
    WagePeriodContext WagePeriod;
    EmployeeSelectionContext EmployeeSelection;
    OperationalExecutionMode ExecutionMode;
}
```

And:

```csharp
EmployeeSelectionContext
{
    string SelectionMode;
    IReadOnlyList<string> EmployeeCodes;
    string ActiveState;
    IReadOnlyDictionary<string, object> FilterCriteria;
}
```

With:

```csharp
enum OperationalExecutionMode
{
    View,
    Export,
    Generate,
    Email,
    Print
}
```

Execution shape:

```text
Workspace Host
    ->
OperationalContext
    ->
OperationalExecutionResolver
    ->
Viewer / Report / Document / Communication services
```

Recommended execution definition:

```csharp
OperationalExecutionDefinition
{
    OperationalExecutionMode ExecutionMode;
    string Renderer;
    string DistributionStrategy;
    string ExportStrategy;
}
```

## Examples

### Example 1: View Salary Data

Analyst sees:

```text
Utilities
    -> View Salary Data
```

Internally:

```text
View Salary Data Workspace
    ->
OperationalContext
    ->
OperationalExecutionResolver
    ->
OperationalViewerService
    ->
Repository
```

### Example 2: Payslip

Analyst sees:

```text
Reports
    -> Payslip
```

Internally:

```text
Payslip Workspace
    ->
OperationalContext
    ->
OperationalExecutionResolver
    ->
DocumentExecutionService
    ->
Renderer
```

### Example 3: Tax Declaration Import

Analyst sees:

```text
Import
    -> Tax Declaration
```

Internally:

```text
Tax Declaration Workspace
    ->
ImportExecutionContext
    ->
ImportExecutionResolver
    ->
Validation
    ->
Commit
```

## Practical Rule

When modernizing a legacy module:

1. preserve where the analyst expects to find it
2. preserve the analyst-facing name unless there is a strong reason to rename it
3. modernize the workspace internals freely
4. introduce or reuse the right execution context
5. introduce or reuse the right execution resolver
6. never let facade naming force poor service or repository structure

## Implementation Rule

Before implementing any module:

1. preserve navigation location and analyst-facing naming
2. classify the workspace type
3. identify the execution context
4. resolve the execution services and resolver path
5. implement the workspace host

This prevents facade-first coding and keeps implementation aligned to the modernization architecture.

## Allowed UX Improvement

This principle does not mean preserving poor workspace design.

What should stay stable:

- menu location
- menu naming
- functional discoverability

What can improve:

- screen layout
- tab/group organization
- workflow clarity
- validation experience
- export/document interaction

Example:

Keep:

```text
Utilities
    -> Pay Sheet
```

But modernize the inside of `Pay Sheet`.

Legacy:

```text
one giant report type dropdown
```

Modern:

```text
Pay Sheet workspace
    with grouped tabs/cards such as:
    Payroll
    Employee
    Statutory
    Finance
    Declarations
```

So the analyst does not relearn navigation, but still gets a better workspace.

## Relationship To Existing Architecture

This principle extends concepts introduced by:

- [ImportPlatform.Architecture.md](D:\CODEX\PaytrakWeb\ImportPlatform.Architecture.md)
- [Utilities-Statutory-Reports.Architecture.md](D:\CODEX\PaytrakWeb\Utilities-Statutory-Reports.Architecture.md)
- [ArchitecturalContext.md](D:\CODEX\PaytrakWeb\ArchitecturalContext.md)

It should be treated as a governing rule above individual module plans.

## Decision

Freeze the following:

```text
Preserve analyst-facing navigation and naming.

Modernize internal execution through:
Workspace Hosts
Execution Contexts
Execution Resolvers
Services
Repositories
```

And use this architecture pattern across the remaining web port:

```text
Navigation Facade
    ->
Workspace Host
    ->
Execution Context
    ->
Execution Resolver
    ->
Services
    ->
Repositories
```

## Final Position

This is a product decision, not just a technical preference.

For `PayTrakWeb`, legacy menus are part of the operational contract with payroll analysts. The safest long-term architecture is:

- preserve analyst navigation
- modernize internals
- use execution context and execution resolver as the seam

That gives the product stability for users and flexibility for engineering.
