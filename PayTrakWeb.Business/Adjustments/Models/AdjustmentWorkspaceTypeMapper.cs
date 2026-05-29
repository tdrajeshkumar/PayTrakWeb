using PayTrakWeb.Business.Imports.AdjustmentImports;
using PayTrakWeb.Business.Imports;

namespace PayTrakWeb.Business.Adjustments.Models;

public static class AdjustmentWorkspaceTypeMapper
{
    public static AdjustmentWorkspaceType FromRouteKey(string workspaceKey)
    {
        return workspaceKey.Trim().ToLowerInvariant() switch
        {
            "variableearnings" => AdjustmentWorkspaceType.Earnings,
            "earnings" => AdjustmentWorkspaceType.Earnings,
            "deductions" => AdjustmentWorkspaceType.Deductions,
            "others" => AdjustmentWorkspaceType.Others,
            _ => throw new ArgumentException($"Unsupported adjustment workspace key '{workspaceKey}'.", nameof(workspaceKey))
        };
    }

    public static string ToRouteKey(AdjustmentWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            AdjustmentWorkspaceType.Earnings => "VariableEarnings",
            AdjustmentWorkspaceType.Deductions => "Deductions",
            AdjustmentWorkspaceType.Others => "Others",
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unsupported adjustment workspace type.")
        };
    }

    public static string ToWorkspaceTitle(AdjustmentWorkspaceType workspaceType)
    {
        return $"{ToWorkspaceLabel(workspaceType)} Adjustment Workspace";
    }

    public static string ToWorkspaceLabel(AdjustmentWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            AdjustmentWorkspaceType.Earnings => "Variable Earnings",
            AdjustmentWorkspaceType.Deductions => "Deductions",
            AdjustmentWorkspaceType.Others => "Others",
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unsupported adjustment workspace type.")
        };
    }

    public static string ToCreateTitle(AdjustmentWorkspaceType workspaceType)
    {
        return $"Create Manual {ToWorkspaceLabel(workspaceType)} Adjustment";
    }

    public static string ToImportType(AdjustmentWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            AdjustmentWorkspaceType.Earnings => ImportTypes.AdjustmentEarning,
            AdjustmentWorkspaceType.Deductions => ImportTypes.AdjustmentDeduction,
            AdjustmentWorkspaceType.Others => ImportTypes.AdjustmentOthers,
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unsupported adjustment workspace type.")
        };
    }

    public static AdjustmentImportType ToImportAdjustmentType(AdjustmentWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            AdjustmentWorkspaceType.Earnings => AdjustmentImportType.Earnings,
            AdjustmentWorkspaceType.Deductions => AdjustmentImportType.Deductions,
            AdjustmentWorkspaceType.Others => AdjustmentImportType.Others,
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unsupported adjustment workspace type.")
        };
    }
}
