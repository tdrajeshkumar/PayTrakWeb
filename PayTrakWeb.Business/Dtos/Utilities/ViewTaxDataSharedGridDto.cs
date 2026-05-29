namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class ViewTaxDataSharedGridDto
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public IReadOnlyList<ViewTaxDataSharedGridRowDto> Rows { get; set; } = [];
}

public sealed class ViewTaxDataSharedGridRowDto
{
    public string ShortName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
