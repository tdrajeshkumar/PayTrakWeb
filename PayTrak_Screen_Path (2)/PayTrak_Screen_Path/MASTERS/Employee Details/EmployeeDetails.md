This is based on:

* Existing PayTrakWeb architecture and solution structure 
* Master system instructions 
* Existing Employee WinForms flow and lookup loading approach 
* Employee module goals for single lookup loading and UI behavior 

---

# CODEX IMPLEMENTATION INSTRUCTION — Employee Master Module

## Objective

Implement **Masters → Employee Details** in PayTrakWeb following existing PayTrakWeb architecture and patterns already used in:

* Slab
* PayGroup
* Component

DO NOT invent architecture.

Strictly follow:

```text
Controller
    ↓
Service Layer
    ↓
Repository
    ↓
Stored Procedures
    ↓
Database
```

Never bypass layers.

---

# Existing Solution Structure

Use existing structure:

```text
PayTrakWeb.Business
    Abstractions
    Services
    Dtos

PayTrakWeb.Data
    Abstractions
    Repositories
    Models

PayTrakWeb.Web
    Controllers
    ViewModels
    Views/Employees
    wwwroot/js
    wwwroot/css
```

---

# Files to Create

## Business Layer

Create:

```text
IEmployeeService.cs
EmployeeService.cs

EmployeeDto.cs
EmployeeLookupDto.cs
EmployeeSaveRequestDto.cs
EmployeeSearchDto.cs
EmployeeGridDto.cs
```

---

## Data Layer

Create:

```text
IEmployeeRepository.cs
EmployeeRepository.cs

EmployeeModel.cs
EmployeeLookupModel.cs
```

---

## Web Layer

Create:

```text
EmployeeController.cs

ViewModels/Employees/

EmployeeViewModel.cs
EmployeeLookupViewModel.cs

Views/Employees/

Index.cshtml
_PersonalTab.cshtml
_OfficialTab.cshtml
_ApplicableTab.cshtml
_CommonTab.cshtml

wwwroot/js/employee.js
wwwroot/css/employee.css
```

---

# Single Lookup Optimization (Important)

Current WinForms loads dropdowns individually:

```csharp
Commons.getDataTableRecorddropdown(...)
```

This causes many database hits.

Replace with:

```csharp
GetEmployeeMasterLookups()
```

Single repository method.

Return:

```csharp
public class EmployeeLookupDto
{
    public List<LookupItemDto> ActiveStatuses {get;set;}

    public List<LookupItemDto> Titles {get;set;}

    public List<LookupItemDto> PayModes {get;set;}

    public List<LookupItemDto> Banks {get;set;}

    public List<LookupItemDto> ProcessStatuses {get;set;}

    public List<LookupItemDto> PayGroups {get;set;}

    public List<LookupItemDto> LeaveGroups {get;set;}

    public List<LookupItemDto> Departments {get;set;}

    public List<LookupItemDto> Designations {get;set;}

    public List<LookupItemDto> Levels {get;set;}

    public List<LookupItemDto> Categories {get;set;}

    public List<LookupItemDto> CostCenters {get;set;}

    public List<LookupItemDto> Locations {get;set;}

    public List<LookupItemDto> Divisions {get;set;}

    public List<LookupItemDto> States {get;set;}

    public List<LookupItemDto> PTLocations {get;set;}
}
```

Repository:

```csharp
Task<EmployeeLookupDto> GetEmployeeMasterLookups();
```

Stored procedure:

```sql
sp_Employee_GetMasterLookups
```

Use:

```sql
SELECT Id,ShortName Name FROM ActiveStatusMaster;

SELECT Id,ShortName Name FROM TitleMaster;

SELECT Id,ShortName Name FROM PayModeMaster;

SELECT Id,ShortName Name FROM BankMaster;

SELECT Id,ShortName Name FROM ProcessStatusMaster;

SELECT Id,ShortName Name FROM PayGroupMaster;

SELECT Id,ShortName Name FROM DepartmentMaster;

SELECT Id,ShortName Name FROM DesignationMaster;

SELECT Id,ShortName Name FROM LeaveGroupMaster;

SELECT Id,ShortName Name FROM LevelMaster;

SELECT Id,ShortName Name FROM CategoryMaster;

SELECT Id,ShortName Name FROM CostCentreMaster;

SELECT Id,ShortName Name FROM LocationMaster;

SELECT Id,ShortName Name FROM DivisionMaster;

SELECT Id,ShortName Name FROM StateMaster;

SELECT Id,ShortName Name FROM PTLocationMaster;
```

Read with:

```csharp
reader.NextResult()
```

Map into DTO.

---

# Employee Save DTO

Create:

