using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Business.Services;

namespace PayTrakWeb.ParityTests.Utilities;

/// <summary>
/// Purpose:
/// These tests protect validated legacy routing behavior for Utilities -> View Salary Data.
/// Do not change expected mappings without new legacy authority evidence.
/// </summary>
public sealed class ViewSalaryDataSurfaceResolverParityTests
{
    public static TheoryData<int, int, ViewSalaryResolutionStatus, ViewSalarySurfaceKind, string?> Cases => new()
    {
        { 2, 1, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.FixedSalaryDetail, "fixed-earning" },
        { 1, 1, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.FixedSalaryDetail, "fixed-deduction" },
        { 3, 1, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.FixedSalaryDetail, "fixed-other" },
        { 2, 3, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.VariableTransactionWorkspace, "variable-earning" },
        { 1, 3, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.VariableTransactionWorkspace, "variable-deduction" },
        { 3, 3, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.VariableTransactionWorkspace, "variable-other" },
        { 2, 2, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.FormulaSharedHost, "formula-earning" },
        { 1, 2, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.FormulaSharedHost, "formula-deduction" },
        { 3, 2, ViewSalaryResolutionStatus.Success, ViewSalarySurfaceKind.FormulaSharedHost, "formula-other" },
        { 0, 0, ViewSalaryResolutionStatus.FilterMode, ViewSalarySurfaceKind.Unknown, null },
        { 2, 0, ViewSalaryResolutionStatus.FilterMode, ViewSalarySurfaceKind.Unknown, null },
        { 0, 1, ViewSalaryResolutionStatus.FilterMode, ViewSalarySurfaceKind.Unknown, null }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Resolve_maps_salary_filters_to_expected_surface(
        int componentTypeId,
        int calculationTypeId,
        ViewSalaryResolutionStatus expectedStatus,
        ViewSalarySurfaceKind expectedSurfaceKind,
        string? expectedModuleKey)
    {
        var resolver = new ViewSalaryDataSurfaceResolver();
        var request = new ViewSalaryResolutionRequest
        {
            PayGroupId = 4,
            ComponentTypeId = componentTypeId,
            CalculationTypeId = calculationTypeId,
            WagePeriodFrom = new DateTime(2026, 4, 1),
            WagePeriodTo = new DateTime(2026, 4, 30)
        };

        var result = resolver.Resolve(request);

        Assert.Equal(expectedStatus, result.Status);
        Assert.Equal(expectedSurfaceKind, result.SurfaceKind);
        Assert.Equal(expectedModuleKey, result.ModuleKey);
    }

    [Fact]
    public void Resolve_returns_validation_error_when_pay_group_is_missing()
    {
        var resolver = new ViewSalaryDataSurfaceResolver();
        var request = new ViewSalaryResolutionRequest
        {
            PayGroupId = 0,
            ComponentTypeId = 2,
            CalculationTypeId = 1,
            WagePeriodFrom = new DateTime(2026, 4, 1),
            WagePeriodTo = new DateTime(2026, 4, 30)
        };

        var result = resolver.Resolve(request);

        Assert.Equal(ViewSalaryResolutionStatus.ValidationError, result.Status);
        Assert.Equal(ViewSalaryResolutionMode.Filter, result.Mode);
        Assert.Equal(ViewSalarySurfaceKind.Unknown, result.SurfaceKind);
    }
}
