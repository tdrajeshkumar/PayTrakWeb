using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.ViewModels.Slab;
using PayTrakWeb.Web.Infrastructure;

namespace PayTrakWeb.Controllers
{
    [RequireLogin]
    public class SlabController : Controller
    {
        private readonly ISlabService _service;
        private readonly ILogger<SlabController> _logger;

        public SlabController(
            ISlabService service,
            ILogger<SlabController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index(CancellationToken cancellationToken)
        {
            _ = cancellationToken;
            return RedirectToAction("Slab", "Setup");
        }

        [HttpGet]
        public IActionResult FetchAll(CancellationToken cancellationToken)
        {
            _ = cancellationToken;
            return RedirectToAction("Slab", "Setup");
        }

        [HttpGet]
        public async Task<IActionResult> GetRecords(CancellationToken cancellationToken)
        {
            try
            {
                var records = await _service.GetAllRecordsAsync(cancellationToken);

                return Json(new
                {
                    success = true,
                    message = "Records loaded successfully",
                    data = records
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while loading slab records");
                return Json(new
                {
                    success = false,
                    message = "Unexpected error occurred",
                    data = Array.Empty<object>()
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SlabViewModel vm, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var invalidReload = await _service.BuildInitialModelAsync(cancellationToken);
                vm.PTLocations = invalidReload.PTLocations;
                vm.SlabTypes = invalidReload.SlabTypes;
                vm.Months = invalidReload.Months;
                vm.PurposeList = invalidReload.PurposeList;
                vm.EmployeeStatuses = invalidReload.EmployeeStatuses;

                return View("Index", vm);
            }

            try
            {
                var dto = MapToDto(vm);

                var validationErrors = _service.Validate(dto);
                if (validationErrors.Any())
                {
                    foreach (var error in validationErrors)
                    {
                        ModelState.AddModelError(string.Empty, error);
                    }

                    var validationReload = await _service.BuildInitialModelAsync(cancellationToken);
                    vm.PTLocations = validationReload.PTLocations;
                    vm.SlabTypes = validationReload.SlabTypes;
                    vm.Months = validationReload.Months;
                    vm.PurposeList = validationReload.PurposeList;
                    vm.EmployeeStatuses = validationReload.EmployeeStatuses;

                    return View("Index", vm);
                }

                var result = await _service.SaveAsync(dto, cancellationToken);

                if (result)
                {
                    TempData["SuccessMessage"] = "Slab saved successfully.";
                    return RedirectToAction("Index");
                }

                TempData["ErrorMessage"] = "Unable to save slab.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while saving slab");
                TempData["ErrorMessage"] = ex.Message;
            }

            var reload = await _service.BuildInitialModelAsync(cancellationToken);
            vm.PTLocations = reload.PTLocations;
            vm.SlabTypes = reload.SlabTypes;
            vm.Months = reload.Months;
            vm.PurposeList = reload.PurposeList;
            vm.EmployeeStatuses = reload.EmployeeStatuses;

            return View("Index", vm);
        }

        [HttpGet]
        public IActionResult Edit(string id, CancellationToken cancellationToken)
        {
            _ = cancellationToken;
            return RedirectToAction("Slab", "Setup", new { searchText = id });
        }

        private static SlabViewModel MapToViewModel(PayTrakWeb.Business.Dtos.SlabDto dto)
        {
            var model = new SlabViewModel
            {
                Id = dto.Id,
                PTLocationId = dto.PTLocationId,
                Name = dto.Name,
                ShortName = dto.ShortName,
                SlabType = dto.SlabType,
                Month1 = dto.Month1,
                Month2 = dto.Month2,
                Purpose = dto.Purpose,
                SearchText = dto.SearchText,
                PTLocations = dto.PTLocations,
                SlabTypes = dto.SlabTypes,
                Months = dto.Months,
                PurposeList = dto.PurposeList,
                EmployeeStatuses = dto.EmployeeStatuses,
                SlabDetails = dto.SlabDetails
                    .Select(item => new SlabDetailViewModel
                    {
                        Id = item.Id,
                        SlabId = item.SlabId,
                        Lower = item.Lower,
                        Higher = item.Higher,
                        PAge = item.PAge,
                        Value = item.Value,
                        Gender = item.Gender,
                        MinAge = item.MinAge,
                        MaxAge = item.MaxAge,
                        EmployeeStatusId = item.EmployeeStatusId,
                        IsToBeDeleted = item.IsToBeDeleted
                    })
                    .ToList(),
                ExistingRecords = dto.ExistingRecords
                    .Select(item => new SlabSearchViewModel
                    {
                        Id = item.Id,
                        PTLocationId = item.PTLocationId,
                        Name = item.Name,
                        ShortName = item.ShortName,
                        SlabType = item.SlabType,
                        Month1 = item.Month1,
                        Month2 = item.Month2,
                        Purpose = item.Purpose
                    })
                    .ToList()
            };

            if (model.SlabDetails.Count == 0)
            {
                model.SlabDetails.Add(new SlabDetailViewModel());
            }

            return model;
        }

        private static SlabDto MapToDto(SlabViewModel vm)
        {
            return new SlabDto
            {
                Id = vm.Id,
                PTLocationId = vm.PTLocationId,
                Name = vm.Name,
                ShortName = vm.ShortName,
                SlabType = vm.SlabType,
                Month1 = vm.Month1,
                Month2 = vm.Month2,
                Purpose = vm.Purpose,
                SearchText = vm.SearchText,
                SlabDetails = vm.SlabDetails.Select(x => new SlabDetailDto
                {
                    Id = x.Id,
                    SlabId = x.SlabId,
                    Lower = x.Lower,
                    Higher = x.Higher,
                    PAge = x.PAge,
                    Value = x.Value,
                    Gender = x.Gender,
                    MinAge = x.MinAge,
                    MaxAge = x.MaxAge,
                    EmployeeStatusId = x.EmployeeStatusId,
                    IsToBeDeleted = x.IsToBeDeleted
                }).ToList()
            };
        }
    }
}
