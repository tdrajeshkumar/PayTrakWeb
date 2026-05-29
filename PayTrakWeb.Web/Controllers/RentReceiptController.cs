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
[Route("RentReceipt")]
public sealed class RentReceiptController : Controller
{
    private readonly IDeclarationEntryService _service;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<RentReceiptController> _logger;

    public RentReceiptController(
        IDeclarationEntryService service,
        IPayGroupService payGroupService,
        ILogger<RentReceiptController> logger)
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
            return Json(new { success = true, data = employees.Select(item => new DeclarationEmployeeViewModel { Id = item.Id, EmployeeCode = item.EmployeeCode, EmployeeName = item.EmployeeName }).ToList() });
        }
        catch (AppException ex)
        {
            return BadRequest(new { success = false, message = ex.Message, data = Array.Empty<DeclarationEmployeeViewModel>() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rent receipt employee load failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new { success = false, message = "Unable to load employees.", data = Array.Empty<DeclarationEmployeeViewModel>() });
        }
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(RentReceiptSaveViewModel request, CancellationToken cancellationToken)
    {
        var model = await BuildModelShellAsync(request.PayGroupId, request.EmployeeCode, request.FinancialYear).ConfigureAwait(false);
        model.Declared = request.Declared;
        model.Proof = request.Proof;

        try
        {
            await _service.SaveRentReceiptAsync(new RentReceipt
            {
                PayGroupId = request.PayGroupId,
                EmployeeCode = request.EmployeeCode,
                FinancialYear = request.FinancialYear,
                Declared = request.Declared,
                Proof = request.Proof
            }, cancellationToken).ConfigureAwait(false);

            model = await BuildModelAsync(request.PayGroupId, request.EmployeeCode, request.FinancialYear, cancellationToken).ConfigureAwait(false);
            model.StatusMessage = "Rent receipt details saved successfully.";
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rent receipt save failed for {EmployeeCode}", request.EmployeeCode);
            model.ErrorMessage = "Unable to save rent receipt details.";
        }

        ViewData["Title"] = model.Title;
        return View("Index", model);
    }

    private async Task<RentReceiptWorkspaceViewModel> BuildModelAsync(int payGroupId, string? employeeCode, int? financialYear, CancellationToken cancellationToken)
    {
        var model = await BuildModelShellAsync(payGroupId, employeeCode, financialYear).ConfigureAwait(false);
        if (payGroupId <= 0 || string.IsNullOrWhiteSpace(employeeCode))
        {
            return model;
        }

        try
        {
            var receipt = await _service.GetRentReceiptAsync(payGroupId, employeeCode, model.FinancialYear, cancellationToken).ConfigureAwait(false);
            model.EmployeeName = receipt.EmployeeName;
            model.Declared = receipt.Declared;
            model.Proof = receipt.Proof;
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }

        return model;
    }

    private async Task<RentReceiptWorkspaceViewModel> BuildModelShellAsync(int payGroupId, string? employeeCode, int? financialYear)
    {
        var year = financialYear ?? (DateTime.Today.Month >= 4 ? DateTime.Today.Year : DateTime.Today.Year - 1);
        return new RentReceiptWorkspaceViewModel
        {
            PayGroupId = payGroupId,
            EmployeeCode = employeeCode?.Trim() ?? string.Empty,
            FinancialYear = year,
            FinancialYears = Enumerable.Range(DateTime.Today.Year - 8, 12).OrderByDescending(item => item).ToList(),
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            Declared = EmptyMonths(),
            Proof = EmptyMonths()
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

    private static Dictionary<string, decimal> EmptyMonths()
    {
        return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["APR"] = 0, ["MAY"] = 0, ["JUN"] = 0, ["JUL"] = 0, ["AUG"] = 0, ["SEP"] = 0,
            ["OCT"] = 0, ["NOV"] = 0, ["DEC"] = 0, ["JAN"] = 0, ["FEB"] = 0, ["MAR"] = 0
        };
    }
}
