using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.ViewModels.Setup;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class SetupController : Controller
{
    private readonly ISlabService _slabService;
    private readonly ITaxComponentService _taxComponentService;
    private readonly IImportWorkflowRegistryService _importWorkflowRegistryService;
    private readonly ILogger<SetupController> _logger;

    public SetupController(
        ISlabService slabService,
        ITaxComponentService taxComponentService,
        IImportWorkflowRegistryService importWorkflowRegistryService,
        ILogger<SetupController> logger)
    {
        _slabService = slabService;
        _taxComponentService = taxComponentService;
        _importWorkflowRegistryService = importWorkflowRegistryService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Slab(string? searchText, CancellationToken cancellationToken)
    {
        var model = await BuildSlabViewModelAsync(new SlabViewModel
        {
            SearchText = searchText ?? string.Empty
        }, cancellationToken);
        model.Ranges.Add(new SlabRangeInputViewModel());
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetSlabRecords(string? searchText, CancellationToken cancellationToken)
    {
        try
        {
            var records = await _slabService.SearchAsync(searchText, cancellationToken);
            return Json(new
            {
                success = true,
                message = "Slab records loaded successfully",
                data = records
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading slab records");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load slab records",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetSlabRecord(int id, CancellationToken cancellationToken)
    {
        try
        {
            var slab = await _slabService.GetByIdAsync(id, cancellationToken);
            if (slab is null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Slab not found",
                    data = (object?)null
                });
            }

            return Json(new
            {
                success = true,
                message = "Slab loaded successfully",
                data = slab
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading slab {SlabId}", id);
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load slab details",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Slab(SlabViewModel model, CancellationToken cancellationToken)
    {
        model.Ranges = model.Ranges
            .Where(range => range.Lower != 0 || range.Upper != 0 || range.Value != 0)
            .ToList();

        if (!ModelState.IsValid)
        {
            return View(await BuildSlabViewModelAsync(model, cancellationToken));
        }

        try
        {
            await _slabService.SaveAsync(new SlabSaveRequestDto
            {
                Id = model.Id,
                ShortName = model.ShortName,
                SlabTypeId = model.SlabTypeId,
                Gender = model.Gender,
                Ranges = model.Ranges.Select(range => new SlabRangeDto
                {
                    Lower = range.Lower,
                    Upper = range.Upper,
                    Value = range.Value
                }).ToList()
            }, cancellationToken);
            TempData["Success"] = "Slab saved successfully.";
            return RedirectToAction(nameof(Slab), new { searchText = model.SearchText });
        }
        catch (AppException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(await BuildSlabViewModelAsync(model, cancellationToken));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSlabAjax([FromBody] SlabSaveRequestDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await _slabService.SaveAsync(dto, cancellationToken);
            return Json(new
            {
                success = true,
                message = dto.Id == 0 ? "Slab saved successfully" : "Slab updated successfully",
                data = new { id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while saving slab");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while saving slab");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to save slab",
                data = (object?)null
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, string? searchText, CancellationToken cancellationToken)
    {
        var slab = await _slabService.GetByIdAsync(id, cancellationToken);
        if (slab is null)
        {
            TempData["Success"] = "Requested slab was not found.";
            return RedirectToAction(nameof(Slab), new { searchText });
        }

        var model = new SlabViewModel
        {
            Id = slab.Id,
            ShortName = slab.ShortName,
            SlabTypeId = slab.SlabTypeId,
            Gender = slab.Gender,
            SearchText = searchText ?? string.Empty,
            Ranges = slab.Ranges.Select(range => new SlabRangeInputViewModel
            {
                Lower = range.Lower,
                Upper = range.Upper,
                Value = range.Value
            }).ToList()
        };

        return View("Slab", await BuildSlabViewModelAsync(model, cancellationToken));
    }

    public IActionResult PayGroup() => View("Placeholder", BuildModel("Setup", "Pay Group"));
    public IActionResult Component() => View("Placeholder", BuildModel("Setup", "Component"));

    [HttpGet]
    public IActionResult TaxComponent()
    {
        return View(BuildTaxComponentViewModel());
    }

    [HttpGet]
    public async Task<JsonResult> GetTaxComponents()
    {
        try
        {
            var records = await _taxComponentService.GetAllAsync();
            return Json(new
            {
                success = true,
                message = "Records loaded successfully",
                data = records
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading Tax Components");
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpGet]
    public async Task<JsonResult> SearchTaxComponents(string search)
    {
        try
        {
            var records = await _taxComponentService.SearchAsync(search ?? string.Empty);
            return Json(new
            {
                success = true,
                message = "Search completed successfully",
                data = records
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while searching Tax Components");
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpGet]
    public async Task<JsonResult> GetTaxComponentById(int id)
    {
        try
        {
            var record = await _taxComponentService.GetByIdAsync(id);
            if (record is null)
            {
                return Json(new
                {
                    success = false,
                    message = "Tax Component not found",
                    data = (object?)null
                });
            }

            return Json(new
            {
                success = true,
                message = "Record loaded successfully",
                data = record
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading Tax Component {TaxComponentId}", id);
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTaxComponent([FromBody] TaxComponentDto dto)
    {
        try
        {
            var id = await _taxComponentService.SaveAsync(dto);
            return Json(new
            {
                success = true,
                message = "Tax Component saved successfully",
                data = new { id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while saving Tax Component");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving Tax Component");
            return StatusCode(500, new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTaxComponent([FromBody] TaxComponentDto dto)
    {
        try
        {
            await _taxComponentService.UpdateAsync(dto);
            return Json(new
            {
                success = true,
                message = "Tax Component updated successfully",
                data = new { id = dto.Id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while updating Tax Component");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating Tax Component {TaxComponentId}", dto.Id);
            return StatusCode(500, new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTaxComponent(int id)
    {
        try
        {
            var deleted = await _taxComponentService.SoftDeleteAsync(id);
            return Json(new
            {
                success = deleted,
                message = deleted ? "Deleted successfully" : "Delete failed",
                data = new { id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while deleting Tax Component");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete failed for Tax Component {TaxComponentId}", id);
            return StatusCode(500, new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> MasterScreenMapping(CancellationToken cancellationToken)
    {
        var workspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
        return View(BuildMasterScreenMappingViewModel(workspace));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnalyzeMasterScreenMapping(MasterScreenMappingViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            if (model.WorkbookFile is null || model.WorkbookFile.Length == 0)
            {
                var emptyWorkspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
                var emptyModel = BuildMasterScreenMappingViewModel(emptyWorkspace);
                emptyModel.ErrorMessage = "Select an Excel workbook to analyze.";
                return View("MasterScreenMapping", emptyModel);
            }

            await using var stream = model.WorkbookFile.OpenReadStream();
            var analyzedUploadWorkspace = await _importWorkflowRegistryService
                .AnalyzeWorkbookAsync(model.WorkbookFile.FileName, stream, cancellationToken)
                .ConfigureAwait(false);

            var analyzedUploadViewModel = BuildMasterScreenMappingViewModel(analyzedUploadWorkspace);
            analyzedUploadViewModel.StatusMessage = $"Detected {analyzedUploadViewModel.Rows.Count} worksheet mappings from workbook '{model.WorkbookFile.FileName}'.";
            return View("MasterScreenMapping", analyzedUploadViewModel);
        }
        catch (AppException ex)
        {
            var workspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
            var viewModel = BuildMasterScreenMappingViewModel(workspace);
            viewModel.ErrorMessage = ex.Message;
            return View("MasterScreenMapping", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master screen mapping workbook analysis failed.");
            var workspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
            var viewModel = BuildMasterScreenMappingViewModel(workspace);
            viewModel.ErrorMessage = "Unable to analyze workbook metadata.";
            return View("MasterScreenMapping", viewModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMasterScreenMapping(MasterScreenMappingViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            await _importWorkflowRegistryService.SaveMappingsAsync(
                model.Rows.Select(MapDefinition).ToList(),
                HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                cancellationToken).ConfigureAwait(false);

            var workspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
            var viewModel = BuildMasterScreenMappingViewModel(workspace);
            viewModel.StatusMessage = $"Saved {model.Rows.Count(item => !string.IsNullOrWhiteSpace(item.WorkflowName))} workflow definitions.";
            return View("MasterScreenMapping", viewModel);
        }
        catch (AppException ex)
        {
            var workspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
            var viewModel = BuildMasterScreenMappingViewModel(workspace);
            viewModel.Rows = model.Rows;
            viewModel.ErrorMessage = ex.Message;
            return View("MasterScreenMapping", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master screen mapping save failed.");
            var workspace = await _importWorkflowRegistryService.GetWorkspaceAsync(cancellationToken).ConfigureAwait(false);
            var viewModel = BuildMasterScreenMappingViewModel(workspace);
            viewModel.Rows = model.Rows;
            viewModel.ErrorMessage = "Unable to save workflow definitions.";
            return View("MasterScreenMapping", viewModel);
        }
    }

    private async Task<SlabViewModel> BuildSlabViewModelAsync(SlabViewModel model, CancellationToken cancellationToken)
    {
        model.SlabTypeList = (await _slabService.GetSlabTypesAsync(cancellationToken))
            .Select(item => new SelectListItem
            {
                Value = item.Id.ToString(),
                Text = item.Name
            })
            .ToList();
        model.GenderList = GetGenderList();
        model.ExistingSlabs = (await _slabService.SearchAsync(model.SearchText, cancellationToken))
            .Select(item => new SlabListItemViewModel
            {
                Id = item.Id,
                ShortName = item.ShortName,
                SlabTypeName = item.SlabTypeName,
                Gender = string.IsNullOrWhiteSpace(item.Gender) ? "All" : item.Gender,
                RangeCount = item.RangeCount
            })
            .ToList();
        return model;
    }

    private static MenuPageViewModel BuildModel(string section, string pageTitle)
    {
        return new MenuPageViewModel
        {
            Section = section,
            PageTitle = pageTitle,
            Description = "This placeholder keeps the menu structure navigable while the actual payroll screen is migrated."
        };
    }

    private static IReadOnlyList<SelectListItem> GetGenderList()
    {
        return
        [
            new SelectListItem { Value = string.Empty, Text = "All" },
            new SelectListItem { Value = "M", Text = "Male" },
            new SelectListItem { Value = "F", Text = "Female" }
        ];
    }

    private static TaxComponentViewModel BuildTaxComponentViewModel()
    {
        return new TaxComponentViewModel
        {
            ComponentTypes =
            [
                new SelectListItem { Value = "E", Text = "Earnings" },
                new SelectListItem { Value = "F", Text = "Formula" },
                new SelectListItem { Value = "S", Text = "Static" }
            ]
        };
    }

    private static MasterScreenMappingViewModel BuildMasterScreenMappingViewModel(ImportWorkflowRegistryWorkspace workspace)
    {
        var workbookSheetLookup = workspace.Workbook?.Sheets
            .ToDictionary(item => item.SheetName, StringComparer.OrdinalIgnoreCase)
            ?? new Dictionary<string, PayTrakWeb.Business.Imports.Models.WorkbookSheetMetadata>(StringComparer.OrdinalIgnoreCase);
        var savedByWorkflow = workspace.SavedDefinitions
            .ToDictionary(item => item.WorkflowName, StringComparer.OrdinalIgnoreCase);
        var targetLookup = workspace.AvailableTargets
            .ToDictionary(item => item.WorkflowName, StringComparer.OrdinalIgnoreCase);

        return new MasterScreenMappingViewModel
        {
            WorkbookPath = workspace.Workbook?.SourcePath ?? workspace.LastWorkbookPath,
            AvailableTargets = workspace.AvailableTargets
                .Select(item => new ImportWorkflowTargetOptionViewModel
                {
                    WorkflowName = item.WorkflowName,
                    DisplayName = item.DisplayName,
                    ValidationProfile = item.ValidationProfile,
                    CommitStrategy = item.CommitStrategy
                })
                .OrderBy(item => item.DisplayName)
                .ToList(),
            SavedMappings = workspace.SavedDefinitions
                .Select(item => new MasterScreenMappingRowViewModel
                {
                    Id = item.Id,
                    SheetName = item.SheetName,
                    WorkflowName = item.WorkflowName,
                    IsEnabled = item.IsEnabled,
                    ValidationProfile = item.ValidationProfile,
                    CommitStrategy = item.CommitStrategy
                })
                .OrderBy(item => item.SheetName)
                .ToList(),
            Rows = workspace.ProposedDefinitions
                .Select(item =>
                {
                    workbookSheetLookup.TryGetValue(item.SheetName, out var sheet);
                    savedByWorkflow.TryGetValue(item.WorkflowName, out var saved);
                    targetLookup.TryGetValue(item.WorkflowName, out var target);
                    return new MasterScreenMappingRowViewModel
                    {
                        Id = item.Id,
                        SheetName = item.SheetName,
                        WorkflowName = item.WorkflowName,
                        WorkflowDisplayName = target?.DisplayName ?? item.WorkflowName,
                        IsEnabled = item.IsEnabled,
                        ValidationProfile = item.ValidationProfile,
                        CommitStrategy = item.CommitStrategy,
                        HeaderSummary = sheet is null
                            ? string.Empty
                            : string.Join(", ", sheet.Headers.Where(header => !string.IsNullOrWhiteSpace(header)).Take(6)),
                        SavedSheetName = saved?.SheetName ?? string.Empty,
                        ModifiedOnUtc = saved?.ModifiedOnUtc ?? item.ModifiedOnUtc
                    };
                })
                .OrderBy(item => item.WorkflowDisplayName)
                .ToList(),
            WorkbookSheetNames = workspace.Workbook?.Sheets
                .Select(item => item.SheetName)
                .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
                .ToList()
                ?? [],
            Workbook = workspace.Workbook is null
                ? null
                : new WorkbookMetadataViewModel
                {
                    FileName = workspace.Workbook.FileName,
                    SourcePath = workspace.Workbook.SourcePath,
                    Sheets = workspace.Workbook.Sheets
                        .Select(item => new WorkbookSheetViewModel
                        {
                            SheetName = item.SheetName,
                            Headers = item.Headers.ToList(),
                            RowCount = item.RowCount,
                            PreviewRows = item.PreviewRows
                                .Select(row => row.ToDictionary(pair => pair.Key, pair => pair.Value))
                                .ToList()
                        })
                        .OrderBy(item => item.SheetName)
                        .ToList()
                }
        };
    }

    private static ImportWorkflowDefinition MapDefinition(MasterScreenMappingRowViewModel row)
    {
        return new ImportWorkflowDefinition
        {
            Id = row.Id,
            SheetName = row.SheetName,
            WorkflowName = row.WorkflowName,
            IsEnabled = row.IsEnabled
        };
    }
}
