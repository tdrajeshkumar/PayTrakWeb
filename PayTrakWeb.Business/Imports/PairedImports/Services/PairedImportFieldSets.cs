namespace PayTrakWeb.Business.Imports.PairedImports.Services;

internal static class PairedImportFieldSets
{
    public static readonly string[] RentMonthHeaders = ["APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"];

    public static readonly HashSet<string> TaxBaseHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "EmpCode",
        "TDSLocation"
    };

    public static readonly HashSet<string> RentSupportedHeaders = new(
        ["EmpCode", .. RentMonthHeaders],
        StringComparer.OrdinalIgnoreCase);
}
