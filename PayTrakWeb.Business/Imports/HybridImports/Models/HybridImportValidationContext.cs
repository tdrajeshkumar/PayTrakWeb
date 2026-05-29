namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridImportValidationContext
{
    public IReadOnlySet<string> EmployeeCodes { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public int EmployeeCount { get; set; }

    public int ComponentCount { get; set; }

    public IReadOnlyDictionary<string, HybridImportComponentDescriptor> Components { get; set; }
        = new Dictionary<string, HybridImportComponentDescriptor>(StringComparer.OrdinalIgnoreCase);
}
