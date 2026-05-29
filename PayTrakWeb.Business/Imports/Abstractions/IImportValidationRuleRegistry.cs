namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportValidationRuleRegistry
{
    IReadOnlyList<IImportValidationRule> GetRules(string importType);
}
