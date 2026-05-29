namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface IPayrollPeriodLockService
{
    Task<bool> IsLockedAsync(
        int payGroupId,
        DateTime wageFrom,
        DateTime wageTo);
}
