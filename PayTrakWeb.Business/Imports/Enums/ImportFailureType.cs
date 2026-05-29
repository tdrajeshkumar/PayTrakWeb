namespace PayTrakWeb.Business.Imports.Enums;

public enum ImportFailureType
{
    Validation = 1,
    Parsing = 2,
    Workflow = 3,
    Commit = 4,
    Infrastructure = 5
}
