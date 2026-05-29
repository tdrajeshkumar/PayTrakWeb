using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions.Utilities;

public interface IPaySheetExecutionStrategyResolver
{
    IPaySheetExecutionStrategy Resolve(PaySheetReportDefinition definition);
}
