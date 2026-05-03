using Microsoft.Extensions.DependencyInjection;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Services;

namespace PayTrakWeb.Business.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        return services;
    }
}
