using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.SalaryDetail;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Common.Models;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.SalaryDetail;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class SalaryDetailController : Controller
{
    private readonly ISalaryDetailService _service;
    private readonly ILogger<SalaryDetailController> _logger;

    public SalaryDetailController(
        ISalaryDetailService service,
        ILogger<SalaryDetailController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("/Masters/SalaryDetail/FixedEarning")]
    public IActionResult FixedEarning(int payGroupId = 0, string? navigationSection = null)
        => Index(SalaryProcessingMode.FixedEarning, payGroupId, navigationSection);

    [HttpGet("/Masters/SalaryDetail/FixedDeduction")]
    public IActionResult FixedDeduction(int payGroupId = 0, string? navigationSection = null)
        => Index(SalaryProcessingMode.FixedDeduction, payGroupId, navigationSection);

    [HttpGet("/Masters/SalaryDetail/FixedOther")]
    public IActionResult FixedOther(int payGroupId = 0, string? navigationSection = null)
        => Index(SalaryProcessingMode.FixedOther, payGroupId, navigationSection);

    [HttpGet]
    public IActionResult Index(SalaryProcessingMode mode, int payGroupId = 0, string? navigationSection = null)
    {
        var resolvedSection = string.Equals(navigationSection, "Utilities", StringComparison.OrdinalIgnoreCase)
            ? "Utilities"
            : mode.ToAreaName();
        var model = new SalaryDetailViewModel
        {
            Mode = mode,
            Title = mode.ToDisplayName(),
            Section = resolvedSection,
            InitialPayGroupId = payGroupId,
            NavigationSection = resolvedSection
        };

        ViewData["Title"] = model.Title;
        if (string.Equals(resolvedSection, "Utilities", StringComparison.OrdinalIgnoreCase))
        {
            ViewData["NavigationSection"] = "Utilities";
        }
        return View("Index", model);
    }

    [HttpGet]
    public async Task<IActionResult> GetLookupMasters(SalaryProcessingMode mode, int? payGroupId, CancellationToken cancellationToken)
    {
        return await ExecuteLookupAsync(mode, payGroupId, cancellationToken);
    }

    [HttpGet]
    public async Task<IActionResult> Search(SalaryProcessingMode mode, int payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetSearchContextAsync(mode, payGroupId, cancellationToken);
            return Json(new OperationResultDto<SalaryDetailSearchResultDto>
            {
                Success = true,
                Message = "Pay group details, employees, and component definitions loaded successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Salary detail lookup validation failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            return BadRequest(new OperationResultDto<SalaryDetailSearchResultDto>
            {
                Success = false,
                Message = ex.Message,
                Data = new SalaryDetailSearchResultDto()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail lookup failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            return StatusCode(500, new OperationResultDto<SalaryDetailSearchResultDto>
            {
                Success = false,
                Message = "Unable to load pay group details.",
                Data = new SalaryDetailSearchResultDto()
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retrieve([FromBody] SalaryDetailRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetSalaryDetailsAsync(request, cancellationToken);
            return Json(new OperationResultDto<SalaryDetailResultDto>
            {
                Success = true,
                Message = "Salary details loaded successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Salary detail retrieve validation failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            return BadRequest(new OperationResultDto<SalaryDetailResultDto>
            {
                Success = false,
                Message = ex.Message,
                Data = new SalaryDetailResultDto()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail retrieve failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            return StatusCode(500, new OperationResultDto<SalaryDetailResultDto>
            {
                Success = false,
                Message = "Unable to load salary details.",
                Data = new SalaryDetailResultDto()
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] SalaryDetailSaveRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.SaveSalaryDetailsAsync(request, cancellationToken);
            return Json(result);
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Salary detail save validation failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail save failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to save selected employees."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetSelectedEmployees(int payGroupId, SalaryProcessingMode mode, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetSelectedEmployeesAsync(payGroupId, mode, cancellationToken);
            return Json(new OperationResultDto<IReadOnlyList<SalaryDetailEmployeeDto>>
            {
                Success = true,
                Message = "Saved employee selections loaded successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Salary detail saved employee validation failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            return BadRequest(new OperationResultDto<IReadOnlyList<SalaryDetailEmployeeDto>>
            {
                Success = false,
                Message = ex.Message,
                Data = []
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail saved employee load failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            return StatusCode(500, new OperationResultDto<IReadOnlyList<SalaryDetailEmployeeDto>>
            {
                Success = false,
                Message = "Unable to load saved employee selections.",
                Data = []
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearSelection([FromBody] SalaryDetailClearSelectionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.ClearSelectedEmployeesAsync(request.PayGroupId, request.Mode, cancellationToken);
            return Json(result);
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Salary detail clear validation failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail clear failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to clear selected employees."
            });
        }
    }

    private async Task<IActionResult> ExecuteLookupAsync(SalaryProcessingMode mode, int? payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupMastersAsync(mode, payGroupId, cancellationToken);
            return Json(new OperationResultDto<SalaryDetailLookupDto>
            {
                Success = true,
                Message = payGroupId.HasValue
                    ? "Pay group details loaded successfully."
                    : "Lookup masters loaded successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Salary detail lookup validation failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            return BadRequest(new OperationResultDto<SalaryDetailLookupDto>
            {
                Success = false,
                Message = ex.Message,
                Data = new SalaryDetailLookupDto { Mode = mode }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail lookup failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            return StatusCode(500, new OperationResultDto<SalaryDetailLookupDto>
            {
                Success = false,
                Message = "Unable to load salary detail lookup data.",
                Data = new SalaryDetailLookupDto { Mode = mode }
            });
        }
    }
}

public sealed class SalaryDetailClearSelectionRequest
{
    public int PayGroupId { get; set; }

    public SalaryProcessingMode Mode { get; set; }
}
