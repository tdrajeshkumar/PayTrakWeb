using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TransactionAuditBuilder : ITransactionAuditBuilder
{
    public List<TransactionAuditEntry> Build(
        TransactionSaveRequestDto request,
        string userName)
    {
        var moduleName = Enum.IsDefined(typeof(TransactionModuleType), request.ModuleType)
            ? ((TransactionModuleType)request.ModuleType).ToString()
            : request.ModuleType.ToString();

        var entries = new List<TransactionAuditEntry>();

        foreach (var row in request.Rows)
        {
            foreach (var cell in row.Cells)
            {
                var oldValue = TransactionValueNormalization.NormalizeComparableValue(cell.OriginalValue);
                var newValue = TransactionValueNormalization.NormalizeComparableValue(cell.CurrentValue);
                if (string.Equals(oldValue, newValue, StringComparison.Ordinal))
                {
                    continue;
                }

                entries.Add(new TransactionAuditEntry
                {
                    EmployeeCode = row.EmployeeCode,
                    PayGroupId = row.PayGroupId,
                    ColumnKey = cell.ColumnKey,
                    OldValue = TransactionValueNormalization.ToAuditValue(cell.OriginalValue),
                    NewValue = TransactionValueNormalization.ToAuditValue(cell.CurrentValue),
                    ChangedBy = userName,
                    ModuleName = moduleName
                });
            }
        }

        return entries;
    }
}
