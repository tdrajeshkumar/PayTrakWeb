using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Abstractions;

public interface IPayrollModeResolver
{
    PayrollModeConfiguration Resolve(SalaryProcessingMode mode);
}
