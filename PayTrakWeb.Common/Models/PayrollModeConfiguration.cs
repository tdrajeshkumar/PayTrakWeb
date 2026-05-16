namespace PayTrakWeb.Common.Models;

public sealed class PayrollModeConfiguration
{
    public SalaryProcessingMode Mode { get; init; }

    public int ComponentTypeId { get; init; }

    public int CalculationTypeId { get; init; }

    public string RetrieveStoredProcedure { get; init; } = string.Empty;

    public string RetrieveAllStoredProcedure { get; init; } = string.Empty;

    public string SourceTableName { get; init; } = string.Empty;

    public bool AllowSelection { get; init; }

    public bool IsSelectionMandatory { get; init; }

    public bool EnableLoad { get; init; }

    public bool PersistSelectionSeparately { get; init; }

    public bool AllowNegative { get; init; }

    public bool EnableValueEditing { get; init; }

    public bool EnableBulkPaste { get; init; }

    public bool IsMasterModule { get; init; }

    public PayrollGridMode GridMode { get; init; } = PayrollGridMode.DynamicComponents;
}
