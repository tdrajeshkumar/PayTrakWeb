using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Business.Services;

namespace PayTrakWeb.ParityTests.Utilities;

/// <summary>
/// Purpose:
/// These tests protect the validated legacy section grouping and ordering rules used by Utilities -> Tax Sheet.
/// Do not relax these expectations without stronger legacy SQL evidence.
/// </summary>
public sealed class TaxSheetSectionBuilderParityTests
{
    [Fact]
    public void BuildSections_groups_known_tax_fields_into_legacy_named_sections()
    {
        var builder = new TaxSheetSectionBuilder();
        IReadOnlyList<TaxHeaderMetadataDto> metadata =
        [
            new TaxHeaderMetadataDto { Key = "PRE_SALARY", DisplayLabel = "PRE_SALARY", Order = 1, VisibleInTaxSheet = true, SectionKey = "tax-summary" },
            new TaxHeaderMetadataDto { Key = "ANN_HRA", DisplayLabel = "ANN_HRA", Order = 2, VisibleInTaxSheet = true, SectionKey = "hra-exemptions" },
            new TaxHeaderMetadataDto { Key = "PPF", DisplayLabel = "PPF", Order = 3, VisibleInTaxSheet = true, SectionKey = "deduction-80c" },
            new TaxHeaderMetadataDto { Key = "DED_80D", DisplayLabel = "DED_80D", Order = 4, VisibleInTaxSheet = true, SectionKey = "other-deductions" }
        ];

        var preview = new TaxSheetPreviewDto
        {
            Sections =
            [
                new TaxSheetSectionDto
                {
                    Key = "tax-summary",
                    Fields = [new TaxSheetFieldDto { Key = "PRE_SALARY", Label = "Previous Salary", Amount = 100m }]
                },
                new TaxSheetSectionDto
                {
                    Key = "hra-exemptions",
                    Fields = [new TaxSheetFieldDto { Key = "ANN_HRA", Label = "Annual HRA", Amount = 200m }]
                },
                new TaxSheetSectionDto
                {
                    Key = "deduction-80c",
                    Fields = [new TaxSheetFieldDto { Key = "PPF", Label = "PPF", Amount = 300m }]
                },
                new TaxSheetSectionDto
                {
                    Key = "other-deductions",
                    Fields = [new TaxSheetFieldDto { Key = "DED_80D", Label = "80D", Amount = 400m }]
                }
            ]
        };

        var sections = builder.BuildSections(metadata, preview);

        Assert.Collection(sections,
            section => Assert.Equal("Tax Summary", section.Title),
            section => Assert.Equal("HRA Exemptions", section.Title),
            section => Assert.Equal("Deductions U/S 80C", section.Title),
            section => Assert.Equal("Other Deductions", section.Title));
    }

    [Fact]
    public void BuildSections_orders_fields_by_metadata_sequence()
    {
        var builder = new TaxSheetSectionBuilder();
        IReadOnlyList<TaxHeaderMetadataDto> metadata =
        [
            new TaxHeaderMetadataDto { Key = "NET_TAX", DisplayLabel = "NET_TAX", Order = 20, VisibleInTaxSheet = true, SectionKey = "tax-summary" },
            new TaxHeaderMetadataDto { Key = "PRE_SALARY", DisplayLabel = "PRE_SALARY", Order = 1, VisibleInTaxSheet = true, SectionKey = "tax-summary" }
        ];

        var preview = new TaxSheetPreviewDto
        {
            Sections =
            [
                new TaxSheetSectionDto
                {
                    Key = "tax-summary",
                    Fields =
                    [
                        new TaxSheetFieldDto { Key = "NET_TAX", Label = "Net Tax", Amount = 200m },
                        new TaxSheetFieldDto { Key = "PRE_SALARY", Label = "Previous Salary", Amount = 100m }
                    ]
                }
            ]
        };

        var sections = builder.BuildSections(metadata, preview);

        Assert.Single(sections);
        Assert.Collection(sections[0].Fields,
            field => Assert.Equal("PRE_SALARY", field.Key),
            field => Assert.Equal("NET_TAX", field.Key));
    }
}
