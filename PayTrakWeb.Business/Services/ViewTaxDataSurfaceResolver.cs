using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Services;

public sealed class ViewTaxDataSurfaceResolver : IViewTaxDataSurfaceResolver
{
    public ViewTaxResolutionResult Resolve(ViewTaxResolutionRequest request)
    {
        if (request.PayGroupId <= 0)
        {
            return Validation("Select a pay group before opening tax data.");
        }

        if (request.WageMonth is < 1 or > 12)
        {
            return Validation("Select a valid month before opening tax data.");
        }

        if (request.WageYear is < 2000 or > 2100)
        {
            return Validation("Select a valid year before opening tax data.");
        }

        if (string.IsNullOrWhiteSpace(request.SelectedEmployeeCode))
        {
            return new ViewTaxResolutionResult
            {
                Status = ViewTaxResolutionStatus.FilterMode,
                Mode = ViewTaxResolutionMode.Filter,
                SurfaceKind = ViewTaxSurfaceKind.Unknown,
                ValidationMessage = "Select exactly one employee to open tax data.",
                IsLegacyEquivalent = true
            };
        }

        return new ViewTaxResolutionResult
        {
            Status = ViewTaxResolutionStatus.Success,
            Mode = ViewTaxResolutionMode.Execute,
            SurfaceKind = ViewTaxSurfaceKind.TaxDataSharedHost,
            ModuleKey = "tax-data",
            SelectedEmployeeCode = request.SelectedEmployeeCode.Trim(),
            FinancialYear = ResolveFinancialYear(request.WageMonth, request.WageYear),
            IsLegacyEquivalent = true
        };
    }

    private static ViewTaxResolutionResult Validation(string message)
    {
        return new ViewTaxResolutionResult
        {
            Status = ViewTaxResolutionStatus.ValidationError,
            Mode = ViewTaxResolutionMode.Filter,
            SurfaceKind = ViewTaxSurfaceKind.Unknown,
            ValidationMessage = message
        };
    }

    private static int ResolveFinancialYear(int wageMonth, int wageYear)
    {
        return wageMonth >= 4 ? wageYear : wageYear - 1;
    }
}
