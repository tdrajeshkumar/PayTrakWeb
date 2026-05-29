using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions;

public interface ITaxSheetHeaderSettingRepository
{
    Task<IReadOnlyList<TaxSheetHeaderSettingRecord>> GetWorkspaceRowsAsync();

    Task<string> GetWorkspaceVersionAsync();

    Task ReplaceAsync(
        IReadOnlyList<TaxSheetHeaderSettingRecord> rows,
        string createdBy);
}
