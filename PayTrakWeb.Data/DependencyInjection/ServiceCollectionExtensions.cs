using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Repositories;

namespace PayTrakWeb.Data.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DataAccessOptions>(configuration.GetSection(DataAccessOptions.SectionName));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        return services;
    }
}
