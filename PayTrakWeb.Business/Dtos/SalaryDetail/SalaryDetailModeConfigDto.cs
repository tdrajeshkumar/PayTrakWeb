using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailModeConfigDto
{
    public bool AllowSelection { get; set; }

    public bool IsSelectionMandatory { get; set; }

    public bool EnableLoad { get; set; }

    public bool PersistSelectionSeparately { get; set; }

    public bool AllowNegative { get; set; }

    public bool EnableValueEditing { get; set; }

    public bool EnableBulkPaste { get; set; }

    public PayrollGridMode GridMode { get; set; }
}
