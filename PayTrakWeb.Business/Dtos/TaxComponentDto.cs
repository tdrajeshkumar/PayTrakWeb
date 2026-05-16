namespace PayTrakWeb.Business.Dtos;

public class TaxComponentDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;

    public string ComponentType { get; set; } = string.Empty;

    public string ComponentValue { get; set; } = string.Empty;

    public string EntryType { get; set; } = string.Empty;

    public int SeqOrder { get; set; }

    public bool ShowInTaxReg { get; set; }

    public string Formula { get; set; } = string.Empty;

    public decimal? NDeclarationId { get; set; }

    public bool IsFormulaReq { get; set; }

    public decimal? CalculationSequenceOrder { get; set; }

    public string RoundOffTo { get; set; } = string.Empty;

    public byte? RoundOffValue { get; set; }

    public bool TaxAdjustmentChk { get; set; }

    public bool IsDeleted { get; set; }
}
