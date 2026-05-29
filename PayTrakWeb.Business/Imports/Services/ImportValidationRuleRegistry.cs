using PayTrakWeb.Business.Imports.Abstractions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportValidationRuleRegistry : IImportValidationRuleRegistry
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<IImportValidationRule>> _rulesByImportType;

    public ImportValidationRuleRegistry(IEnumerable<IImportValidationRule> rules)
    {
        _rulesByImportType = rules
            .SelectMany(rule => rule.SupportedImportTypes.Select(importType => new { ImportType = importType, Rule = rule }))
            .GroupBy(item => item.ImportType, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<IImportValidationRule>)group
                    .Select(item => item.Rule)
                    .OrderBy(item => item.Order)
                    .ThenBy(item => item.RuleName, StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<IImportValidationRule> GetRules(string importType)
    {
        return _rulesByImportType.TryGetValue(importType, out var rules)
            ? rules
            : [];
    }
}
