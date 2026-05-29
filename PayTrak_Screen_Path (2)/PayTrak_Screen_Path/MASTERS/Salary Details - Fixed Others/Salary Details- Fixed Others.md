CODEX IMPLEMENTATION INSTRUCTION
MODULE: Salary Details – Fixed Others
1. OBJECTIVE

Implement new module:

Masters -> Salary Details -> Fixed Others

This module manages employee-wise “Fixed Other Components” for a selected Pay Group and Wage Period.

This is NOT a generic CRUD screen.

This module is:

dynamic
payroll-sensitive
employee-selection driven
component-column driven
partially transactional
bulk editable

The implementation must follow EXACTLY the same architecture and coding conventions already established for:

Fixed Earnings
Fixed Deductions
Pay Group
Slab

Do NOT invent a new pattern.

2. ARCHITECTURE (MANDATORY)

Follow strict layered flow:

View
→ Controller
→ Service
→ Repository
→ Stored Procedure

NEVER:

access database from controller
return DataTable to UI
put UI logic in repository
put SQL in service layer
3. PROJECT STRUCTURE

Use existing solution structure exactly as below:

PayTrakWeb.Business
    Abstractions
    Dtos
    Services

PayTrakWeb.Data
    Abstractions
    Models
    Repositories

PayTrakWeb.Web
    Controllers
    ViewModels
    Views
    wwwroot/js
    wwwroot/css

Reference architecture screenshots and structure already defined.

4. MODULE BEHAVIOR (VERY IMPORTANT)

This screen has TWO MAJOR SECTIONS:

LEFT GRID

Dynamic salary component values per employee.

Columns:

EmpCode
Employee Name
Dynamic Component Columns

Dynamic component columns are:

all “Fixed Other” components
mapped to selected PayGroup

These columns are NOT hardcoded.

They must be generated dynamically from repository response.

RIGHT GRID

Employee selection grid.

Columns:

EmpCode
Employee Name
Select (checkbox)

Purpose:

allows selecting subset of employees
affects Retrieve behavior
5. ENTRY TYPE LOGIC

Two radio buttons:

All
Selection
CASE 1 — All

Retrieve all employees for paygroup.

CASE 2 — Selection

Retrieve ONLY selected employees from right-side grid.

IMPORTANT:

save operation also applies ONLY to selected employees
selection state must persist in browser
6. SEARCH FLOW
STEP 1 — Search

User selects:

PayGroup
Wage Period

Clicks:

1. Search

Backend must:

load employees
load dynamic components
load existing fixed-other values
load employee selection list
7. LOOKUP LOADING (IMPORTANT OPTIMIZATION)

This screen contains multiple lookup datasets.

DO NOT make multiple API calls.

Create SINGLE consolidated lookup API:

GET /api/salary-details-fixed-others/lookups

Return:

PayGroups
WagePeriods
ComponentDefinitions
EntryTypes

Single DB roundtrip only.

8. TYPEAHEAD REQUIREMENT (MANDATORY)

For BOTH grids:

implement typeahead filtering
client-side filtering after initial load
no additional DB hit

Use:

DataTables
custom search textbox
instant filtering

Search fields:

EmpCode
Employee Name

Follow project instruction exactly.

9. SAVE BEHAVIOR

Save must:

bulk save all modified rows
transactional
atomic

If ANY row fails:

rollback complete transaction

Use SQL transaction.

10. LOAD BUTTON

Load button must:

reload persisted values
discard unsaved browser changes
11. CLEAR BUTTON

Must:

reset form
clear grids
clear search
clear selection
clear wage period
12. UI REQUIREMENTS

Use:

Bootstrap 5
responsive layout
sticky grid headers
horizontal scrolling for dynamic columns

Do NOT use inline scripts.

Create dedicated files:

wwwroot/js/salary-details-fixed-others.js
wwwroot/css/salary-details-fixed-others.css
13. REQUIRED FILES
BUSINESS LAYER

Create:

ISalaryDetailsFixedOthersService.cs
SalaryDetailsFixedOthersService.cs
DATA LAYER

Create:

ISalaryDetailsFixedOthersRepository.cs
SalaryDetailsFixedOthersRepository.cs
DTOS

Create:

SalaryDetailsFixedOthersLookupDto.cs
SalaryDetailsFixedOthersSearchRequestDto.cs
SalaryDetailsFixedOthersGridDto.cs
SalaryDetailsFixedOthersSaveRequestDto.cs
SalaryDetailsFixedOthersEmployeeDto.cs
SalaryDetailsFixedOthersComponentDto.cs
WEB LAYER

Create:

SalaryDetailsFixedOthersController.cs
SalaryDetailsFixedOthersViewModel.cs
VIEWS

Create:

Views/SalaryDetailsFixedOthers/Index.cshtml
STATIC FILES

Create:

wwwroot/js/salary-details-fixed-others.js
wwwroot/css/salary-details-fixed-others.css
14. DTO DEFINITIONS
SalaryDetailsFixedOthersSearchRequestDto
public class SalaryDetailsFixedOthersSearchRequestDto
{
    public int PayGroupId { get; set; }

    public DateTime WageFrom { get; set; }

    public DateTime WageTo { get; set; }

    public string EntryType { get; set; }

