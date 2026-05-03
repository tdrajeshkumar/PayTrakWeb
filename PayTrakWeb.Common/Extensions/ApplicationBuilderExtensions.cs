using Microsoft.AspNetCore.Builder;
using PayTrakWeb.Common.Middleware;

namespace PayTrakWeb.Common.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder applicationBuilder)
    {
        return applicationBuilder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
