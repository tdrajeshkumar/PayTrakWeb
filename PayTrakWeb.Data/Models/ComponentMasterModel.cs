namespace PayTrakWeb.Data.Models;

public sealed class ComponentMasterModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;

    public string GLCode { get; set; } = string.Empty;

    public bool ProRata { get; set; }

    public bool Arrears { get; set; }

    public int ComponentTypeId { get; set; }

    public int DataTypeId { get; set; }

    public int CalculationTypeId { get; set; }

    public string Formula { get; set; } = string.Empty;

    public string ListValues { get; set; } = string.Empty;

    public decimal? SequenceOrder { get; set; }

    public bool ShowInPayReg { get; set; }

    public bool AbstractCtc { get; set; }

    public bool Esi { get; set; }

    public string RoundOffTo { get; set; } = string.Empty;

    public byte? RoundOffValue { get; set; }

    public bool CarryForward { get; set; }

    public bool ShowInPaySlip { get; set; }

    public bool AffectedByUnpaid { get; set; }

    public bool AffectedByHalfPaid { get; set; }

    public bool AffectedByQtrPaid { get; set; }

    public bool TakenForEncash { get; set; }

    public bool ChkImport { get; set; }

    public bool IsFormulaMultiPayGroup { get; set; }

    public bool IsDeleted { get; set; }

    public List<int> PayGroupIds { get; set; } = new();
}
