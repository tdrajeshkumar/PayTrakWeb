# Salary Details – Fixed Earnings : Codex Instruction Pack

## Objective
Implement "Salary Details - Fixed Earnings" in ASP.NET Core 8 MVC by following the same architecture already used for:

- PayGroup
- Component Master
- Tax Component
- Employee Details

Do NOT perform a WinForms 1:1 conversion.

Reuse existing Stored Procedures and existing SQL behavior during stabilization phase.

---

# Architecture Rules (Strict)

Project:

PayTrakWeb.sln

Layers:

PayTrakWeb.Web
PayTrakWeb.Business
PayTrakWeb.Data
PayTrakWeb.Common

Flow:

Controller
→ Service
→ Repository
→ Database

Rules:

- No DB calls from Controller
- No DataTable/DataSet outside Repository layer
- Repository may use ADO.NET and SPs
- Business layer converts DataTable → DTOs
- JS logic in wwwroot/js
- Logging mandatory
- Use DTOs
- Use dependency injection
- Inline validations
- Bootstrap UI
- Serilog logging

---

# Current Functional Understanding

Fixed Earnings module currently acts as:

1. Employee selection module
2. Dynamic component retrieval module
3. Employee process save module

Current WinForms does NOT save component values.

Save operation currently only saves:

PayGroupId
EmpCode

into processing table.

Do NOT invent:

- Inline component editing
- Component save APIs
- Bulk update

until consultant confirmation.

---

# UI Design

Create menu:

Masters
    Salary Details
        Fixed Earnings

Controller:

SalaryFixedEarningsController

Views:

Views/SalaryFixedEarnings/

Files:

Index.cshtml

wwwroot/js/salary-fixed-earnings.js

wwwroot/css/salary-fixed-earnings.css

---

# Screen Layout

Top Card:

Pay Group [dropdown] [search]

Wage Period
[From] [To]

Entry Type
(o) All
(o) Selection

Middle Split Layout:

LEFT:
Dynamic Salary Grid

RIGHT:
Employee Selection Grid

Bottom:

Loaded Records
Selected Records

Employee Search (typeahead)

Buttons:

OK
SAVE
LOAD
CLEAR

Remove:

Retrieve button
Search In Table button

---

# Typeahead behavior

When Selection mode:

Load employee list once.

Typing filters:

- EmpCode
- EmployeeName

ESC:

Clear filter
Restore complete list.

Filtering should happen client-side.

---

# Future extensibility requirement

Do NOT build isolated module.

Create foundation for:

PayrollDataEntryEngine

Modes:

FixedEarning
FixedDeduction
FixedOthers
VariableEarning
VariableDeduction
VariableOthers
AdjustmentEntry
TaxEntry

Current implementation only activates:

FixedEarning

---

# DTOs

Business/DTOs/SalaryFixedEarnings/

Create:

FixedEarningSearchDto.cs
EmployeeSelectionDto.cs
FixedEarningRowDto.cs
FixedEarningViewDto.cs
OperationResultDto.cs


FixedEarningSearchDto:

```csharp
public class FixedEarningSearchDto
{
    public int PayGroupId { get; set; }

    public DateTime WagePeriodFrom { get; set; }

    public DateTime WagePeriodTo { get; set; }

    public bool IsSelectionMode { get; set; }

    public List<string> EmployeeCodes { get; set; } = new();
}
```

EmployeeSelectionDto:

```csharp
public class EmployeeSelectionDto
{
    public string EmpCode { get; set; }

    public string Name { get; set; }

    public bool Selected { get; set; }
}
```

FixedEarningRowDto:

```csharp
public class FixedEarningRowDto
{
    public string EmpCode { get; set; }

    public string EmployeeName { get; set; }

    public Dictionary<string, decimal?> Components { get; set; }
        = new();
}
```

FixedEarningViewDto:

```csharp
public class FixedEarningViewDto
{
    public List<EmployeeSelectionDto> Employees { get; set; }
        = new();

    public List<FixedEarningRowDto> SalaryDetails { get; set; }
        = new();
}
```

---

# Repository Layer

Create:

IFixedEarningRepository.cs
FixedEarningRepository.cs

Methods:

```csharp
public interface IFixedEarningRepository
{
    DataTable GetEmployees(
        int payGroupId);

    DataTable GetSalaryDetails(
        int payGroupId,
        string employeeCodes,
        DateTime from,
        DateTime to);

    void SaveEmployeesToProcess(
        int payGroupId,
        List<string> employeeCodes);

    DataTable LoadEmployeesToProcess(
        int payGroupId);
}
```

