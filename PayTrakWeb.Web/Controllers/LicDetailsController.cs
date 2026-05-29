using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Transactions.Declarations.Contracts;
using PayTrakWeb.Business.Transactions.Declarations.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Declarations;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("LicDetails")]
public sealed class LicDetailsController : Controller
{
    private readonly IDeclarationEntryService _service;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<LicDetailsController> _logger;

    public LicDetailsController(
        IDeclarationEntryService service,
        IPayGroupService payGroupService,
        ILogger<LicDetailsController> logger)
    {
        _service = service;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int payGroupId, string? employeeCode, CancellationToken cancellationToken)
    {
        var model = await BuildModelAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpGet("Employees")]
    public async Task<IActionResult> Employees(int payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var employees = await _service.GetEmployeesAsync(payGroupId, cancellationToken).ConfigureAwait(false);
            return Json(new { success = true, data = employees.Select(MapEmployee).ToList() });
        }
        catch (AppException ex)
        {
            return BadRequest(new { success = false, message = ex.Message, data = Array.Empty<DeclarationEmployeeViewModel>() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LIC employee load failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new { success = false, message = "Unable to load employees.", data = Array.Empty<DeclarationEmployeeViewModel>() });
        }
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(LicDetailsSaveViewModel request, CancellationToken cancellationToken)
    {
        var model = await BuildModelShellAsync(request.PayGroupId, request.EmployeeCode).ConfigureAwait(false);

        try
        {
            await _service.SaveLicDetailsAsync(new LicDetailsSaveRequest
            {
                PayGroupId = request.PayGroupId,
                EmployeeCode = request.EmployeeCode,
                Rows = request.Rows.Select(item => new LicDetail
                {
                    Id = item.Id,
                    PolicyNumber = item.PolicyNumber,
                    CommencementDate = item.CommencementDate,
                    MaturityDate = item.MaturityDate,
                    PremiumAmount = item.PremiumAmount,
                    SumAssuredValue = item.SumAssuredValue,
                    Monthly = item.Monthly,
                    Quarterly = item.Quarterly,
                    HalfYearly = item.HalfYearly,
                    Yearly = item.Yearly
                }).ToList()
            }, cancellationToken).ConfigureAwait(false);

            model = await BuildModelAsync(request.PayGroupId, request.EmployeeCode, cancellationToken).ConfigureAwait(false);
            model.StatusMessage = "LIC details saved successfully.";
        }
        catch (AppException ex)
        {
            model.Rows = request.Rows;
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LIC details save failed for {EmployeeCode}", request.EmployeeCode);
            model.Rows = request.Rows;
            model.ErrorMessage = "Unable to save LIC details.";
        }

        ViewData["Title"] = model.Title;
        return View("Index", model);
    }

    private async Task<LicDetailsWorkspaceViewModel> BuildModelAsync(int payGroupId, string? employeeCode, CancellationToken cancellationToken)
    {
        var model = await BuildModelShellAsync(payGroupId, employeeCode).ConfigureAwait(false);
        if (payGroupId <= 0 || string.IsNullOrWhiteSpace(employeeCode))
        {
            return model;
        }

        try
        {
            var employee = await _service.ValidateEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
            model.EmployeeName = employee.EmployeeName;
            model.Rows = (await _service.GetLicDetailsAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false))
                .Select(Map)
                .ToList();
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }

        return model;
    }

    private async Task<LicDetailsWorkspaceViewModel> BuildModelShellAsync(int payGroupId, string? employeeCode)
    {
        return new LicDetailsWorkspaceViewModel
        {
            PayGroupId = payGroupId,
            EmployeeCode = employeeCode?.Trim() ?? string.Empty,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };
    }

    private async Task<IReadOnlyList<TransactionPayGroupOptionViewModel>> LoadPayGroupsAsync()
    {
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        return payGroups.Select(item => new TransactionPayGroupOptionViewModel
        {
            Id = item.Id,
            Name = item.ShortName,
            ShortName = item.ShortName
        }).ToList();
    }

    private static DeclarationEmployeeViewModel MapEmployee(DeclarationEmployee employee)
    {
        return new DeclarationEmployeeViewModel
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName
        };
    }

    private static LicDetailRowViewModel Map(LicDetail detail)
    {
        return new LicDetailRowViewModel
        {
            Id = detail.Id,
            PolicyNumber = detail.PolicyNumber,
            CommencementDate = detail.CommencementDate,
            MaturityDate = detail.MaturityDate,
            PremiumAmount = detail.PremiumAmount,
            SumAssuredValue = detail.SumAssuredValue,
            Monthly = detail.Monthly,
            Quarterly = detail.Quarterly,
            HalfYearly = detail.HalfYearly,
            Yearly = detail.Yearly,
            IsProcessed = detail.IsProcessed
        };
    }
}
