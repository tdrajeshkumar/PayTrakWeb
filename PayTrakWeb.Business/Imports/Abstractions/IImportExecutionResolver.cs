using PayTrakWeb.Business.Execution.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportExecutionResolver : IExecutionResolver<ImportExecutionContext, ImportExecutionDefinition>
{
}
