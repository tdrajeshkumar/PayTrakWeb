using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Imports.Services.Validation;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentImportValidationContextFactory
{
    private static readonly IReadOnlyList<string> AllowedHeaders =
    [
        "EmployeeCode",
        "EmployeeName",
        "ComponentCode",
        "Amount",
        "Remarks"
    ];

    private readonly IImportDefinitionRegistry _definitionRegistry;
    private readonly IAdjustmentComponentMetadataProvider _metadataProvider;
    private readonly IAdjustmentComponentRepository _componentRepository;
    private readonly IAdjustmentImportReferenceRepository _referenceRepository;

    public AdjustmentImportValidationContextFactory(
        IImportDefinitionRegistry definitionRegistry,
        IAdjustmentComponentMetadataProvider metadataProvider,
        IAdjustmentComponentRepository componentRepository,
        IAdjustmentImportReferenceRepository referenceRepository)
    {
        _definitionRegistry = definitionRegistry;
        _metadataProvider = metadataProvider;
        _componentRepository = componentRepository;
        _referenceRepository = referenceRepository;
    }

    public async Task<ImportValidationContext> BuildAsync(
        ImportSession session,
        ImportWorkbookResult workbook,
        CancellationToken cancellationToken = default)
    {
        if (!session.PayGroupId.HasValue || !session.WageDateFrom.HasValue)
        {
            throw new AppException("Adjustment import session is missing pay group or wage period details.");
        }

        var adjustmentContext = new AdjustmentImportContext
        {
            SessionId = session.SessionId,
            PayGroupId = session.PayGroupId.Value,
            WageMonth = session.WageDateFrom.Value.Month,
            WageYear = session.WageDateFrom.Value.Year,
            ImportType = AdjustmentImportTypeMapper.FromImportType(session.ImportType),
            UserName = session.UploadedBy
        };

        var definition = _definitionRegistry.Get(session.ImportType);
        var allowedComponents = await _metadataProvider.GetComponentsAsync(adjustmentContext, cancellationToken).ConfigureAwait(false);
        var componentCatalog = await _componentRepository.GetComponentCatalogAsync(
                AdjustmentImportTypeMapper.ToComponentTypeId(adjustmentContext.ImportType),
                cancellationToken)
            .ConfigureAwait(false);
        var employeeLookup = await _referenceRepository.GetEmployeeLookupAsync(session.PayGroupId.Value, cancellationToken).ConfigureAwait(false);

        var workbookEmployeeCodes = workbook.Rows
            .Select(AdjustmentImportValidationRowHelper.GetEmployeeCode)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var existingEmployeeCodes = workbookEmployeeCodes
            .Where(code => employeeLookup.ContainsKey(code))
            .ToList();
        var workbookComponentCodes = workbook.Rows
            .Select(AdjustmentImportValidationRowHelper.GetComponentCode)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var existingAdjustments = await _referenceRepository.GetExistingAdjustmentsAsync(
                adjustmentContext.WageMonth,
                adjustmentContext.WageYear,
                existingEmployeeCodes,
                workbookComponentCodes,
                cancellationToken)
            .ConfigureAwait(false);

        return new ImportValidationContext
        {
            Session = session,
            Definition = definition,
            Workbook = workbook,
            AllowedHeaders = AllowedHeaders,
            EmployeeCodes = employeeLookup.Keys.ToList(),
            ComponentCodes = allowedComponents.Select(item => item.ComponentCode).ToList(),
            AdjustmentContext = adjustmentContext,
            AdjustmentComponentCatalog = componentCatalog,
            AdjustmentAllowedComponents = allowedComponents.ToDictionary(item => item.ComponentCode, item => item, StringComparer.OrdinalIgnoreCase),
            EmployeeLookup = employeeLookup,
            ExistingAdjustmentAmounts = existingAdjustments.ToDictionary(
                item => AdjustmentImportValidationRowHelper.CreateRowKey(item.EmployeeCode, item.ComponentCode),
                item => item.Amount,
                StringComparer.OrdinalIgnoreCase)
        };
    }
}
