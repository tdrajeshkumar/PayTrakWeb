namespace PayTrakWeb.Web.ViewModels.Utilities;

/// <summary>
/// Single source of truth for routing computed-value SP keys to their display category.
///
/// Rules:
///   • Keys are the raw labels that arrive from TaxSheetReportExcel result-set 3
///     (COL1/COL3/COL5/COL7 values).
///   • The SP emits full display labels ("GROSS INCOME", "ANNUAL PF", …) not
///     component short-codes (GROSINCOME, ANNUAL_PF, …).  Both forms are registered
///     here so the registry works regardless of SP version.
///   • All comparisons are case-insensitive; keys are trimmed and upper-cased before
///     lookup in Resolve().
///   • Adding a new key is a one-line change here; no other file needs to change.
///   • SkipLabels contains SP column-header artefacts ("Month", "Total") that must
///     be suppressed entirely before routing.
///
/// What does NOT belong here:
///   • Business calculations or tax formulas.
///   • Repository or SP changes.
///   • Heuristic fallbacks — all known keys must be registered explicitly.
/// </summary>
public static class TaxComputedValueRules
{
    // ?? Labels that are SP column-header artefacts and must be ignored ????????

    /// <summary>
    /// Raw labels that carry no data value and must be skipped before any
    /// category routing.  Typically column-header strings emitted by the SP.
    /// </summary>
    public static readonly IReadOnlySet<string> SkipLabels =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Month",
            "Total"
        };

    // ?? Category routing ?????????????????????????????????????????????????????

    /// <summary>
    /// Maps a raw SP label to its display category.
    /// Both short-code and full display-label forms are registered so the
    /// registry works across SP versions.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, ComputedValueCategory> CategoryByKey =
        new Dictionary<string, ComputedValueCategory>(StringComparer.OrdinalIgnoreCase)
        {
            // ?? Income Summary ????????????????????????????????????????????
            // Short codes (legacy SP versions)
            ["GROSINCOME"]   = ComputedValueCategory.IncomeSummary,
            ["NET_INCOME"]   = ComputedValueCategory.IncomeSummary,
            ["ANN_HRA"]      = ComputedValueCategory.IncomeSummary,
            ["ANNUAL_BASIC"] = ComputedValueCategory.IncomeSummary,
            ["SAL_AFT_10"]   = ComputedValueCategory.IncomeSummary,
            ["SAL_BEF_16"]   = ComputedValueCategory.IncomeSummary,
            ["SAL_AFT_16"]   = ComputedValueCategory.IncomeSummary,
            ["OTH_INCOME"]   = ComputedValueCategory.IncomeSummary,
            ["INT_H_LOAN"]   = ComputedValueCategory.IncomeSummary,
            ["TAX_INCOME"]   = ComputedValueCategory.IncomeSummary,
            ["INC_HOU_EN"]   = ComputedValueCategory.IncomeSummary,
            ["HOU_INT_EN"]   = ComputedValueCategory.IncomeSummary,
            ["PRE_SALARY"]   = ComputedValueCategory.IncomeSummary,
            ["PREV_PT"]      = ComputedValueCategory.IncomeSummary,
            ["PREV_IT"]      = ComputedValueCategory.IncomeSummary,
            ["EXM_SEC_10"]   = ComputedValueCategory.IncomeSummary,
            ["DED_VIA_A"]    = ComputedValueCategory.IncomeSummary,
            ["DED_VIA_B"]    = ComputedValueCategory.IncomeSummary,
            ["TOT_DED_VI"]   = ComputedValueCategory.IncomeSummary,
            ["STD_DEDUC"]    = ComputedValueCategory.IncomeSummary,
            ["PROF_TAX"]     = ComputedValueCategory.IncomeSummary,
            ["REBATE_87"]    = ComputedValueCategory.IncomeSummary,
            // Full display labels (current SP)
            ["GROSS INCOME"]                                  = ComputedValueCategory.IncomeSummary,
            ["NET INCOME"]                                    = ComputedValueCategory.IncomeSummary,
            ["HRA RECEIVED"]                                  = ComputedValueCategory.IncomeSummary,
            ["INCOME FROM HOUSE PROPERTY"]                    = ComputedValueCategory.IncomeSummary,
            ["INTEREST PAID ON HOUSING LOAN"]                 = ComputedValueCategory.IncomeSummary,
            ["OTHER INCOME"]                                  = ComputedValueCategory.IncomeSummary,
            ["SALARY AFTER EXEMPTIONS UNDER SECTION 10"]      = ComputedValueCategory.IncomeSummary,
            ["SALARY BEFORE DEDUCTION UNDER SECTION 16"]      = ComputedValueCategory.IncomeSummary,
            ["SALARY AFTER DEDUCTION UNDER SECTION 16"]       = ComputedValueCategory.IncomeSummary,
            ["EXEMPTIONS UNDER SECTION 10"]                   = ComputedValueCategory.IncomeSummary,
            ["DEDUCTION UNDERCHAPTER VI A - A"]               = ComputedValueCategory.IncomeSummary,
            ["DEDUCTION UNDER CHAPTER VI A - B"]              = ComputedValueCategory.IncomeSummary,
            ["TOTAL DEDUCTION UNDER CHAPTER VI A"]            = ComputedValueCategory.IncomeSummary,
            ["STANDARD DEDUCTION"]                            = ComputedValueCategory.IncomeSummary,
            ["PROFESSION TAX"]                                = ComputedValueCategory.IncomeSummary,
            ["REBATE U/S 87A"]                                = ComputedValueCategory.IncomeSummary,
            ["TOTAL TAXABLE INCOME"]                          = ComputedValueCategory.IncomeSummary,
            ["PREVIOUS EMPLOYMENT SALARY"]                    = ComputedValueCategory.IncomeSummary,
            ["PREVIOUS EMPLOYMENT PROF. TAX"]                 = ComputedValueCategory.IncomeSummary,
            ["PREVIOUS EMPLOYMENT IT"]                        = ComputedValueCategory.IncomeSummary,

            // ?? Tax Deductions & Exemptions ???????????????????????????????
            // Short codes
            ["ANNUAL_PF"]   = ComputedValueCategory.TaxDeductions,
            ["ANNUAL_VPF"]  = ComputedValueCategory.TaxDeductions,
            ["PREV_PF"]     = ComputedValueCategory.TaxDeductions,
            ["PEN_80CCC"]   = ComputedValueCategory.TaxDeductions,
            ["INSURANCE"]   = ComputedValueCategory.TaxDeductions,
            ["NSC_CURENT"]  = ComputedValueCategory.TaxDeductions,
            ["NSC_INT"]     = ComputedValueCategory.TaxDeductions,
            ["PPF"]         = ComputedValueCategory.TaxDeductions,
            ["MUTAL_FUND"]  = ComputedValueCategory.TaxDeductions,
            ["ULIP"]        = ComputedValueCategory.TaxDeductions,
            ["TUTION_FEE"]  = ComputedValueCategory.TaxDeductions,
            ["CTD"]         = ComputedValueCategory.TaxDeductions,
            ["FIXED_DEPO"]  = ComputedValueCategory.TaxDeductions,
            ["HOUS_PRINC"]  = ComputedValueCategory.TaxDeductions,
            ["ELSS"]        = ComputedValueCategory.TaxDeductions,
            ["SUK_SAMRDI"]  = ComputedValueCategory.TaxDeductions,
            ["DED80CCD1B"]  = ComputedValueCategory.TaxDeductions,
            ["DED_80CCG"]   = ComputedValueCategory.TaxDeductions,
            ["DED_80D"]     = ComputedValueCategory.TaxDeductions,
            ["DED_80DD"]    = ComputedValueCategory.TaxDeductions,
            ["DED_80E"]     = ComputedValueCategory.TaxDeductions,
            ["DED_80U"]     = ComputedValueCategory.TaxDeductions,
            ["DED_80G"]     = ComputedValueCategory.TaxDeductions,
            ["HRA_EXEMPT"]  = ComputedValueCategory.TaxDeductions,
            ["MEDI_EXEMP"]  = ComputedValueCategory.TaxDeductions,
            ["LEAVE_EXEM"]  = ComputedValueCategory.TaxDeductions,
            ["EXE_10_CON"]  = ComputedValueCategory.TaxDeductions,
            ["SAL_40_50"]   = ComputedValueCategory.TaxDeductions,
            ["RENT_PAID"]   = ComputedValueCategory.TaxDeductions,
            ["SALARY_10"]   = ComputedValueCategory.TaxDeductions,
            ["RENT_NET10"]  = ComputedValueCategory.TaxDeductions,
            // Full display labels
            ["ANNUAL PF"]                                         = ComputedValueCategory.TaxDeductions,
            ["ANNUAL VPF"]                                        = ComputedValueCategory.TaxDeductions,
            ["PREVIOUS EMPLOYMENT PROVIDENT FUND"]                = ComputedValueCategory.TaxDeductions,
            ["PENSION FUND 80 CCC"]                               = ComputedValueCategory.TaxDeductions,
            ["L I C"]                                             = ComputedValueCategory.TaxDeductions,
            ["NSC ACCRUED INTEREST"]                              = ComputedValueCategory.TaxDeductions,
            ["NSC INVESTMENT (CURRENT YEAR)"]                     = ComputedValueCategory.TaxDeductions,
            ["MUTUAL FUND"]                                       = ComputedValueCategory.TaxDeductions,
            ["UNIT LINKED INSURANCE PLAN"]                        = ComputedValueCategory.TaxDeductions,
            ["EDUCATION EXPENSES"]                                = ComputedValueCategory.TaxDeductions,
            ["CUMULATIVE TERM DEPOSIT"]                           = ComputedValueCategory.TaxDeductions,
            ["FIXED TERM DEPOSIT"]                                = ComputedValueCategory.TaxDeductions,
            ["PRINCIPAL ON HOUSING LOAN"]                         = ComputedValueCategory.TaxDeductions,
            ["EQUITY LINKED SAVING SCHEMES"]                      = ComputedValueCategory.TaxDeductions,
            ["SUKANYA SAMRIDDHI SCHEME"]                          = ComputedValueCategory.TaxDeductions,
            ["DEDUCTION UNDER SECTION 80CCD 1B"]                  = ComputedValueCategory.TaxDeductions,
            ["DEDUCTION UNDER 80CCG"]                             = ComputedValueCategory.TaxDeductions,
            ["DEDUCTION UNDER 80D"]                               = ComputedValueCategory.TaxDeductions,
            ["DEDUCTION UNDER 80DD"]                              = ComputedValueCategory.TaxDeductions,
            ["DEDUCTION UNDER 80E ( INTEREST ON EDUCATION LOAN)"] = ComputedValueCategory.TaxDeductions,
            ["DEDUCTION UNDER 80U"]                               = ComputedValueCategory.TaxDeductions,
            ["HRA EXEMPTION"]                                     = ComputedValueCategory.TaxDeductions,
            ["MEDICAL EXEMPTION"]                                 = ComputedValueCategory.TaxDeductions,
            ["LEAVE ENCASHMENT EXEMPTION"]                        = ComputedValueCategory.TaxDeductions,
            ["CONVEYANCE EXEMPTION"]                              = ComputedValueCategory.TaxDeductions,
            ["BASIC OF 40% OR 50%"]                               = ComputedValueCategory.TaxDeductions,
            ["10% OF BASIC"]                                      = ComputedValueCategory.TaxDeductions,
            ["RENT PAID"]                                         = ComputedValueCategory.TaxDeductions,
            ["RENT PAID - 10% OF BASIC"]                          = ComputedValueCategory.TaxDeductions,

            // ?? Annual Tax Computation ????????????????????????????????????
            // Short codes
            ["TAX_ON_IN"]  = ComputedValueCategory.AnnualComputation,
            ["SURCHARGE"]  = ComputedValueCategory.AnnualComputation,
            ["CESS"]       = ComputedValueCategory.AnnualComputation,
            ["ANN_TAX"]    = ComputedValueCategory.AnnualComputation,
            ["TAX_DEDUCT"] = ComputedValueCategory.AnnualComputation,
            ["NET_TAX"]    = ComputedValueCategory.AnnualComputation,
            // Full display labels
            ["TAX ON TAXABLE INCOME"]  = ComputedValueCategory.AnnualComputation,
            ["EDUCATIONAL CESS  4%"]   = ComputedValueCategory.AnnualComputation,
            ["EDUCATIONAL CESS 4%"]    = ComputedValueCategory.AnnualComputation,
            ["ANNUAL TAX LIABILITY"]   = ComputedValueCategory.AnnualComputation,
            ["TAX DEDUCTED TILL DATE"] = ComputedValueCategory.AnnualComputation,
            ["NET TAX DEDUCTIBLE"]     = ComputedValueCategory.AnnualComputation,

            // ?? Monthly Breakdown (financial year Apr ? Mar) ??????????????
            ["APR"]       = ComputedValueCategory.MonthlyBreakdown,
            ["APRIL"]     = ComputedValueCategory.MonthlyBreakdown,
            ["MAY"]       = ComputedValueCategory.MonthlyBreakdown,
            ["JUN"]       = ComputedValueCategory.MonthlyBreakdown,
            ["JUNE"]      = ComputedValueCategory.MonthlyBreakdown,
            ["JUL"]       = ComputedValueCategory.MonthlyBreakdown,
            ["JULY"]      = ComputedValueCategory.MonthlyBreakdown,
            ["AUG"]       = ComputedValueCategory.MonthlyBreakdown,
            ["AUGUST"]    = ComputedValueCategory.MonthlyBreakdown,
            ["SEP"]       = ComputedValueCategory.MonthlyBreakdown,
            ["SEPT"]      = ComputedValueCategory.MonthlyBreakdown,
            ["SEPTEMBER"] = ComputedValueCategory.MonthlyBreakdown,
            ["OCT"]       = ComputedValueCategory.MonthlyBreakdown,
            ["OCTOBER"]   = ComputedValueCategory.MonthlyBreakdown,
            ["NOV"]       = ComputedValueCategory.MonthlyBreakdown,
            ["NOVEMBER"]  = ComputedValueCategory.MonthlyBreakdown,
            ["DEC"]       = ComputedValueCategory.MonthlyBreakdown,
            ["DECEMBER"]  = ComputedValueCategory.MonthlyBreakdown,
            ["JAN"]       = ComputedValueCategory.MonthlyBreakdown,
            ["JANUARY"]   = ComputedValueCategory.MonthlyBreakdown,
            ["FEB"]       = ComputedValueCategory.MonthlyBreakdown,
            ["FEBRUARY"]  = ComputedValueCategory.MonthlyBreakdown,
            ["MAR"]       = ComputedValueCategory.MonthlyBreakdown,
            ["MARCH"]     = ComputedValueCategory.MonthlyBreakdown
        };

    // ?? Month metadata ???????????????????????????????????????????????????????

    /// <summary>
    /// Canonical short display name for each month key (e.g. "APR" ? "Apr").
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> MonthDisplayName =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["APR"] = "Apr", ["APRIL"]     = "Apr",
            ["MAY"] = "May",
            ["JUN"] = "Jun", ["JUNE"]      = "Jun",
            ["JUL"] = "Jul", ["JULY"]      = "Jul",
            ["AUG"] = "Aug", ["AUGUST"]    = "Aug",
            ["SEP"] = "Sep", ["SEPT"]      = "Sep", ["SEPTEMBER"] = "Sep",
            ["OCT"] = "Oct", ["OCTOBER"]   = "Oct",
            ["NOV"] = "Nov", ["NOVEMBER"]  = "Nov",
            ["DEC"] = "Dec", ["DECEMBER"]  = "Dec",
            ["JAN"] = "Jan", ["JANUARY"]   = "Jan",
            ["FEB"] = "Feb", ["FEBRUARY"]  = "Feb",
            ["MAR"] = "Mar", ["MARCH"]     = "Mar"
        };

    /// <summary>
    /// Financial-year sort position for each month key (Apr = 0 … Mar = 11).
    /// </summary>
    public static readonly IReadOnlyDictionary<string, int> MonthSortOrder =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["APR"] = 0,  ["APRIL"]     = 0,
            ["MAY"] = 1,
            ["JUN"] = 2,  ["JUNE"]      = 2,
            ["JUL"] = 3,  ["JULY"]      = 3,
            ["AUG"] = 4,  ["AUGUST"]    = 4,
            ["SEP"] = 5,  ["SEPT"]      = 5, ["SEPTEMBER"] = 5,
            ["OCT"] = 6,  ["OCTOBER"]   = 6,
            ["NOV"] = 7,  ["NOVEMBER"]  = 7,
            ["DEC"] = 8,  ["DECEMBER"]  = 8,
            ["JAN"] = 9,  ["JANUARY"]   = 9,
            ["FEB"] = 10, ["FEBRUARY"]  = 10,
            ["MAR"] = 11, ["MARCH"]     = 11
        };

    /// <summary>
    /// Resolves the display category for a raw SP label.
    /// The key is trimmed and upper-cased before lookup so that SP values such as
    /// "apr", " APR ", and "APR" all resolve correctly.
    /// Returns <see cref="ComputedValueCategory.Unknown"/> for keys that are not
    /// registered — callers should log a warning and render the value in a visible
    /// fallback panel rather than silently dropping it.
    /// </summary>
    public static ComputedValueCategory Resolve(string? key)
    {
        var normalised = key?.Trim().ToUpperInvariant() ?? string.Empty;
        return CategoryByKey.TryGetValue(normalised, out var category)
            ? category
            : ComputedValueCategory.Unknown;
    }
}
