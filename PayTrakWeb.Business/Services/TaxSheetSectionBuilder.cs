using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Services;

public sealed class TaxSheetSectionBuilder : ITaxSheetSectionBuilder
{
    private static readonly IReadOnlyDictionary<string, string> SectionTitles =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["tax-summary"] = "Tax Summary",
            ["hra-exemptions"] = "HRA Exemptions",
            ["deduction-80c"] = "Deductions U/S 80C",
            ["other-deductions"] = "Other Deductions",
            ["computed-values"] = "Computed Values"
        };

    public IReadOnlyList<TaxSheetSectionDto> BuildSections(
        IReadOnlyList<TaxHeaderMetadataDto> metadata,
        TaxSheetPreviewDto preview)
    {
        var metadataByKey = metadata
            .Where(item => item.VisibleInTaxSheet)
            .ToDictionary(item => item.Key, item => item, StringComparer.OrdinalIgnoreCase);

        var sections = new List<TaxSheetSectionDto>();
        foreach (var sectionKey in SectionTitles.Keys)
        {
            var fields = preview.Sections
                .FirstOrDefault(section => string.Equals(section.Key, sectionKey, StringComparison.OrdinalIgnoreCase))
                ?.Fields
                .ToList() ?? [];

            fields = fields
                .OrderBy(field =>
                {
                    if (metadataByKey.TryGetValue(field.Key, out var meta))
                    {
                        return meta.Order <= 0 ? int.MaxValue : meta.Order;
                    }

                    return int.MaxValue;
                })
                .ThenBy(field => field.Label, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (fields.Count == 0)
            {
                continue;
            }

            sections.Add(new TaxSheetSectionDto
            {
                Key = sectionKey,
                Title = SectionTitles[sectionKey],
                Fields = fields
            });
        }

        return sections;
    }
}
