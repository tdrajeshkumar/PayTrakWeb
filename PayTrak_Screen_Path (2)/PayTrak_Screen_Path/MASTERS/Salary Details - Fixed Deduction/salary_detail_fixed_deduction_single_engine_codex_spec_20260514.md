# PayTrakWeb – Consolidated Codex Instruction
## Salary Details Engine (Fixed Deductions implementation using Single Processing Engine)

---

# 1. Objective

Implement:

Masters → Salary Details → Fixed Deductions

using the common Salary Details Engine architecture already established during Fixed Earnings discussion.

IMPORTANT:

Do NOT create separate implementations such as:

- FixedDeductionService
- FixedDeductionRepository
- FixedDeductionController
- VariableDeductionService
- AdjustmentService

These screens are only different entry points into one processing engine.

Use one reusable salary engine driven by Processing Mode.

---

# 2. Legacy Inputs To Analyze Before Coding

Analyze all legacy files before implementation:

UI:
- frmSalaryDetailsFixedDeductions.cs
- frmSalaryDetailsFixedDeductions.designer.cs

Business:
- EmpFixedSalaryMasterBusinessLogic.cs
- EmpToProcessBusinessLogic.cs

Repository:
- EmpFixedSalaryMasterRepository.cs
- EmpToProcessRepository.cs

Database:
- USPGetSalaryDetailFixed.sql
- USPGetSalaryDetailFixedAllEmployee.sql
- USPGetEmployeeDetail.sql

Identify:

1. Retrieval logic
2. Save logic
3. Employee selection logic
4. Existing processing table logic
5. Dynamic component generation
6. Existing transaction boundaries

Never directly translate WinForms events.

---

# 3. Architecture Rules

Strict flow:

Controller
→ Service
→ Repository
→ Database

Never:

Controller → SQL
Controller → DataTable
Controller → Repository
View → Repository

Repository:

- ADO.NET only
- Stored procedures only
- SQL logic only

Service:

- Business rules
- DTO mapping
- Validation

Controller:

- Request handling only

---

# 4. Existing Solution Structure To Follow

Business:

PayTrakWeb.Business

    Abstractions
        ISalaryDetailService.cs

    Dtos
        SalaryDetailRequestDto.cs
        SalaryDetailLookupDto.cs
        SalaryDetailGridDto.cs
        SalaryDetailSaveRequestDto.cs
        EmployeeSelectionDto.cs
        OperationResultDto.cs

    Services
        SalaryDetailService.cs

Data:

PayTrakWeb.Data

    Abstractions
        ISalaryDetailRepository.cs

    Models
        SalaryDetailModel.cs

    Repositories
        SalaryDetailRepository.cs

Web:

PayTrakWeb.Web

Controllers
    SalaryDetailController.cs

ViewModels
    SalaryDetailViewModel.cs

Views
    SalaryDetail
        Index.cshtml

wwwroot

    js
        salary-detail-engine.js

    css
        salary-detail.css

---

# 5. Processing Mode Engine

Create:

```csharp
public enum SalaryProcessingMode
{
    FixedEarning=1,
    FixedDeduction=2,
    FixedOther=3,
    VariableEarning=4,
    VariableDeduction=5,
    VariableOther=6,
    AdjustmentEarning=7,
    AdjustmentDeduction=8,
    AdjustmentOther=9,
    TaxEntry=10,
    TaxAdjustment=11
}
```

Fixed Deduction screen passes:

```csharp
mode=SalaryProcessingMode.FixedDeduction
```

---

# 6. Controller

Create only:

```csharp
public class SalaryDetailController : Controller
{
    IActionResult Index(
        SalaryProcessingMode mode)

    Task<JsonResult> GetLookupMasters()

    Task<JsonResult> Search()

    Task<JsonResult> Retrieve()

    Task<JsonResult> Save()

    Task<JsonResult> GetSelectedEmployees()
}
```

Routes:

/Masters/SalaryDetail/FixedDeduction
/Masters/SalaryDetail/FixedEarning
/Transactions/SalaryDetail/VariableEarning

Internally route to same controller.

---

# 7. Request DTO

