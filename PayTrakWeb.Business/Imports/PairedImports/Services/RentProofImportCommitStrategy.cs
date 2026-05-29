using PayTrakWeb.Business.Imports.PairedImports.Abstractions;
using PayTrakWeb.Business.Imports.PairedImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Transactions.Declarations.Contracts;
using PayTrakWeb.Business.Transactions.Declarations.Models;

namespace PayTrakWeb.Business.Imports.PairedImports.Services;

public sealed class RentProofImportCommitStrategy : IPairedImportCommitStrategy
{
    private readonly IDeclarationEntryService _service;

    public RentProofImportCommitStrategy(IDeclarationEntryService service)
    {
        _service = service;
    }

    public string ImportType => ImportTypes.RentProof;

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
                Declared = current.Declared,
                Proof = BuildMonthMap(row.Fields)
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
