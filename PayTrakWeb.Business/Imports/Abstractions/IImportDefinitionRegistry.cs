using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportDefinitionRegistry
{
    ImportDefinition Get(string importType);

    IReadOnlyList<ImportDefinition> GetAll();
}
