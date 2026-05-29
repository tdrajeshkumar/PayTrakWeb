using PayTrakWeb.Business.Imports.PairedImports.Abstractions;
using PayTrakWeb.Business.Imports.PairedImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Transactions.Declarations.Contracts;
using PayTrakWeb.Business.Transactions.Declarations.Models;

namespace PayTrakWeb.Business.Imports.PairedImports.Services;

public sealed class RentDeclarationImportCommitStrategy : IPairedImportCommitStrategy
{
    private readonly IDeclarationEntryService _service;

    public RentDeclarationImportCommitStrategy(IDeclarationEntryService service)
    {
        _service = service;
    }

    public string ImportType => ImportTypes.RentDeclaration;

    public async Task<int> CommitAsync(ImportSession session, IReadOnlyList<PairedImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        var payGroupId = session.PayGroupId ?? 0;
        var year = session.WageDateFrom?.Year ?? 0;
        var committed = 0;
        foreach (var row in rows.Where(PairedImportWorkflowService.IsValidRow))
        {
            var current = await _service.GetRentReceiptAsync(payGroupId, row.EmployeeCode, year, cancellationToken).ConfigureAwait(false);
            await _service.SaveRentReceiptAsync(new RentReceipt
            {
                PayGroupId = payGroupId,
                EmployeeCode = row.EmployeeCode,
                FinancialYear = year,
                Declared = BuildMonthMap(row.Fields),
                Proof = current.Proof
            }, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }

    private static Dictionary<string, decimal> BuildMonthMap(IReadOnlyDictionary<string, string> fields)
    {
        return PairedImportFieldSets.RentMonthHeaders.ToDictionary(month => month, month => decimal.TryParse(fields.GetValueOrDefault(month), out var value) ? value : 0m, StringComparer.OrdinalIgnoreCase);
    }
}
