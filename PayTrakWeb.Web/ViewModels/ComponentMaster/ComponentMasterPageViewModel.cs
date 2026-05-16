using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.ViewModels.ComponentMaster;

public sealed class ComponentMasterPageViewModel
{
    public IReadOnlyList<SelectListItem> ComponentTypes { get; set; } = [];

    public IReadOnlyList<SelectListItem> DataTypes { get; set; } = [];

    public IReadOnlyList<SelectListItem> CalculationTypes { get; set; } = [];

    public IReadOnlyList<SelectListItem> RoundOffOptions { get; set; } = [];

    public ComponentMasterClientConfigViewModel ClientConfig { get; set; } = new();
}
