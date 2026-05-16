namespace PayTrakWeb.Business.Dtos.Transactions;

public enum TransactionModuleType
{
    VariableEarning = 1,
    VariableDeduction = 2,
    VariableOthers = 3,
    AdjustmentEarning = 4,
    AdjustmentDeduction = 5,
    AdjustmentOthers = 6,
    TaxAdjustmentEntry = 7,
    LeaveEntry = 8,
    SchedulerEntry = 9,
    ReschedulerEntry = 10
}
