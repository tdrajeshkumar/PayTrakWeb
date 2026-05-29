using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions.Utilities;

public interface IUtilitiesPaySheetReportRepository
{
    Task<PaySheetReportDataRecord> ExecuteReportAsync(
        string storedProcedure,
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaySheetLocationRecord>> GetPtLocationsAsync(
        CancellationToken cancellationToken = default);
}
