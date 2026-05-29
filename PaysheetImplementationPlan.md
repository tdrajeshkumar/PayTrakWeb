I agree with this baseline. It now fits the architecture already established across Transaction, Tax Sheet, and Import platforms instead of becoming another migrated WinForms screen.

I would make only a few additional refinements before freezing it for implementation.

# 1. Separate catalog metadata from execution behavior

Avoid putting executable behavior directly inside `PaySheetReportDefinition`.

Instead of:

```csharp
PaySheetReportDefinition
{
    Key
    StoredProcedure
    ExecutionStrategyKey
}
```

prefer:

```csharp
PaySheetReportDefinition
{
    Key
    LegacyLabel
    StoredProcedure
    SupportsPreview
    SupportsExport
    RequiredParameters
    OutputKind
}

IPaySheetExecutionStrategyResolver
{
    Resolve(PaySheetReportDefinition definition)
}
```

Reason:

The catalog should remain declarative:

```text
What is this report?
```

while the resolver answers:

```text
How should this report execute?
```

Otherwise behavior begins leaking into metadata and eventually becomes hidden service-locator logic.

---

# 2. Introduce a report request context object early

The service layer should not accumulate:

```csharp
PrepareAsync(
    int payGroupId,
    int month,
    int year,
    string reportType,
    string employeeCodes,
    string filterField,
    string filterValue,
    string location
)
```

Instead:

```csharp
PaySheetExecutionContext
{
    PayGroupId
    Month
    Year

    EmployeeScope

    SelectedEmployees

    FilterField
    FilterValue

    PTLocation

    UserId
}
```

Flow becomes:

```text
Load Context
    ↓
Resolve Report Definition
    ↓
Resolve Strategy
    ↓
Execute(Context)
```

This prevents parameter explosion.

---

# 3. Make employee/filter infrastructure a platform component

You proposed extracting shared infrastructure from Tax Sheet.

I would make that explicit:

```text
Business
    /Services/Utilities/Common

        EmployeeSelectionWorkspaceService
```

Contracts:

```csharp
IEmployeeScopeResolver

IFilterValueProvider

IEmployeeSelectionParser
```

Responsibilities:

```text
Selection Criteria
    ↓
Filter resolution
    ↓
Employee retrieval
    ↓
Employee code normalization
```

because Tax Sheet and Pay Sheet already overlap heavily.

Future modules likely to reuse it:

* Form16
* View Tax Data
* Reconciliation
* Payslip
* Export utilities

---

# 4. Explicitly model unsupported legacy reports

I strongly agree with your decision, but I would formalize it:

```csharp
ReportAvailabilityStatus
{
    Supported,
    Unsupported,
    LegacyPlaceholder
}
```

Catalog example:

```csharp
new()
{
    Key="EMPLOYEE_OTHER_INFORMATION",
    LegacyLabel="EMPLOYEES OTHER INFORMATION",
    AvailabilityStatus=LegacyPlaceholder
}
```

UI behavior:

```text
Visible in dropdown
    ↓
Selectable
    ↓
Message:

"Legacy menu exists but implementation source not yet identified."
```

instead of:

```text
404
Not implemented
```

That preserves analyst trust.

---

# 5. Add generated artifact lifecycle ownership

You already mentioned generated preview/export artifacts.

I would make ownership explicit:

```text
Generated
    /PaySheet
        /{SessionId}
            Report.xlsx
```

with:

```csharp
IGeneratedArtifactService
```

Responsibilities:

* generate filename
* session ownership
* cleanup
* expiry
* download/open

Reason:

Tax Sheet, Form16, and future Excel-first workflows will likely reuse this.

---

# 6. Freeze implementation order

I would execute in this order:

```text
Phase P1
    Shared employee/filter extraction

Phase P2
    PaySheetReportDefinition catalog

Phase P3
    Strategy infrastructure

Phase P4
    Repository/SP wiring

Phase P5
    PaySheetWorkspaceService

Phase P6
    Controller + View

Phase P7
    Export artifact generation

Phase P8
    Parity tests

Phase P9
    Unsupported legacy report placeholders
```

This reduces refactoring later.

---

# Final frozen architecture

```text
Utilities/PaySheet

    Controller
        UtilitiesPaySheetController

    Workspace

        PaySheetWorkspaceService

    Catalog

        PaySheetReportDefinition
        ReportDefinitionRegistry

    Execution

        IPaySheetExecutionStrategy
        StrategyResolver

        GridReportStrategy
        SingleSheetExcelStrategy
        MultiSheetExcelStrategy
        CsvExportStrategy
        UnsupportedLegacyReportStrategy

    Shared

        IEmployeeScopeResolver
        IFilterValueProvider
        IEmployeeSelectionParser

    Artifacts

        IGeneratedArtifactService

    DTOs

        PaySheetExecutionContext
        PaySheetGridResult
        PaySheetGeneratedFile
```

At this point I would consider the architecture sufficiently stable to begin implementation rather than continue redesign iterations.
