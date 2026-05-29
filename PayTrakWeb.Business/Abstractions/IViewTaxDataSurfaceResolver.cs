using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface IViewTaxDataSurfaceResolver
{
    ViewTaxResolutionResult Resolve(ViewTaxResolutionRequest request);
}
