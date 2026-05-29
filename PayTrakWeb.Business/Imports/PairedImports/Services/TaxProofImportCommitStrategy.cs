using PayTrakWeb.Business.Imports.PairedImports.Abstractions;
using PayTrakWeb.Business.Imports.PairedImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Transactions.Tax.Contracts;
using PayTrakWeb.Business.Transactions.Tax.Models;

namespace PayTrakWeb.Business.Imports.PairedImports.Services;

public sealed class TaxProofImportCommitStrategy : IPairedImportCommitStrategy
{
    private readonly ITaxWorkspaceService _service;

    public TaxProofImportCommitStrategy(ITaxWorkspaceService service)
    {
        _service = service;
    }

    public string ImportType => ImportTypes.TaxProof;

    public async Task<int> CommitAsync(ImportSession session, IReadOnlyList<PairedImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        var payGroupId = session.PayGroupId ?? 0;
        var year = session.WageDateFrom?.Year ?? 0;
        var committed = 0;
        foreach (var row in rows.Where(PairedImportWorkflowService.IsValidRow))
        {
            var current = await _service.GetTaxEntryAsync(payGroupId, row.EmployeeCode, year, cancellationToken).ConfigureAwait(false);
            var components = current.Components.Select(component => new TaxEntryComponentValue
            {
                ColumnKey = component.ColumnKey,
                ComponentName = component.ComponentName,
                DisplayOrder = component.DisplayOrder,
                DeclaredAmount = component.DeclaredAmount,
                ProofAmount = decimal.TryParse(row.Fields.GetValueOrDefault(component.ColumnKey), out var proof) ? proof : component.ProofAmount
            }).ToList();

            await _service.SaveTaxEntryAsync(new TaxEntrySaveRequest
            {
                PayGroupId = payGroupId,
                EmployeeCode = row.EmployeeCode,
                FinancialYear = year,
                TdsLocation = row.Fields.GetValueOrDefault("TDSLocation", current.TdsLocation) ?? current.TdsLocation,
                Components = components
            }, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