```csharp
public class EmployeeSaveRequestDto
{
    public int Id {get;set;}

    public string EmployeeCode {get;set;}

    public string ClientCode {get;set;}

    public int ActiveStatusId {get;set;}

    public string FirstName {get;set;}

    public string MiddleName {get;set;}

    public string LastName {get;set;}

    public DateTime DOB {get;set;}

    public DateTime DOJ {get;set;}

    public DateTime? DOR {get;set;}

    public DateTime? DOL {get;set;}

    public string Gender {get;set;}

    public int PayModeId {get;set;}

    public int BankId {get;set;}

    public string AccountNo {get;set;}

    public string IFSCCode {get;set;}

    public string PFNo {get;set;}

    public string UANNo {get;set;}

    public string EsiNo {get;set;}

    public string PANNo {get;set;}

    public string AadhaarNo {get;set;}

    public string FatherName {get;set;}

    public string Email {get;set;}

    public int PayGroupId {get;set;}

    public int DepartmentId {get;set;}

    public int DesignationId {get;set;}

    public bool PFApplicable {get;set;}

    public bool ESIApplicable {get;set;}

    public bool PensionApplicable {get;set;}
}
```

---

# UI Layout

Implement Bootstrap tabs:

```html
Personal
Official
Applicable
Common
```

Map from WinForms tabs.

Use:

```html
<nav>
<ul class="nav nav-tabs">
```

---

# Button State Machine

Replicate WinForms behavior:

| Mode    |      Add |     Edit |     Save |   Cancel |   Clear |
| ------- | -------: | -------: | -------: | -------: | ------: |
| Initial |  Enabled | Disabled | Disabled | Disabled | Enabled |
| Add     | Disabled | Disabled |  Enabled |  Enabled | Enabled |
| Edit    | Disabled | Disabled |  Enabled |  Enabled | Enabled |
| Saved   |  Enabled |  Enabled | Disabled | Disabled | Enabled |

Move logic into:

```javascript
employee.js
```

Example:

```javascript
function setFormMode(mode)
{
     switch(mode)
     {
         case "add":

             disableButton("#btnAdd");
             disableButton("#btnEdit");

             enableButton("#btnSave");
             enableButton("#btnCancel");

             enableForm();

         break;

         case "view":

             enableButton("#btnAdd");

             disableButton("#btnSave");
             disableForm();

         break;
     }
}
```

---

# Validation

Move all validation to:

```text
wwwroot/js/employee.js
```

Implement:

```javascript
validateEmployee()
```

Rules:

```javascript
Employee code required

First name required

Paygroup required

DOB required

DOJ required

Gender required

PayMode required

PF Number numeric

UAN numeric

Aadhaar = 12 digits

PAN format:

[A-Z]{5}[0-9]{4}[A-Z]

Email format validation

IFSC format validation
```

Inline messages:

```html
<span class="validation-message"></span>
```

No alerts.

---

# Search Grid

Current WinForms:

```text
FetchAll
Search Name
Search in table
```

---

Implement:

```javascript
var employeeTable=
$("#employeeTable").DataTable({
     paging:true,
     ordering:true,
     searching:true
});
```

---

# Typeahead Requirement

Load all employee records once:

```javascript
var allEmployees=[];
```

Implement:

```javascript
$("#txtSearch").autocomplete({

source:function(request,response){

response(

allEmployees
.filter(x=>

x.employeeName
.toLowerCase()
.includes(request.term.toLowerCase()))

.map(x=>x.employeeName)

)

}

});
```

Do not hit DB repeatedly.

Filtering must happen client-side.

---

# Controller Endpoints

```csharp
GET

Employees/Index

GET

Employees/GetLookups

GET

Employees/GetAll

GET

Employees/Get/{id}

POST

Employees/Save

PUT

Employees/Update

```

---

# Service Layer Rules

Service:

```csharp
public async Task<OperationResultDto>
Save(EmployeeSaveRequestDto dto)
{
     Validate(dto);

     return await _repo.Save(dto);
}
```

Repository should not contain business validation.

---

# Repository Rules

Use ADO.NET only.

Pattern:

```csharp
using var conn=new SqlConnection();

using var cmd=new SqlCommand();
```

No EF.

No SQL in controller.

---

# Exception Handling

Mandatory:

```csharp
try
{

}
catch(Exception ex)
{
_logger.LogError(ex,
"Error saving employee");

throw;
}
```

---

# DI Registration

Add:

```csharp
services.AddScoped
<
IEmployeeRepository,
EmployeeRepository>();

services.AddScoped
<
IEmployeeService,
EmployeeService>();
```

---

# Menu Integration

Add:

```text
Masters
   Employee Details
```

to existing master menu.

---

# Refactor Requirement

After implementation identify reusable methods:

Move to:

```text
CommonRepository

GetLookupData()

GetLookupMultiResult()

BindDropdown()

LoadGridData()
```

Move shared JS into:

```text
wwwroot/js/common.js
```

Examples:

```javascript
enableButton()

disableButton()

showValidation()

clearValidation()
```

---

# Critical Constraints

DO NOT:

```text
Use ViewBag for master data

Put SQL in controllers

Return DataTable to UI

Create repeated lookup calls

Place business rules in repository

Place JS inside Razor views

Use page refreshes for Save/Edit
```

DO:

```text
AJAX for save/load

Bootstrap UI

DataTables

Typeahead

Single lookup DB call

Layered architecture
```

This is now in a form that Codex can execute directly instead of producing assumptions.
