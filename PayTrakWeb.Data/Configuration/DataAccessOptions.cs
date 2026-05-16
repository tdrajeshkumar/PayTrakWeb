namespace PayTrakWeb.Data.Configuration;

public sealed class DataAccessOptions
{
    public const string SectionName = "DataAccess";

    public bool UseSampleData { get; set; } = true;
    public string EmployeeMasterLookupsStoredProcedure { get; set; } = "sp_Employee_GetMasterLookups";
    public string EmployeeGetAllStoredProcedure { get; set; } = "sp_Employee_GetAll";
    public string EmployeeGetByIdStoredProcedure { get; set; } = "sp_Employee_GetById";
    public string EmployeeExistsByCodeStoredProcedure { get; set; } = "sp_Employee_ExistsByCode";
    public string EmployeeSaveStoredProcedure { get; set; } = "sp_Employee_Save";
    public string SlabPtLocationListStoredProcedure { get; set; } = "sp_Slab_GetPTLocations";
    public string SlabTypeListStoredProcedure { get; set; } = "sp_GetSlabTypes";
    public string SearchSlabsStoredProcedure { get; set; } = "sp_SearchSlabs";
    public string GetSlabByIdStoredProcedure { get; set; } = "sp_GetSlabById";
    public string GetSlabRangesStoredProcedure { get; set; } = "sp_GetSlabRanges";
    public string SaveSlabStoredProcedure { get; set; } = "sp_SaveSlab";
    public string PayGroupGetAllStoredProcedure { get; set; } = "sp_PayGroup_GetAll";
    public string PayGroupGetByIdStoredProcedure { get; set; } = "sp_PayGroup_GetById";
    public string PayGroupSaveStoredProcedure { get; set; } = "sp_PayGroup_Save";
    public string ComponentGetAllStoredProcedure { get; set; } = "sp_Component_GetAll";
    public string PayGroupComponentGetStoredProcedure { get; set; } = "sp_PayGroupComponent_Get";
    public string PayGroupComponentDeleteStoredProcedure { get; set; } = "sp_PayGroupComponent_Delete";
    public string PayGroupComponentInsertStoredProcedure { get; set; } = "sp_PayGroupComponent_Insert";
    public string SalaryFixedAllEmployeesStoredProcedure { get; set; } = "USPGetSalaryDetailFixedAllEmployee";
}
