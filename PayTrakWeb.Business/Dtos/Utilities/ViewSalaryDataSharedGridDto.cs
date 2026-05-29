namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class ViewSalaryDataSharedGridDto
{
    public IReadOnlyList<ViewSalaryDataSharedGridRowDto> Rows { get; set; } = [];
}

public sealed class ViewSalaryDataSharedGridRowDto
{
    public int Id { get; set; }

    public string ShortName { get; set; } = string.Empty;

    public decimal Actual { get; set; }

    public decimal Earned { get; set; }

    public decimal Lop { get; set; }

    public decimal Arrears { get; set; }

    public decimal Adjustments { get; set; }

    public decimal ArrAdj { get; set; }
}
