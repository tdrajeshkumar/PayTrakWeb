namespace PayTrakWeb.Data.Configuration;

public sealed class DataAccessOptions
{
    public const string SectionName = "DataAccess";

    public bool UseSampleData { get; set; } = true;
    public string EmployeeListStoredProcedure { get; set; } = "sp_GetEmployees";
}
