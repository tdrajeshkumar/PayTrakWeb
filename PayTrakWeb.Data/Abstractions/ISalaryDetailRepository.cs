using System.Data;
using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface ISalaryDetailRepository
{
    Task<DataSet> GetLookupMastersAsync(int? payGroupId, CancellationToken cancellationToken = default);

    Task<DataTable> GetEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetComponentDefinitionsAsync(
        PayrollModeConfiguration mode,
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task<DataTable> GetSalaryDetailsAsync(
        PayrollModeConfiguration mode,
        int payGroupId,
        string employeeCodes,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task SaveEmployeesToProcessAsync(int payGroupId, IReadOnlyCollection<string> employeeCodes, CancellationToken cancellationToken = default);

    Task<DataTable> LoadEmployeesToProcessAsync(int payGroupId, CancellationToken cancellationToken = default);
}
