using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface IViewSalaryDataSurfaceResolver
{
    ViewSalaryResolutionResult Resolve(ViewSalaryResolutionRequest request);
}
