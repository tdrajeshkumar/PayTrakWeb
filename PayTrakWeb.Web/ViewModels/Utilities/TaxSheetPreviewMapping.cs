namespace PayTrakWeb.Web.ViewModels.Utilities;

using Microsoft.Extensions.Logging;

/// <summary>
/// Presentation-layer mapping for the "Computed Values" section.
/// Groups flat key/value pairs from the SP result set into four logical panels.
///
/// Categorisation is driven entirely by <see cref="TaxComputedValueRules"/> —
/// no inline string sets or heuristics live here.
///
/// Unknown keys (not present in the registry) produce a log warning and are
/// placed in a visible "Unclassified" panel so they are never silently dropped.
/// To promote an unclassified key to the correct panel, add one entry to
/// <see cref="TaxComputedValueRules.CategoryByKey"/>.
///
/// Duplicate semantics:
///   • Months   — deduplicated by canonical month name (Apr, May, …).
///                Two entries for the same month from different SP columns
///                are collapsed to one; only the first occurrence is kept.
///   • Non-month fields — deduplicated by (Label, NormalisedAmount) identity.
///                "HRA Exemption = 10000" and "HRA Exemption = 15000" are
///                two distinct rows and are both rendered.
///                "HRA Exemption = 10000" appearing twice is a true duplicate
///                and is collapsed.
/// </summary>
internal static class TaxSheetPreviewMapping
{
    public static IReadOnlyList<TaxSheetComputedGroupViewModel> BuildComputedGroups(
        IReadOnlyList<TaxSheetSectionViewModel> allSections,
        ILogger logger)
    {
        var computedSection = allSections.FirstOrDefault(s =>
            string.Equals(s.Title, "Computed Values", StringComparison.OrdinalIgnoreCase));

        if (computedSection is null || computedSection.Fields.Count == 0)
        {
            return [];
        }

        var incomeSummary     = new List<TaxSheetFieldViewModel>();
        var taxDeductions     = new List<TaxSheetFieldViewModel>();
        var annualComputation = new List<TaxSheetFieldViewModel>();
        var unknownFields     = new List<TaxSheetFieldViewModel>();
        var monthlyRows       = new List<(int SortOrder, TaxSheetMonthlyTaxRowViewModel Row)>();

        // Non-month dedup: (label, normalised-amount) pair.
        // Two rows with the same label but different amounts are distinct and kept.
        // Two rows with identical label AND identical amount are collapsed.
        var seenFields = new HashSet<(string Label, string Amount)>(
            LabelAmountComparer.Instance);

        // Month dedup: canonical month name only (Apr, May, …).
        // A month may only appear once regardless of amount — the SP should
        // produce exactly one row per month; duplicates are artefacts.
        var seenMonths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var field in computedSection.Fields)
        {
            var label = field.Label?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(label))
            {
                continue;
            }

            // Suppress SP column-header artefacts ("Month", "Total") before routing.
            if (TaxComputedValueRules.SkipLabels.Contains(label))
            {
                continue;
            }

            var category = TaxComputedValueRules.Resolve(label);

            if (category == ComputedValueCategory.MonthlyBreakdown)
            {
                // Month rows: dedup by canonical name; sort by FY position.
                var display   = TaxComputedValueRules.MonthDisplayName.TryGetValue(label, out var d) ? d : label;
                var sortOrder = TaxComputedValueRules.MonthSortOrder.TryGetValue(label, out var o) ? o : 99;

                if (seenMonths.Add(display))
                {
                    monthlyRows.Add((sortOrder, new TaxSheetMonthlyTaxRowViewModel
                    {
                        Month     = display,
                        TaxAmount = field.Amount
                    }));
                }

                continue;
            }

            // Non-month: dedup by (label, normalised amount).
            var amountKey = field.Amount.HasValue
                ? field.Amount.Value.ToString("0.##")
                : field.TextValue?.Trim() ?? string.Empty;

            if (!seenFields.Add((label, amountKey)))
            {
                continue;
            }

            switch (category)
            {
                case ComputedValueCategory.IncomeSummary:
                    incomeSummary.Add(field);
                    break;
                case ComputedValueCategory.TaxDeductions:
                    taxDeductions.Add(field);
                    break;
                case ComputedValueCategory.AnnualComputation:
                    annualComputation.Add(field);
                    break;
                case ComputedValueCategory.Unknown:
                default:
                    logger.LogWarning(
                        "Unknown TaxSheet computed value key: {Key} — add it to TaxComputedValueRules.CategoryByKey to assign the correct panel.",
                        label);
                    unknownFields.Add(field);
                    break;
            }
        }

        var groups = new List<TaxSheetComputedGroupViewModel>(4);

        if (incomeSummary.Count > 0)
        {
            groups.Add(new TaxSheetComputedGroupViewModel
            {
                Category        = ComputedValueCategory.IncomeSummary,
                Title           = "Income Summary",
                Fields          = incomeSummary,
                DefaultExpanded = true
            });
        }

        if (annualComputation.Count > 0)
        {
            groups.Add(new TaxSheetComputedGroupViewModel
            {
                Category        = ComputedValueCategory.AnnualComputation,
                Title           = "Annual Tax Computation",
                Fields          = annualComputation,
                DefaultExpanded = true
            });
        }

        if (taxDeductions.Count > 0)
        {
            groups.Add(new TaxSheetComputedGroupViewModel
            {
                Category        = ComputedValueCategory.TaxDeductions,
                Title           = "Tax Deductions & Exemptions",
                Fields          = taxDeductions,
                DefaultExpanded = false
            });
        }

        if (monthlyRows.Count > 0)
        {
            groups.Add(new TaxSheetComputedGroupViewModel
            {
                Category        = ComputedValueCategory.MonthlyBreakdown,
                Title           = "Monthly Tax Breakdown",
                MonthRows       = monthlyRows
                    .OrderBy(item => item.SortOrder)
                    .Select(item => item.Row)
                    .ToList(),
                DefaultExpanded = false
            });
        }

        // Unknown keys are shown in a visible fallback panel so they are never
        // silently dropped. A log warning is emitted for each one — the fix is
        // a one-line addition to TaxComputedValueRules.CategoryByKey.
        if (unknownFields.Count > 0)
        {
            groups.Add(new TaxSheetComputedGroupViewModel
            {
                Category        = ComputedValueCategory.Unknown,
                Title           = "Unclassified",
                Fields          = unknownFields,
                DefaultExpanded = true
            });
        }

        return groups;
    }

    // ?? Equality comparer for (Label, Amount) field identity ?????????????????

    private sealed class LabelAmountComparer : IEqualityComparer<(string Label, string Amount)>
    {
        public static readonly LabelAmountComparer Instance = new();

        public bool Equals((string Label, string Amount) x, (string Label, string Amount) y) =>
            StringComparer.OrdinalIgnoreCase.Equals(x.Label, y.Label) &&
            StringComparer.OrdinalIgnoreCase.Equals(x.Amount, y.Amount);

        public int GetHashCode((string Label, string Amount) obj) =>
            HashCode.Combine(
                StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Label),
                StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Amount));
    }
}
