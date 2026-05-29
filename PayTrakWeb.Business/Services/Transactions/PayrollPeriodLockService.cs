using PayTrakWeb.Business.Abstractions.Transactions;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class PayrollPeriodLockService : IPayrollPeriodLockService
{
    public Task<bool> IsLockedAsync(
        int payGroupId,
        DateTime wageFrom,
        DateTime wageTo)
    {
        return Task.FromResult(false);
    }
}
