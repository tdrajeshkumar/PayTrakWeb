namespace PayTrakWeb.Common.Models;

public static class SalaryProcessingModeExtensions
{
    public static string ToModeName(this SalaryProcessingMode mode)
    {
        return mode switch
        {
            SalaryProcessingMode.FixedEarning => "FixedEarning",
            SalaryProcessingMode.FixedDeduction => "FixedDeduction",
            SalaryProcessingMode.FixedOther => "FixedOther",
            SalaryProcessingMode.VariableEarning => "VariableEarning",
            SalaryProcessingMode.VariableDeduction => "VariableDeduction",
            SalaryProcessingMode.VariableOther => "VariableOther",
            SalaryProcessingMode.AdjustmentEarning => "AdjustmentEarning",
            SalaryProcessingMode.AdjustmentDeduction => "AdjustmentDeduction",
            SalaryProcessingMode.AdjustmentOther => "AdjustmentOther",
            SalaryProcessingMode.TaxEntry => "TaxEntry",
            SalaryProcessingMode.TaxAdjustment => "TaxAdjustment",
            _ => mode.ToString()
        };
    }

    public static string ToDisplayName(this SalaryProcessingMode mode)
    {
        return mode switch
        {
            SalaryProcessingMode.FixedEarning => "Salary Details - Fixed Earnings",
            SalaryProcessingMode.FixedDeduction => "Salary Details - Fixed Deductions",
            SalaryProcessingMode.FixedOther => "Salary Details - Fixed Others",
            SalaryProcessingMode.VariableEarning => "Salary Details - Variable Earnings",
            SalaryProcessingMode.VariableDeduction => "Salary Details - Variable Deductions",
            SalaryProcessingMode.VariableOther => "Salary Details - Variable Others",
            SalaryProcessingMode.AdjustmentEarning => "Salary Details - Adjustment Earnings",
            SalaryProcessingMode.AdjustmentDeduction => "Salary Details - Adjustment Deductions",
            SalaryProcessingMode.AdjustmentOther => "Salary Details - Adjustment Others",
            SalaryProcessingMode.TaxEntry => "Salary Details - Tax Entry",
            SalaryProcessingMode.TaxAdjustment => "Salary Details - Tax Adjustment Entry",
            _ => "Salary Details"
        };
    }

    public static string ToAreaName(this SalaryProcessingMode mode)
    {
        return mode switch
        {
            SalaryProcessingMode.FixedEarning or SalaryProcessingMode.FixedDeduction or SalaryProcessingMode.FixedOther => "Masters",
            _ => "Transactions"
        };
    }
}