    public List<string> SelectedEmployees { get; set; } = new();
}
SalaryDetailsFixedOthersGridDto
public class SalaryDetailsFixedOthersGridDto
{
    public string EmpCode { get; set; }

    public string EmployeeName { get; set; }

    public Dictionary<string, decimal?> Components { get; set; } = new();
}

IMPORTANT:

dynamic columns
component name = dictionary key

DO NOT hardcode properties.

15. CONTROLLER ENDPOINTS

Create endpoints:

GET     /SalaryDetailsFixedOthers
GET     /api/salary-details-fixed-others/lookups
POST    /api/salary-details-fixed-others/search
POST    /api/salary-details-fixed-others/save
POST    /api/salary-details-fixed-others/load
POST    /api/salary-details-fixed-others/clear
16. SERVICE RESPONSIBILITIES

Service layer must:

convert DataTable → DTO
validate request
enforce business rules
handle dynamic component mapping
sanitize data
coordinate transactional save
17. REPOSITORY RESPONSIBILITIES

Repository layer must:

execute SPs
manage SQL transactions
manage bulk insert/update
map dynamic columns

Use:

ADO.NET
SqlConnection
SqlCommand
SqlDataAdapter

Follow existing repository conventions.

18. STORED PROCEDURES

Use existing procedures wherever reusable:

Referenced uploaded SQLs:

USPGetSalaryDetailFixed1.sql
USPGetSalaryDetailFixedAllEmployee.sql
USPGetEmployeeDetail.sql
USPGetSalaryDetailVariable.sql

Analyze and reuse logic.

Do NOT rewrite payroll logic unnecessarily.

If required create:

USP_SalaryDetailsFixedOthers_Search
USP_SalaryDetailsFixedOthers_Save
USP_SalaryDetailsFixedOthers_Lookups
19. DYNAMIC COLUMN HANDLING (CRITICAL)

This is the hardest part.

Do NOT:

hardcode columns
use static Razor tables

Required approach:

Backend returns:

{
  "components": [
    "PF_ELIGI",
    "ESI_ELIGI",
    "EPS_ELIGI"
  ],
  "rows": [...]
}

JavaScript dynamically builds DataTable columns.

20. JAVASCRIPT REQUIREMENTS

In:

salary-details-fixed-others.js

Implement:

initializePage()
loadLookups()
searchSalaryDetails()
buildDynamicGrid()
bindEmployeeSelection()
saveSalaryDetails()
clearScreen()
loadPersistedData()
21. DATA TABLE REQUIREMENTS

Use DataTables with:

scrollX: true
scrollY: 450
fixedHeader: true
paging: false
searching: true
ordering: false

Typeahead search must work instantly.

22. EMPLOYEE SELECTION LOGIC

Selection grid:

checkbox driven
Select All checkbox
maintain selected employees in JS array

Example:

let selectedEmployees = [];

When EntryType = Selection:

send only selected employees to backend
23. SAVE PAYLOAD FORMAT
{
  "payGroupId": 1,
  "wageFrom": "2025-02-01",
  "wageTo": "2025-02-28",
  "rows": [
    {
      "empCode": "E0001",
      "components": {
        "PF_ELIGI": 1,
        "ESI_ELIGI": 0
      }
    }
  ]
}
24. VALIDATIONS

Mandatory:

PayGroup required
WagePeriod required
At least one employee selected for Selection mode
numeric validation for dynamic values
duplicate employee prevention

Inline validation only.

No alert() popups.

25. LOGGING & EXCEPTION HANDLING

Mandatory:

Serilog logging
repository exception logging
service exception logging
middleware exception handling

Follow existing middleware conventions.

26. MENU INTEGRATION

Add module under:

Masters
    Salary Details
        Fixed Others

Follow existing menu rendering conventions from:

Fixed Earnings
Fixed Deductions
27. DEPENDENCY INJECTION

Register:

builder.Services.AddScoped<
    ISalaryDetailsFixedOthersRepository,
    SalaryDetailsFixedOthersRepository>();

builder.Services.AddScoped<
    ISalaryDetailsFixedOthersService,
    SalaryDetailsFixedOthersService>();
28. SECURITY REQUIREMENTS

Mandatory:

Anti-forgery token
Validate POST payloads
sanitize dynamic inputs
parameterized SQL only
no dynamic SQL concatenation

Payroll data is sensitive.

29. UI BEHAVIOR MATCHING

The web screen must visually and functionally align with existing WinForms behavior from:

frmSalaryDetailsFixedOthers.cs
frmSalaryDetailsFixedOthers.Designer.cs

Including:

left-right layout
selection flow
action buttons
counters
search box
select-all behavior
30. FINAL CLEANUP (MANDATORY)

After implementation:

identify reusable code
centralize DataTable builders
centralize lookup loading helper
centralize grid initialization helper
centralize payroll dynamic component mapper

Avoid duplicated code across:

Fixed Earnings
Fixed Deductions
Fixed Others
Variable Earnings
Variable Deductions
Variable Others
31. IMPORTANT IMPLEMENTATION NOTE

This module is the foundation for:

Variable Earnings
Variable Deductions
Variable Others
Adjustment Entry
Tax Entry

Design for reuse now.

Do NOT tightly couple module names into core logic.

Create reusable payroll dynamic-grid infrastructure.