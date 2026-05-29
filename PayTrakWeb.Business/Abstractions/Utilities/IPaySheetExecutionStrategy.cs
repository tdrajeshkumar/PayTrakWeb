using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions.Utilities;

public interface IPaySheetExecutionStrategy
{
    PaySheetReportStrategyKind StrategyKind { get; }

    Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default);

    Task<PaySheetExecutionResult> ExportAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default);
}
