using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Processing.Contracts;
using PayTrakWeb.Business.Processing.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Processing;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Processing")]
public sealed class ProcessingController : Controller
{
    private readonly IPayGroupService _payGroupService;
    private readonly IOperationalContextService _operationalContextService;
    private readonly IPayrollProcessingWorkspaceService _workspaceService;
    private readonly IPayrollProcessingOrchestrator _orchestrator;
    private readonly ILogger<ProcessingController> _logger;

    public ProcessingController(
        IPayGroupService payGroupService,
        IOperationalContextService operationalContextService,
        IPayrollProcessingWorkspaceService workspaceService,
        IPayrollProcessingOrchestrator orchestrator,
        ILogger<ProcessingController> logger)
    {
        _payGroupService = payGroupService;
        _operationalContextService = operationalContextService;
        _workspaceService = workspaceService;
        _orchestrator = orchestrator;
        _logger = logger;
    }

    [HttpGet("Process")]
    public async Task<IActionResult> Process(CancellationToken cancellationToken)
    {
        var payGroups = await LoadPayGroupsAsync().ConfigureAwait(false);
        var model = new PayrollProcessWorkspaceViewModel
        {
            PayGroups = payGroups
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpGet("GetPayGroup")]
    public async Task<IActionResult> GetPayGroup(int payGroupId)
    {
        try
        {
            var result = await _operationalContextService.ResolveAsync(new OperationalContextRequest
            {
                WorkspaceName = "Processing",
                PayGroupId = payGroupId,
                ExecutionMode = OperationalExecutionMode.View
            }).ConfigureAwait(false);

            if (result.PayGroup is null)
            {
                return NotFound(new OperationResultDto<TransactionPayGroupDetailViewModel>
                {
                    Success = false,
                    Message = "Pay group not found."
                });
            }

            return Json(new OperationResultDto<TransactionPayGroupDetailViewModel>
            {
                Success = true,
                Message = "Pay group details loaded successfully.",
                Data = MapPayGroupDetail(result)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing pay group lookup failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new OperationResultDto<TransactionPayGroupDetailViewModel>
            {
                Success = false,
                Message = "Unable to load pay group details."
            });
        }
    }

    [HttpGet("GetOperationalState")]
    public async Task<IActionResult> GetOperationalState(int payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var state = await _workspaceService.GetOperationalStateAsync(payGroupId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<PayrollProcessOperationalStateViewModel>
            {
                Success = true,
                Message = "Payroll process readiness loaded successfully.",
                Data = Map(state)
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto<PayrollProcessOperationalStateViewModel>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing readiness lookup failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new OperationResultDto<PayrollProcessOperationalStateViewModel>
            {
                Success = false,
                Message = "Unable to load payroll processing readiness."
            });
        }
    }

    [HttpGet("GetEmployees")]
    public async Task<IActionResult> GetEmployees(int payGroupId, string? searchText, CancellationToken cancellationToken)
    {
        try
        {
            var employees = await _workspaceService.GetEmployeesAsync(payGroupId, searchText, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = true,
                Message = "Employees loaded successfully.",
                Data = employees.Select(MapEmployee).ToList()
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = ex.Message,
                Data = []
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing employee lookup failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = "Unable to load employees.",
                Data = []
            });
        }
    }

    [HttpPost("SaveSelection")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSelection([FromBody] PayrollProcessSelectionRequestViewModel request, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = "Payroll process selection payload is required."
            });
        }

