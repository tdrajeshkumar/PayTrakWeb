namespace PayTrakWeb.Web.ViewModels.ComponentMaster;

public sealed class ComponentMasterClientConfigViewModel
{
    public int FixedCalculationTypeId { get; set; }

    public int FormulaCalculationTypeId { get; set; }

    public int VariableCalculationTypeId { get; set; }

    public int EarningComponentTypeId { get; set; }

    public int DeductionComponentTypeId { get; set; }

    public int OthersComponentTypeId { get; set; }

    public int NumberDataTypeId { get; set; }

    public int BooleanDataTypeId { get; set; }

    public int StringDataTypeId { get; set; }

    public string RoundOffLowerCode { get; set; } = string.Empty;

    public string RoundOffHigherCode { get; set; } = string.Empty;

    public string RoundOffNearestCode { get; set; } = string.Empty;

    public string RoundOffNoneCode { get; set; } = string.Empty;
}
