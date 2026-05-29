namespace PayTrakWeb.Business.Dtos.Transactions;

public enum TransactionModuleType
{
    VariableEarning = 1,
    VariableDeduction = 2,
    VariableOthers = 3,
    AdjustmentEarning = 4,
    AdjustmentDeduction = 5,
    AdjustmentOthers = 6,
    TaxEntry = 7,
    TaxAdjustmentEntry = 8,
    LeaveEntry = 9,
    SchedulerEntry = 10,
    ReschedulerEntry = 11
}
