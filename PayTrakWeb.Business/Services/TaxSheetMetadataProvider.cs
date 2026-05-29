using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class TaxSheetMetadataProvider : ITaxSheetMetadataProvider
{
    public static readonly IReadOnlyDictionary<string, string> SectionMap =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["PRE_SALARY"] = "tax-summary",
            ["PREV_PT"] = "tax-summary",
            ["INC_HOU_EN"] = "tax-summary",
            ["HOU_INT_EN"] = "tax-summary",
            ["PREV_IT"] = "tax-summary",
            ["GROSINCOME"] = "tax-summary",
            ["EXM_SEC_10"] = "tax-summary",
            ["SAL_AFT_10"] = "tax-summary",
            ["SAL_BEF_16"] = "tax-summary",
            ["PROF_TAX"] = "tax-summary",
            ["SAL_AFT_16"] = "tax-summary",
            ["OTH_INCOME"] = "tax-summary",
            ["INT_H_LOAN"] = "tax-summary",
            ["NET_INCOME"] = "tax-summary",
            ["DED_VIA_A"] = "tax-summary",
            ["DED_VIA_B"] = "tax-summary",
            ["TOT_DED_VI"] = "tax-summary",
            ["TAX_INCOME"] = "tax-summary",
            ["TAX_ON_IN"] = "tax-summary",
            ["SURCHARGE"] = "tax-summary",
            ["CESS"] = "tax-summary",
            ["ANN_TAX"] = "tax-summary",
            ["TAX_DEDUCT"] = "tax-summary",
            ["NET_TAX"] = "tax-summary",
            ["REBATE_87"] = "tax-summary",
            ["STD_DEDUC"] = "tax-summary",
            ["ANN_HRA"] = "hra-exemptions",
            ["SAL_40_50"] = "hra-exemptions",
            ["RENT_PAID"] = "hra-exemptions",
            ["SALARY_10"] = "hra-exemptions",
            ["RENT_NET10"] = "hra-exemptions",
            ["HRA_EXEMPT"] = "hra-exemptions",
            ["MEDI_EXEMP"] = "hra-exemptions",
            ["LEAVE_EXEM"] = "hra-exemptions",
            ["EXE_10_CON"] = "hra-exemptions",
            ["PREV_PF"] = "deduction-80c",
            ["PEN_80CCC"] = "deduction-80c",
            ["INSURANCE"] = "deduction-80c",
            ["NSC_CURENT"] = "deduction-80c",
            ["NSC_INT"] = "deduction-80c",
            ["PPF"] = "deduction-80c",
            ["MUTAL_FUND"] = "deduction-80c",
            ["ULIP"] = "deduction-80c",
            ["TUTION_FEE"] = "deduction-80c",
            ["CTD"] = "deduction-80c",
            ["FIXED_DEPO"] = "deduction-80c",
            ["HOUS_PRINC"] = "deduction-80c",
            ["ELSS"] = "deduction-80c",
            ["SUK_SAMRDI"] = "deduction-80c",
            ["ANNUAL_PF"] = "deduction-80c",
            ["ANNUAL_VPF"] = "deduction-80c",
            ["DED80CCD1B"] = "deduction-80c",
            ["DED_80CCG"] = "other-deductions",
            ["DED_80D"] = "other-deductions",
            ["DED_80DD"] = "other-deductions",
            ["DED_80E"] = "other-deductions",
            ["DED_80U"] = "other-deductions",
            ["DED_80G"] = "other-deductions"
        };

    private readonly IUtilitiesTaxSheetWorkspaceRepository _repository;

    public TaxSheetMetadataProvider(IUtilitiesTaxSheetWorkspaceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<TaxHeaderMetadataDto>> GetMetadataAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var records = await _repository.GetTaxHeaderMetadataAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(record => new TaxHeaderMetadataDto
        {
            Key = record.ShortName,
            DisplayLabel = record.ShortName,
            ComponentType = record.ComponentType,
            Order = Convert.ToInt32(decimal.Truncate(record.SequenceOrder)),
            VisibleInTaxSheet = record.TaxSheet,
            IsOneTime = record.OneTimeTax,
            IsArrear = record.TaxArrear,
            SectionKey = ResolveSectionKey(record.ShortName)
        }).ToList();
    }

    public static string ResolveSectionKey(string key)
    {
        return SectionMap.TryGetValue(key ?? string.Empty, out var sectionKey)
            ? sectionKey
            : "computed-values";
    }
}