Repository should reuse:

USPGetSalaryDetailFixed
USPGetSalaryDetailFixedAllEmplo

Reuse existing process save logic.

Do NOT rewrite SP.

---

# Service Layer

Create:

IFixedEarningService.cs
FixedEarningService.cs

Methods:

```csharp
Task<List<EmployeeSelectionDto>>
GetEmployeesAsync(int payGroupId);

Task<List<FixedEarningRowDto>>
GetSalaryDetailsAsync(
FixedEarningSearchDto request);

Task<OperationResultDto>
SaveEmployeesAsync(
int payGroupId,
List<string> employeeCodes);

Task<List<EmployeeSelectionDto>>
LoadSavedEmployeesAsync(
int payGroupId);
```

Business layer converts:

DataTable
→ DTO

Dynamic component columns:

Detect all columns except:

EmpCode
Name

Convert remaining columns:

Dictionary<string,decimal?>

---

# Controller

Create:

SalaryFixedEarningsController.cs

Endpoints:

```csharp
public IActionResult Index()

[HttpGet]
public async Task<IActionResult>
GetEmployees(int payGroupId)

[HttpPost]
public async Task<IActionResult>
GetSalaryDetails(
FixedEarningSearchDto request)

[HttpPost]
public async Task<IActionResult>
Save(
SaveEmployeeRequest request)

[HttpGet]
public async Task<IActionResult>
Load(
int payGroupId)
```

Use:

try/catch
ILogger
OperationResultDto

---

# JavaScript

Create:

wwwroot/js/salary-fixed-earnings.js

Responsibilities:

Load employees

Selection handling

Select All

Typeahead filtering

ESC reset

Loaded count

Selected count

AJAX calls

Dynamic salary grid rendering

Save

Clear

No inline HTML onclick.

Use event binding.

---

# Dynamic Grid Requirement

Do not hardcode:

BASIC
HRA
CONVEYANCE

Render columns dynamically.

Pseudo:

For each component in Components dictionary:

Create column

Populate values

Required because PayGroup changes columns.

---

# Logging

Mandatory:

Repository:

Log SQL failures

Service:

Log mapping failures

Controller:

Log API exceptions

Use:

ILogger<T>

---

# Dependency Injection

Program.cs

```csharp
services.AddScoped<IFixedEarningRepository,
FixedEarningRepository>();

services.AddScoped<IFixedEarningService,
FixedEarningService>();
```

---

# Future Plan (Do NOT implement now)

Phase 2:

Activate engine mode:

FixedDeduction
FixedOthers

Phase 3:

Variable Earnings
Variable Deductions
Variable Others

Phase 4:

Adjustment Entry
Tax Entry

Phase 5:

Reusable shared component:

Views/Shared/
_PayrollDynamicGrid.cshtml

Views/Shared/
_EmployeeSelection.cshtml

Phase 6:

Consultant confirmation:

- inline component edit
- component persistence
- Excel import
- mass update
- copy paygroup

Do not implement these until confirmed.

---

Implementation expectation:

Generate complete code for all layers with no placeholders and maintain consistency with Employee/PayGroup modules.


I created the complete Codex instruction pack and aligned it with the architecture and patterns that've already established for PayGroup, Component, Tax Component, and Employee Details.

The instruction pack includes:

Exact architecture rules
UI layout specification
DTO definitions
Repository contract
Service contract
Controller endpoints
JS responsibilities
Dynamic component grid handling
DI registrations
Logging requirements
Reuse of existing stored procedures
Future PayrollDataEntry engine plan
Explicit “do not invent functionality” constraints

I also locked in the decisions we made:

Reuse existing stored procedures during stabilization
No inline component editing
No component persistence assumptions
Replace Retrieve/Search buttons with typeahead + Esc reset
Build foundation for a future reusable PayrollDataEntry engine
Implement only Fixed Earnings mode now
Keep dynamic component columns driven by SP output

One additional note for Codex during implementation (not included as a requirement but something I would watch carefully):

The current SP output is dynamic and may contain columns such as:

BASIC
HRA
CONVEYANCE
MEDICAL
...

Do not try to create strongly typed DTO properties for these. The Dictionary<string, decimal?> Components approach should stay. Otherwise every future PayGroup change becomes a code change.

That is one place where legacy systems typically become brittle.
