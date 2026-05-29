using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions;

public interface IPaySheetHeaderSettingRepository
{
    Task<IReadOnlyList<PaySheetHeaderColumnRecord>> GetAvailableColumnsAsync();

    Task<IReadOnlyList<PaySheetHeaderSettingRecord>> GetCurrentSettingsAsync(int payGroupId);

    Task ReplaceAsync(int payGroupId, IReadOnlyList<PaySheetHeaderSettingRecord> settings, string createdBy);
}
