using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions.Utilities;

public interface IPaySheetReportDefinitionRegistry
{
    IReadOnlyList<PaySheetReportDefinition> GetAll();

    PaySheetReportDefinition GetByKey(string? key);
}
