using PayTrakWeb.Business.Execution.Models;

namespace PayTrakWeb.Business.Execution.Abstractions;

public interface IExecutionResolver<in TContext, out TDefinition>
    where TContext : BaseExecutionContext
    where TDefinition : BaseExecutionDefinition
{
    TDefinition Resolve(TContext context);
}