```csharp
public class SalaryDetailRequestDto
{
    public int PayGroupId {get;set;}

    public SalaryProcessingMode Mode {get;set;}

    public bool IsSelectedEmployeesOnly {get;set;}

    public List<int> EmployeeIds {get;set;}
}
```

---

# 8. Single Lookup Load (Important)

Do not make multiple calls.

Load all lookup data with one DB call.

Repository:

```csharp
GetLookupMastersAsync()
```

Return:

```csharp
public class SalaryDetailLookupDto
{
    public List<LookupItemDto> PayGroups {get;set;}

    public DateTime WageFrom {get;set;}

    public DateTime WageTo {get;set;}
}
```

Load once during page initialization.

---

# 9. UI Layout

Top section:

- Pay Group dropdown
- Description textbox (readonly)
- Wage Period From
- Wage Period To
- Search button
- Entry Type radio
    - All
    - Selection
- Retrieve button

Middle:

LEFT GRID

Salary detail values

RIGHT GRID

Employee selection

Footer:

- Loaded records
- Search
- Total records
- Selected records

Buttons:

- Load
- Save
- Clear
- Close

---

# 10. Dynamic Columns

Component columns vary.

Never hardcode:

BASIC
HRA
VPF
PF

Use:

```csharp
public class SalaryDetailGridDto
{
    public string EmpCode {get;set;}

    public string EmployeeName {get;set;}

    public Dictionary<string,object>
    Components
    {get;set;}
}
```

Generate columns in JS dynamically.

---

# 11. Search Button Logic

Search only loads:

- Paygroup information
- Wage period

Do NOT retrieve employees.

---

# 12. Retrieve Button Logic

If:

EntryType=All

Load all employees.

If:

EntryType=Selection

Load selected employees.

Repository internally decides SP.

Example:

```csharp
switch(mode)
{
    case FixedDeduction:

        spName="USPGetSalaryDetailFixed";

        componentType="D";

        break;
}
```

---

# 13. Save Logic

Must be transactional.

Sequence:

1 Delete existing processing records

2 Insert selected rows

3 Commit

Rollback on failure.

Repository:

```csharp
using var transaction=
connection.BeginTransaction();
```

Save DTO:

```csharp
public class SalaryDetailSaveRequestDto
{
    public int PayGroupId {get;set;}

    public SalaryProcessingMode Mode {get;set;}

    public List<EmployeeSelectionDto>
    Employees
    {get;set;}
}
```

---

# 14. Employee Selection Logic

Maintain client-side state:

```javascript
selectedEmployees=[];
```

Persist during:

- paging
- sorting
- searching

Select all updates:

- Selected records count

---

# 15. DataTable + Typeahead Requirement

Mandatory.

Implement:

```javascript
const table=$('#salaryTable')
.DataTable();

$('#txtSearch').on(
'keyup',
function(){

 table.search(
 this.value
 ).draw();

});
```

Add:

- debounce
- autocomplete

---

# 16. Shared Javascript

Do NOT create:

salary-fixed-deduction.js
salary-fixed-earning.js

Create:

salary-detail-engine.js

Initialize:

```javascript
salaryEngine.init({
mode:2
});
```

Mode=2

means Fixed Deduction.

---

# 17. Shared View

Create:

Views/SalaryDetail/Index.cshtml

Dynamic title:

```csharp
ViewBag.Title=
mode.GetDisplayName();
```

---

# 18. Logging

Repository:

- SQL exceptions
- timeout
- save failures

Service:

- business validation
- business failures

Use existing middleware.

---

# 19. Menu Integration

Add:

Masters

    Salary Details

        Fixed Earnings
        Fixed Deductions
        Fixed Others

Transactions

    Variable Earnings
    Variable Deductions
    Variable Others

    Adjustment Earnings
    Adjustment Deductions
    Adjustment Others

    Tax Entry
    Tax Adjustment Entry

All menu items point to same engine.

---

# 20. Final Rule

The legacy system exposes many screens.

The web application must expose:

ONE Salary Details Engine

with:

- one controller
- one service
- one repository
- one JS engine
- one shared view
- processing mode driven behavior

No duplicated code.

