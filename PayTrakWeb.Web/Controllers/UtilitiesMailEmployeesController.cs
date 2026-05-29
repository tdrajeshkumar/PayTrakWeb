using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Execution.Communication.Abstractions;
using PayTrakWeb.Business.Execution.Communication.Enums;
using PayTrakWeb.Business.Execution.Communication.Models;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Communication;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities/MailEmployees")]
public sealed class UtilitiesMailEmployeesController : Controller
{
    private readonly IEmployeeCommunicationWorkspaceService _workspaceService;
    private readonly IPayGroupService _payGroupService;

    public UtilitiesMailEmployeesController(
        IEmployeeCommunicationWorkspaceService workspaceService,
        IPayGroupService payGroupService)
    {
        _workspaceService = workspaceService;
        _payGroupService = payGroupService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        int payGroupId,
        int wageMonth = 0,
        int wageYear = 0,
        string? selectionMode = null,
        EmployeeCommunicationDocumentType documentType = EmployeeCommunicationDocumentType.Payslip,
        EmployeeCommunicationMessageMode messageMode = EmployeeCommunicationMessageMode.Common,
        string? subject = null,
        string? body = null,
        string[]? employeeCodes = null,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(payGroupId, wageMonth, wageYear, selectionMode, documentType, messageMode, subject, body, employeeCodes);
        var context = await _workspaceService.BuildContextAsync(request, cancellationToken).ConfigureAwait(false);
        var model = await BuildViewModelAsync(request, context).ConfigureAwait(false);
        ViewData["NavigationSection"] = "Utilities";
        ViewData["Title"] = model.Title;
        return View("~/Views/Communication/MailEmployees.cshtml", model);
    }

    [HttpPost("Package")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Package(
        int payGroupId,
        int wageMonth,
        int wageYear,
        string selectionMode,
        EmployeeCommunicationDocumentType documentType,
        EmployeeCommunicationMessageMode messageMode,
        string? subject,
        string? body,
        string[]? employeeCodes,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(payGroupId, wageMonth, wageYear, selectionMode, documentType, messageMode, subject, body, employeeCodes);
        var package = await _workspaceService.CreateDistributionPackageAsync(request, cancellationToken).ConfigureAwait(false);
        return File(package.Content, package.ContentType, package.FileName);
    }

    private EmployeeCommunicationWorkspaceRequest BuildRequest(
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? selectionMode,
        EmployeeCommunicationDocumentType documentType,
        EmployeeCommunicationMessageMode messageMode,
        string? subject,
        string? body,
        string[]? employeeCodes)
    {
        var effectiveMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var effectiveYear = wageYear == 0 ? DateTime.Today.Year : wageYear;

        return new EmployeeCommunicationWorkspaceRequest
        {
            PayGroupId = payGroupId > 0 ? payGroupId : null,
            WageMonth = effectiveMonth,
            WageYear = effectiveYear,
            SelectionMode = string.IsNullOrWhiteSpace(selectionMode) ? "Selection" : selectionMode.Trim(),
            DocumentType = documentType,
            MessageMode = messageMode,
            Subject = subject?.Trim() ?? string.Empty,
            Body = body?.Trim() ?? string.Empty,
            EmployeeCodes = employeeCodes ?? Array.Empty<string>(),
            OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
        };
    }

    private async Task<EmployeeCommunicationWorkspaceViewModel> BuildViewModelAsync(
        EmployeeCommunicationWorkspaceRequest request,
        EmployeeCommunicationWorkspaceContext context)
    {
        var selected = new HashSet<string>(request.EmployeeCodes, StringComparer.OrdinalIgnoreCase);
        return new EmployeeCommunicationWorkspaceViewModel
        {
            PayGroupId = request.PayGroupId ?? 0,
            WageMonth = request.WageMonth,
            WageYear = request.WageYear,
            SelectionMode = request.SelectionMode,
            DocumentType = request.DocumentType,
            MessageMode = request.MessageMode,
            Subject = string.IsNullOrWhiteSpace(request.Subject) ? $"{request.DocumentType} for {request.WageMonth:00}/{request.WageYear}" : request.Subject,
            Body = string.IsNullOrWhiteSpace(request.Body)
                ? $"Please find attached your {request.DocumentType} for the payroll period {request.WageMonth:00}/{request.WageYear}."
                : request.Body,
            SelectedEmployeeCodes = request.EmployeeCodes,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            Recipients = context.Recipients.Select(item => new EmployeeCommunicationRecipientViewModel
            {
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName,
                Email = item.Email,
                IsSelected = selected.Count == 0 || selected.Contains(item.EmployeeCode)
            }).ToList(),
            Execution = new EmployeeCommunicationExecutionViewModel
            {
                ExecutionKey = context.Definition.ExecutionKey,
                Renderer = context.Definition.Renderer,
                DistributionStrategy = context.Definition.DistributionStrategy,
                SessionScope = context.Definition.SessionScope.ToString(),
                ResolvedWageDateFrom = context.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? "Not resolved",
                ResolvedWageDateTo = context.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? "Not resolved"
            },
            StatusMessage = context.Recipients.Count == 0
                ? "No employees with valid email addresses are available for the selected pay group."
                : $"Recipients loaded: {context.Recipients.Count}"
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
}
