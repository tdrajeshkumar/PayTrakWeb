using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Business.Services;

namespace PayTrakWeb.ParityTests.Utilities;

/// <summary>
/// Purpose:
/// These tests protect validated legacy routing behavior for Utilities -> View Tax Data.
/// Do not change expected mappings without new legacy authority evidence.
/// </summary>
public sealed class ViewTaxDataSurfaceResolverParityTests
{
    [Fact]
    public void Resolve_returns_validation_error_when_pay_group_is_missing()
    {
        var resolver = new ViewTaxDataSurfaceResolver();
        var request = new ViewTaxResolutionRequest
        {
            PayGroupId = 0,
            WageMonth = 4,
            WageYear = 2026,
            SelectedEmployeeCode = "E0001"
        };

        var result = resolver.Resolve(request);

        Assert.Equal(ViewTaxResolutionStatus.ValidationError, result.Status);
        Assert.Equal(ViewTaxResolutionMode.Filter, result.Mode);
        Assert.Equal(ViewTaxSurfaceKind.Unknown, result.SurfaceKind);
    }

    [Fact]
    public void Resolve_returns_filter_mode_when_employee_is_not_selected()
    {
        var resolver = new ViewTaxDataSurfaceResolver();
        var request = new ViewTaxResolutionRequest
        {
            PayGroupId = 4,
            WageMonth = 4,
            WageYear = 2026,
            SelectedEmployeeCode = string.Empty
        };

        var result = resolver.Resolve(request);

        Assert.Equal(ViewTaxResolutionStatus.FilterMode, result.Status);
        Assert.Equal(ViewTaxResolutionMode.Filter, result.Mode);
        Assert.Equal(ViewTaxSurfaceKind.Unknown, result.SurfaceKind);
    }

    [Theory]
    [InlineData(4, 2026, 2026)]
    [InlineData(1, 2026, 2025)]
    public void Resolve_maps_single_employee_to_tax_shared_host_with_expected_financial_year(
        int wageMonth,
        int wageYear,
        int expectedFinancialYear)
    {
        var resolver = new ViewTaxDataSurfaceResolver();
        var request = new ViewTaxResolutionRequest
        {
            PayGroupId = 4,
            WageMonth = wageMonth,
            WageYear = wageYear,
            SelectedEmployeeCode = "E0001"
        };

        var result = resolver.Resolve(request);

        Assert.Equal(ViewTaxResolutionStatus.Success, result.Status);
        Assert.Equal(ViewTaxResolutionMode.Execute, result.Mode);
        Assert.Equal(ViewTaxSurfaceKind.TaxDataSharedHost, result.SurfaceKind);
        Assert.Equal("tax-data", result.ModuleKey);
        Assert.Equal(expectedFinancialYear, result.FinancialYear);
    }
}
