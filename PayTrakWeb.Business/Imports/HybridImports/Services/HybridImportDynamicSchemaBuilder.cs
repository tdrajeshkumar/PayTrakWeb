using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Services;

public sealed class HybridImportDynamicSchemaBuilder : IHybridImportDynamicSchemaBuilder
{
    public Task<HybridImportSchemaDefinition> BuildAsync(
        HybridImportContextRequest request,
        HybridImportWorkspaceContext workspace,
        IReadOnlyList<HybridImportComponentDescriptor> components,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<HybridImportColumnDescriptor> columns = workspace.SourceShape switch
        {
            HybridImportSourceShape.WideByEmployee => BuildWideColumns(components),
            _ => BuildLongFormColumns()
        };

        return Task.FromResult(new HybridImportSchemaDefinition
        {
            SourceShape = workspace.SourceShape,
            Columns = columns,
            AllowedHeaders = columns.Select(column => column.HeaderText).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            RequiredHeaders = columns.Where(column => column.IsRequired).Select(column => column.HeaderText).ToList()
        });
    }

    private static IReadOnlyList<HybridImportColumnDescriptor> BuildWideColumns(IReadOnlyList<HybridImportComponentDescriptor> components)
    {
        var columns = new List<HybridImportColumnDescriptor>
        {
            new()
            {
                ColumnKey = "EmpCode",
                HeaderText = "EmpCode",
                IsRequired = true,
                DecimalPrecision = 0
            }
        };

        columns.AddRange(components
            .OrderBy(component => component.DisplayOrder)
            .ThenBy(component => component.HeaderText, StringComparer.OrdinalIgnoreCase)
            .Select(component => new HybridImportColumnDescriptor
            {
                ColumnKey = component.ColumnKey,
                HeaderText = component.HeaderText,
                ComponentCode = component.ComponentCode,
                IsDynamicComponent = true,
                AllowNegative = component.AllowNegative,
                DecimalPrecision = component.DecimalPrecision
            }));

        return columns;
    }

    private static IReadOnlyList<HybridImportColumnDescriptor> BuildLongFormColumns()
    {
        return
        [
            new HybridImportColumnDescriptor
            {
                ColumnKey = "EmployeeCode",
                HeaderText = "EmployeeCode",
                IsRequired = true,
                DecimalPrecision = 0
            },
            new HybridImportColumnDescriptor
            {
                ColumnKey = "EmployeeName",
                HeaderText = "EmployeeName",
                IsReviewOnly = true,
                DecimalPrecision = 0
            },
            new HybridImportColumnDescriptor
            {
                ColumnKey = "ComponentCode",
                HeaderText = "ComponentCode",
                IsRequired = true,
                DecimalPrecision = 0
            },
            new HybridImportColumnDescriptor
            {
                ColumnKey = "Amount",
                HeaderText = "Amount",
                IsRequired = true,
                AllowNegative = true,
                DecimalPrecision = 2
            },
            new HybridImportColumnDescriptor
            {
                ColumnKey = "Remarks",
                HeaderText = "Remarks",
                DecimalPrecision = 0
            }
        ];
    }
}
