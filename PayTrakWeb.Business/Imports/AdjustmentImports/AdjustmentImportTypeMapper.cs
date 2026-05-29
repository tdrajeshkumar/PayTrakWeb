using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.AdjustmentImports;

public static class AdjustmentImportTypeMapper
{
    public static AdjustmentImportType FromImportType(string importType)
    {
        if (string.Equals(importType, ImportTypes.AdjustmentEarning, StringComparison.OrdinalIgnoreCase))
        {
            return AdjustmentImportType.Earnings;
        }

        if (string.Equals(importType, ImportTypes.AdjustmentDeduction, StringComparison.OrdinalIgnoreCase))
        {
            return AdjustmentImportType.Deductions;
        }

        if (string.Equals(importType, ImportTypes.AdjustmentOthers, StringComparison.OrdinalIgnoreCase))
        {
            return AdjustmentImportType.Others;
        }

        if (string.Equals(importType, ImportTypes.SalaryAdjustment, StringComparison.OrdinalIgnoreCase))
        {
            return AdjustmentImportType.Earnings;
        }

        throw new AppException($"Import type '{importType}' is not a supported adjustment import type.");
    }

    public static int ToComponentTypeId(AdjustmentImportType importType)
    {
        return importType switch
        {
            AdjustmentImportType.Earnings => 2,
            AdjustmentImportType.Deductions => 1,
            AdjustmentImportType.Others => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(importType), importType, "Unsupported adjustment import type.")
        };
    }
}
