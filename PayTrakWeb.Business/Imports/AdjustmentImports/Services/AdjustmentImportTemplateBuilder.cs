using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentImportTemplateBuilder : IAdjustmentImportTemplateBuilder
{
    private static readonly IReadOnlyList<AdjustmentImportTemplateColumn> TemplateColumns =
    [
        new AdjustmentImportTemplateColumn
        {
            ColumnKey = "EmployeeCode",
            HeaderText = "EmployeeCode",
            IsRequired = true
        },
        new AdjustmentImportTemplateColumn
        {
            ColumnKey = "EmployeeName",
            HeaderText = "EmployeeName",
            IsReviewOnly = true
        },
        new AdjustmentImportTemplateColumn
        {
            ColumnKey = "ComponentCode",
            HeaderText = "ComponentCode",
            IsRequired = true
        },
        new AdjustmentImportTemplateColumn
        {
            ColumnKey = "Amount",
            HeaderText = "Amount",
            IsRequired = true
        },
        new AdjustmentImportTemplateColumn
        {
            ColumnKey = "Remarks",
            HeaderText = "Remarks"
        }
    ];

    private readonly IAdjustmentComponentMetadataProvider _metadataProvider;

    public AdjustmentImportTemplateBuilder(IAdjustmentComponentMetadataProvider metadataProvider)
    {
        _metadataProvider = metadataProvider;
    }

    public async Task<AdjustmentImportTemplateResult> BuildAsync(
        AdjustmentImportContext context,
        CancellationToken cancellationToken = default)
    {
        var components = await _metadataProvider.GetComponentsAsync(context, cancellationToken).ConfigureAwait(false);
        return new AdjustmentImportTemplateResult
        {
            Columns = TemplateColumns,
            Components = components
        };
    }
}
