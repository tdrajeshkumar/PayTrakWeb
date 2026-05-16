using System.ComponentModel.DataAnnotations;

namespace PayTrakWeb.Web.Models;

public sealed class SlabRangeInputViewModel
{
    [Range(0, double.MaxValue)]
    public decimal Lower { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Upper { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Value { get; set; }
}
