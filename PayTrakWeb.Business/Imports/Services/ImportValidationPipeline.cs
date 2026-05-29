using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services;

public class ImportValidationPipeline : IImportValidationPipeline
{
    private readonly IImportValidationRuleRegistry _ruleRegistry;

    public ImportValidationPipeline(IImportValidationRuleRegistry ruleRegistry)
    {
        _ruleRegistry = ruleRegistry;
    }

    public async Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var aggregate = new ImportValidationResult
        {
            IsValid = true
        };

        var rules = _ruleRegistry.GetRules(context.Definition.ImportType);
        foreach (var rule in rules)
        {
            var result = await rule.ValidateAsync(context, cancellationToken).ConfigureAwait(false);
            aggregate.Errors.AddRange(result.Errors);
            aggregate.Issues.AddRange(result.Issues);
            aggregate.InvalidRowCount += result.InvalidRowCount;
            aggregate.ValidRowCount += result.ValidRowCount;
            aggregate.DuplicateRowCount += result.DuplicateRowCount;

            if (!result.IsValid)
            {
                aggregate.IsValid = false;
            }
        }

        return aggregate;
    }
}
