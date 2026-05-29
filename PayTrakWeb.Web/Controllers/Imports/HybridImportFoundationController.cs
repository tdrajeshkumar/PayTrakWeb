using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;

namespace PayTrakWeb.Web.Controllers.Imports;

[RequireLogin]
public sealed class HybridImportFoundationController : Controller
{
    private readonly IHybridTransactionImportHost _host;
    private readonly ILogger<HybridImportFoundationController> _logger;

    public HybridImportFoundationController(IHybridTransactionImportHost host, ILogger<HybridImportFoundationController> logger)
    {
        _host = host;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Workspace(
        string importType,
        int payGroupId,
        DateTime? wageDateFrom,
        DateTime? wageDateTo,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _host.LoadAsync(new HybridImportContextRequest
            {
                ImportType = importType,
                PayGroupId = payGroupId,
                WageDateFrom = wageDateFrom,
                WageDateTo = wageDateTo
            }, cancellationToken).ConfigureAwait(false);

            return Json(new OperationResultDto<object>
                    {
                        Success = true,
                        Data = result
                    });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hybrid import foundation workspace load failed for {ImportType}", importType);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to load hybrid import foundation context." });
        }
    }
}
