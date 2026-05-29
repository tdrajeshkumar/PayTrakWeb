using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Services;

public sealed class ViewSalaryDataSurfaceResolver : IViewSalaryDataSurfaceResolver
{
    public ViewSalaryResolutionResult Resolve(ViewSalaryResolutionRequest request)
    {
        if (request.PayGroupId <= 0)
        {
            return Validation("Select a pay group before opening salary data.");
        }

        if (request.ComponentTypeId < 0 || request.CalculationTypeId < 0)
        {
            return ResolutionError("Unknown salary data filter values were supplied.");
        }

        if (request.ComponentTypeId == 0 || request.CalculationTypeId == 0)
        {
            return new ViewSalaryResolutionResult
            {
                Status = ViewSalaryResolutionStatus.FilterMode,
                Mode = ViewSalaryResolutionMode.Filter,
                SurfaceKind = ViewSalarySurfaceKind.Unknown,
                ValidationMessage = "Select both component type and calculation type to open a salary data surface.",
                IsLegacyEquivalent = true
            };
        }

        if (request.CalculationTypeId == 2)
        {
            return Success(
                ViewSalarySurfaceKind.FormulaSharedHost,
                ModuleKeyForFormula(request.ComponentTypeId),
                request.ComponentTypeId,
                2);
        }

        return (request.CalculationTypeId, request.ComponentTypeId) switch
        {
            (1, 2) => Success(ViewSalarySurfaceKind.FixedSalaryDetail, "fixed-earning", 2, 1),
            (1, 1) => Success(ViewSalarySurfaceKind.FixedSalaryDetail, "fixed-deduction", 1, 1),
            (1, 3) => Success(ViewSalarySurfaceKind.FixedSalaryDetail, "fixed-other", 3, 1),
            (3, 2) => Success(ViewSalarySurfaceKind.VariableTransactionWorkspace, "variable-earning", 2, 3),
            (3, 1) => Success(ViewSalarySurfaceKind.VariableTransactionWorkspace, "variable-deduction", 1, 3),
            (3, 3) => Success(ViewSalarySurfaceKind.VariableTransactionWorkspace, "variable-other", 3, 3),
            _ => ResolutionError("No salary data surface rule matches the selected filters.")
        };
    }

    private static ViewSalaryResolutionResult Success(
        ViewSalarySurfaceKind surfaceKind,
        string moduleKey,
        int componentTypeId,
        int calculationTypeId)
    {
        return new ViewSalaryResolutionResult
        {
            Status = ViewSalaryResolutionStatus.Success,
            Mode = ViewSalaryResolutionMode.Execute,
            SurfaceKind = surfaceKind,
            ModuleKey = moduleKey,
            ComponentTypeId = componentTypeId,
            CalculationTypeId = calculationTypeId,
            IsLegacyEquivalent = true
        };
    }

    private static ViewSalaryResolutionResult Validation(string message)
    {
        return new ViewSalaryResolutionResult
        {
            Status = ViewSalaryResolutionStatus.ValidationError,
            Mode = ViewSalaryResolutionMode.Filter,
            SurfaceKind = ViewSalarySurfaceKind.Unknown,
            ValidationMessage = message
        };
    }

    private static ViewSalaryResolutionResult ResolutionError(string message)
    {
        return new ViewSalaryResolutionResult
        {
            Status = ViewSalaryResolutionStatus.ResolutionError,
            Mode = ViewSalaryResolutionMode.Filter,
            SurfaceKind = ViewSalarySurfaceKind.Unknown,
            ValidationMessage = message
        };
    }

    private static string ModuleKeyForFormula(int componentTypeId)
    {
        return componentTypeId switch
        {
            2 => "formula-earning",
            1 => "formula-deduction",
            3 => "formula-other",
            _ => "formula-shared"
        };
    }
}