        try
        {
            await _workspaceService.SaveSelectedEmployeesAsync(request.PayGroupId, request.EmployeeCodes, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto
            {
                Success = true,
                Message = $"{request.EmployeeCodes.Count} employee selection(s) saved successfully."
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing employee selection save failed for pay group {PayGroupId}", request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to save employee selection."
            });
        }
    }

    [HttpPost("LoadSelection")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoadSelection([FromBody] PayrollProcessSelectionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var employees = await _workspaceService.LoadSelectedEmployeesAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = true,
                Message = "Saved employee selections loaded successfully.",
                Data = employees.Select(MapEmployee).ToList()
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = ex.Message,
                Data = []
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing employee selection load failed for pay group {PayGroupId}", request.PayGroupId);
            return StatusCode(500, new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = "Unable to load saved employee selections.",
                Data = []
            });
        }
    }

    [HttpPost("ClearSelection")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearSelection([FromBody] PayrollProcessSelectionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            await _workspaceService.ClearSelectedEmployeesAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto
            {
                Success = true,
                Message = "Selected employees cleared successfully."
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing employee selection clear failed for pay group {PayGroupId}", request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to clear selected employees."
            });
        }
    }

    [HttpPost("Start")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start([FromBody] PayrollProcessStartRequestViewModel request)
    {
        if (request?.Targets is null)
        {
            return BadRequest(new OperationResultDto<Guid>
            {
                Success = false,
                Message = "Payroll processing payload is required."
            });
        }

        try
        {
            var payGroupLookup = (await _payGroupService.GetAllAsync().ConfigureAwait(false))
                .ToDictionary(item => item.Id, item => item.ShortName);

            var targets = request.Targets
                .Where(item => item.PayGroupId > 0)
                .Select(item => new PayrollProcessTargetRequest
                {
                    PayGroupId = item.PayGroupId,
                    PayGroupName = payGroupLookup.TryGetValue(item.PayGroupId, out var shortName)
                        ? shortName
                        : (item.PayGroupName ?? string.Empty)
                })
                .GroupBy(item => item.PayGroupId)
                .Select(group => group.First())
                .ToList();

            if (targets.Count == 0)
            {
                return BadRequest(new OperationResultDto<Guid>
                {
                    Success = false,
                    Message = "Select at least one pay group to process."
                });
            }

            foreach (var target in targets)
            {
                var readiness = await _workspaceService.GetLaunchReadinessAsync(target.PayGroupId).ConfigureAwait(false);
                if (!readiness.CanLaunch)
                {
                    return BadRequest(new OperationResultDto<Guid>
                    {
                        Success = false,
                        Message = readiness.BlockingReason
                    });
                }
            }

            var jobId = await _orchestrator.StartAsync(new PayrollProcessStartRequest
            {
                UserName = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                Targets = targets
            }).ConfigureAwait(false);

            return Json(new OperationResultDto<Guid>
            {
                Success = true,
                Message = "Payroll processing started successfully.",
                Data = jobId
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto<Guid>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing start failed.");
            return StatusCode(500, new OperationResultDto<Guid>
            {
                Success = false,
                Message = "Unable to start payroll processing."
            });
        }
    }

    [HttpGet("JobStatus")]
    public IActionResult JobStatus(Guid jobId)
    {
        var snapshot = _orchestrator.GetSnapshot(jobId);
        if (snapshot is null)
        {
            return NotFound(new OperationResultDto<PayrollProcessJobViewModel>
            {
                Success = false,
                Message = "Payroll processing job was not found."
            });
        }

        return Json(new OperationResultDto<PayrollProcessJobViewModel>
        {
            Success = true,
            Message = "Payroll processing job loaded successfully.",
            Data = Map(snapshot)
        });
    }

    [HttpGet("ConfirmProcess")]
    public IActionResult ConfirmProcess() => RedirectToAction("Index", "ConfirmProcess");

    [HttpGet("RevokeProcess")]
    public IActionResult RevokeProcess() => RedirectToAction("Index", "RevokeProcess");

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

    private static TransactionEmployeeViewModel MapEmployee(PayrollProcessEmployee employee)
    {
        return new TransactionEmployeeViewModel
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName,
            IsSelected = employee.IsSelected
        };
    }

    private static PayrollProcessOperationalStateViewModel Map(PayrollOperationalState state)
    {
        return new PayrollProcessOperationalStateViewModel
        {
            PayGroupId = state.PayGroupId,
            PayGroupName = state.PayGroupName,
            PayGroupShortName = state.PayGroupShortName,
            WageFromDate = state.WageFromDate,
            WageToDate = state.WageToDate,
            ActiveEmployeeCount = state.ActiveEmployeeCount,
            SelectedEmployeeCount = state.SelectedEmployeeCount,
            TemporaryPayrollRows = state.TemporaryPayrollRows,
            TemporaryTaxRows = state.TemporaryTaxRows,
            HasTemporaryPayroll = state.HasTemporaryPayroll,
            HasTemporaryTax = state.HasTemporaryTax,
            CanProcess = state.CanProcess,
            ProcessAlreadyRunning = state.ProcessAlreadyRunning,
            LatestStatus = state.LatestStatus is null
                ? null
                : new PayrollProcessStatusViewModel
                {
                    TimeId = state.LatestStatus.TimeId,
                    ProcessName = state.LatestStatus.ProcessName,
                    StartTime = state.LatestStatus.StartTime,
                    StatusState = state.LatestStatus.StatusState,
                    StatusMessage = state.LatestStatus.StatusMessage,
                    ObservedOnUtc = state.LatestStatus.ObservedOnUtc
                }
        };
    }

    private static PayrollProcessJobViewModel Map(PayrollProcessJobSnapshot snapshot)
    {
        return new PayrollProcessJobViewModel
        {
            JobId = snapshot.JobId,
            Status = snapshot.Status,
            Message = snapshot.Message,
            CreatedOnUtc = snapshot.CreatedOnUtc,
            StartedOnUtc = snapshot.StartedOnUtc,
            CompletedOnUtc = snapshot.CompletedOnUtc,
            LatestStatus = snapshot.LatestStatus is null
                ? null
                : new PayrollProcessStatusViewModel
                {
                    TimeId = snapshot.LatestStatus.TimeId,
                    ProcessName = snapshot.LatestStatus.ProcessName,
                    StartTime = snapshot.LatestStatus.StartTime,
                    StatusState = snapshot.LatestStatus.StatusState,
                    StatusMessage = snapshot.LatestStatus.StatusMessage,
                    ObservedOnUtc = snapshot.LatestStatus.ObservedOnUtc
                },
            Items = snapshot.Items.Select(item => new PayrollProcessJobItemViewModel
            {
                PayGroupId = item.PayGroupId,
                PayGroupName = item.PayGroupName,
                Status = item.Status,
                Message = item.Message,
                StartedOnUtc = item.StartedOnUtc,
                CompletedOnUtc = item.CompletedOnUtc,
                TemporaryPayrollRows = item.TemporaryPayrollRows,
                TemporaryTaxRows = item.TemporaryTaxRows
            }).ToList(),
            Metrics = new PayrollProcessMetricsViewModel
            {
                TotalPayGroups = snapshot.Metrics.TotalPayGroups,
                CompletedPayGroups = snapshot.Metrics.CompletedPayGroups,
                FailedPayGroups = snapshot.Metrics.FailedPayGroups,
                DurationSeconds = Math.Round(snapshot.Metrics.Duration.TotalSeconds, 2)
            }
        };
    }

    private static TransactionPayGroupDetailViewModel MapPayGroupDetail(OperationalContextResolutionResult result)
    {
        return new TransactionPayGroupDetailViewModel
        {
            Id = result.PayGroup?.Id ?? 0,
            Name = result.PayGroup?.Name ?? string.Empty,
            ShortName = result.PayGroup?.ShortName ?? string.Empty,
            WageDateFrom = result.Context.WagePeriod.FromDate?.ToString("yyyy-MM-dd") ?? string.Empty,
            WageDateTo = result.Context.WagePeriod.ToDate?.ToString("yyyy-MM-dd") ?? string.Empty
        };
    }
}
