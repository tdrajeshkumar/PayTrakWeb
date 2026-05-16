using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Web.Controllers;

public class PayGroupController : Controller
{
    private readonly IPayGroupService _service;

    public PayGroupController(IPayGroupService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<JsonResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Json(result);
    }

    [HttpGet]
    public async Task<JsonResult> Search(string search)
    {
        var result = await _service.SearchAsync(search ?? "");
        return Json(result);
    }

    [HttpGet]
    public async Task<JsonResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Json(result);
    }

    [HttpGet]
    public async Task<JsonResult> GetAllComponents()
    {
        var result = await _service.GetAllComponentsAsync();

        return Json(result);
    }

    [HttpGet]
    public async Task<JsonResult> GetMappedComponents(int payGroupId)
    {
        var result = await _service.GetMappedComponentsAsync(payGroupId);

        return Json(result);
    }

    [HttpPost]
    public async Task<JsonResult> Save([FromBody] PayGroupDto dto)
    {
        var result = await _service.SaveAsync(dto);

        return Json(result);
    }
}
