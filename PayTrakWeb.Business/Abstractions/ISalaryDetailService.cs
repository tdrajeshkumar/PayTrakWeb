using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.SalaryDetail;
using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Abstractions;

public interface ISalaryDetailService
{
    Task<SalaryDetailLookupDto> GetLookupMastersAsync(SalaryProcessingMode mode, int? payGroupId = null, CancellationToken cancellationToken = default);

    Task<SalaryDetailSearchResultDto> GetSearchContextAsync(SalaryProcessingMode mode, int payGroupId, CancellationToken cancellationToken = default);

    Task<SalaryDetailResultDto> GetSalaryDetailsAsync(SalaryDetailRequestDto request, CancellationToken cancellationToken = default);

    Task<OperationResultDto> SaveSalaryDetailsAsync(SalaryDetailSaveRequestDto request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SalaryDetailEmployeeDto>> GetSelectedEmployeesAsync(int payGroupId, SalaryProcessingMode mode, CancellationToken cancellationToken = default);

    Task<OperationResultDto> ClearSelectedEmployeesAsync(int payGroupId, SalaryProcessingMode mode, CancellationToken cancellationToken = default);
}
