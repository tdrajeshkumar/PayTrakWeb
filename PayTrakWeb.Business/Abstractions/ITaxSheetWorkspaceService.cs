using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface ITaxSheetWorkspaceService
{
    Task<IReadOnlyList<TaxFilterOptionDto>> GetFilterOptionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaxFilterValueDto>> GetFilterValuesAsync(string? filterKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaxWorkspaceEmployeeDto>> LoadEmployeesAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default);

    Task<TaxRegisterResultDto> LoadTaxRegisterAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default);

    Task<TaxSheetPreviewDto> LoadTaxSheetPreviewAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default);

    Task<TaxSheetGeneratedFileDto> ExportTaxRegisterAsync(
        TaxWorkspaceRequest request,
        string payGroupName,
        CancellationToken cancellationToken = default);

    Task<TaxSheetGeneratedFileDto> ExportTaxSheetAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default);
}

public interface ITaxSheetMetadataProvider
{
    Task<IReadOnlyList<TaxHeaderMetadataDto>> GetMetadataAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default);
}

public interface ITaxSheetSectionBuilder
{
    IReadOnlyList<TaxSheetSectionDto> BuildSections(
        IReadOnlyList<TaxHeaderMetadataDto> metadata,
        TaxSheetPreviewDto preview);
}
