namespace PayTrakWeb.Common.Models;

public enum SalaryProcessingMode
{
    FixedEarning = 1,
    FixedDeduction = 2,
    FixedOther = 3,
    VariableEarning = 4,
    VariableDeduction = 5,
    VariableOther = 6,
    AdjustmentEarning = 7,
    AdjustmentDeduction = 8,
    AdjustmentOther = 9,
    TaxEntry = 10,
    TaxAdjustment = 11
}
