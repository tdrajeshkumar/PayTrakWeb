using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Transactions.Tax.Contracts;
using PayTrakWeb.Business.Transactions.Tax.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Tax;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("TaxEntry")]
public sealed class TaxEntryController : Controller
{
    private readonly ITaxWorkspaceService _service;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<TaxEntryController> _logger;

    public TaxEntryController(
        ITaxWorkspaceService service,
        IPayGroupService payGroupService,
        ILogger<TaxEntryController> logger)
    {
        _service = service;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int payGroupId, string? employeeCode, int? financialYear, CancellationToken cancellationToken)
    {
        var model = await BuildModelAsync(payGroupId, employeeCode, financialYear, cancellationToken).ConfigureAwait(false);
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
            return BadRequest(new { success = false, message = ex.Message, data = Array.Empty<TaxWorkspaceEmployeeViewModel>() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax entry employee load failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new { success = false, message = "Unable to load employees.", data = Array.Empty<TaxWorkspaceEmployeeViewModel>() });
        }
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(TaxEntrySaveViewModel request, CancellationToken cancellationToken)
    {
        var model = await BuildModelShellAsync(request.PayGroupId, request.EmployeeCode, request.FinancialYear).ConfigureAwait(false);

        try
        {
            await _service.SaveTaxEntryAsync(new TaxEntrySaveRequest
            {
                PayGroupId = request.PayGroupId,
                EmployeeCode = request.EmployeeCode,
                FinancialYear = request.FinancialYear,
                TdsLocation = request.TdsLocation,
                Components = request.Components.Select(component => new TaxEntryComponentValue
                {
                    ColumnKey = component.ColumnKey,
                    ComponentName = component.ComponentName,
                    DisplayOrder = component.DisplayOrder,
                    DeclaredAmount = component.DeclaredAmount,
                    ProofAmount = component.ProofAmount
                }).ToList()
            }, cancellationToken).ConfigureAwait(false);

            model = await BuildModelAsync(request.PayGroupId, request.EmployeeCode, request.FinancialYear, cancellationToken).ConfigureAwait(false);
            model.StatusMessage = "Tax entry saved successfully.";
        }
        catch (AppException ex)
        {
            model.EmployeeCode = request.EmployeeCode.Trim();
            model.FinancialYear = request.FinancialYear;
            model.TdsLocation = request.TdsLocation.Trim();
            model.Components = request.Components.OrderBy(component => component.DisplayOrder).ToList();
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax entry save failed for {EmployeeCode}", request.EmployeeCode);
            model.EmployeeCode = request.EmployeeCode.Trim();
            model.FinancialYear = request.FinancialYear;
            model.TdsLocation = request.TdsLocation.Trim();
            model.Components = request.Components.OrderBy(component => component.DisplayOrder).ToList();
            model.ErrorMessage = "Unable to save tax entry.";
        }

        ViewData["Title"] = model.Title;
        return View("Index", model);
    }

    private async Task<TaxEntryWorkspaceViewModel> BuildModelAsync(
        int payGroupId,
        string? employeeCode,
        int? financialYear,
        CancellationToken cancellationToken)
    {
        var effectiveFinancialYear = financialYear.GetValueOrDefault(DateTime.Today.Month >= 4 ? DateTime.Today.Year : DateTime.Today.Year - 1);
        var model = await BuildModelShellAsync(payGroupId, employeeCode, effectiveFinancialYear).ConfigureAwait(false);
        if (payGroupId <= 0 || string.IsNullOrWhiteSpace(employeeCode))
        {
            return model;
        }

        try
        {
            var workspace = await _service.GetTaxEntryAsync(payGroupId, employeeCode, effectiveFinancialYear, cancellationToken).ConfigureAwait(false);
            model.EmployeeName = workspace.EmployeeName;
            model.TdsLocation = workspace.TdsLocation;
            model.Components = workspace.Components.Select(Map).ToList();
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }

        return model;
    }

    private async Task<TaxEntryWorkspaceViewModel> BuildModelShellAsync(int payGroupId, string? employeeCode, int financialYear)
    {
        var tdsLocations = await _service.GetTdsLocationsAsync().ConfigureAwait(false);
        return new TaxEntryWorkspaceViewModel
        {
            PayGroupId = payGroupId,
            EmployeeCode = employeeCode?.Trim() ?? string.Empty,
            FinancialYear = financialYear,
            FinancialYears = BuildFinancialYears(financialYear),
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            TdsLocations = tdsLocations.Select(location => new TaxTdsLocationViewModel
            {
                Id = location.Id,
                Name = location.Name,
                ShortName = location.ShortName
            }).ToList()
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

    private static IReadOnlyList<int> BuildFinancialYears(int selectedFinancialYear)
    {
        var start = Math.Max(2020, selectedFinancialYear - 3);
        return Enumerable.Range(start, 7).ToList();
    }

    private static TaxWorkspaceEmployeeViewModel MapEmployee(TaxWorkspaceEmployee employee)
    {
        return new TaxWorkspaceEmployeeViewModel
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName
        };
    }

    private static TaxEntryComponentValueViewModel Map(TaxEntryComponentValue component)
    {
        return new TaxEntryComponentValueViewModel
        {
            ColumnKey = component.ColumnKey,
            ComponentName = component.ComponentName,
            DisplayOrder = component.DisplayOrder,
            DeclaredAmount = component.DeclaredAmount,
            ProofAmount = component.ProofAmount
        };
    }
}
