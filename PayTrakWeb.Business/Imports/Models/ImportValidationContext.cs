using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportValidationContext
{
    public required ImportSession Session { get; init; }

    public required ImportDefinition Definition { get; init; }

    public required ImportWorkbookResult Workbook { get; init; }

    public IReadOnlyCollection<string> AllowedHeaders { get; init; } = [];

    public IReadOnlyCollection<string> EmployeeCodes { get; init; } = [];

    public IReadOnlyCollection<string> ComponentCodes { get; init; } = [];

    public AdjustmentImportContext? AdjustmentContext { get; init; }

    public IReadOnlySet<string> AdjustmentComponentCatalog { get; init; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, AdjustmentComponentMetadata> AdjustmentAllowedComponents { get; init; }
        = new Dictionary<string, AdjustmentComponentMetadata>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, int> EmployeeLookup { get; init; }
        = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, decimal> ExistingAdjustmentAmounts { get; init; }
        = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
}
