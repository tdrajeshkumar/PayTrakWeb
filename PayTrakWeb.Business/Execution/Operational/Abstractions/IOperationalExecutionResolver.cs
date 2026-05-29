using PayTrakWeb.Business.Execution.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Models;

namespace PayTrakWeb.Business.Execution.Operational.Abstractions;

public interface IOperationalExecutionResolver : IExecutionResolver<OperationalContext, OperationalExecutionDefinition>
{
}
