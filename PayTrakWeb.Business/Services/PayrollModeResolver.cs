using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Services;

public sealed class PayrollModeResolver : IPayrollModeResolver
{
    private readonly IReadOnlyDictionary<SalaryProcessingMode, PayrollModeConfiguration> _configurations;

    public PayrollModeResolver(IEnumerable<PayrollModeConfiguration> configurations)
    {
        _configurations = configurations.ToDictionary(config => config.Mode);
    }

    public PayrollModeConfiguration Resolve(SalaryProcessingMode mode)
    {
        if (_configurations.TryGetValue(mode, out var configuration))
        {
            return configuration;
        }

        throw new AppException($"Salary processing mode '{mode}' is not configured.");
    }
}
