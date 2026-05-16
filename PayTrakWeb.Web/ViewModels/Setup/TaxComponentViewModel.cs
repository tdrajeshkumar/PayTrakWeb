using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.ViewModels.Setup;

public class TaxComponentViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [Display(Name = "Description")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Short Name is required")]
    [Display(Name = "Short Name")]
    public string ShortName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Component Type is required")]
    [Display(Name = "Component Type")]
    public string ComponentType { get; set; } = string.Empty;

    [Display(Name = "Component Value")]
    public string ComponentValue { get; set; } = string.Empty;

    [Display(Name = "Entry Type")]
    public string EntryType { get; set; } = string.Empty;

    [Display(Name = "Sequence Order")]
    public int SeqOrder { get; set; }

    [Display(Name = "Show In Tax Register")]
    public bool ShowInTaxReg { get; set; }

    [Display(Name = "Formula")]
    public string Formula { get; set; } = string.Empty;

    [Display(Name = "N Declaration")]
    public decimal? NDeclarationId { get; set; }

    [Display(Name = "Formula Required")]
    public bool IsFormulaReq { get; set; }

    [Display(Name = "Calculation Seq Order")]
    public decimal? CalculationSequenceOrder { get; set; }

    [Display(Name = "Rounded Off To")]
    public string RoundOffTo { get; set; } = string.Empty;

    [Display(Name = "Round Off Value")]
    public byte? RoundOffValue { get; set; }

    [Display(Name = "Tax Adjustment")]
    public bool TaxAdjustmentChk { get; set; }

    public bool IsDeleted { get; set; }

    public IReadOnlyList<SelectListItem> ComponentTypes { get; init; } = [];
}
