using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Repositories;
using PayTrakWeb.Data.Repositories.Legacy;

namespace PayTrakWeb.Data.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DataAccessOptions>(configuration.GetSection(DataAccessOptions.SectionName));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ISlabRepository, SlabRepository>();
        services.AddScoped<IPayGroupRepository, PayGroupRepository>();
        services.AddScoped<IComponentMasterRepository, ComponentMasterRepository>();
        services.AddScoped<ITaxComponentRepository, TaxComponentRepository>();
        services.AddScoped<ISalaryDetailRepository, SalaryDetailRepository>();
        services.AddScoped<ICommonRepository, CommonRepository>();
        services.AddScoped<ITransactionEmployeeRepository, TransactionEmployeeRepository>();
        services.AddScoped<ITransactionSelectionRepository, TransactionSelectionRepository>();
        services.AddScoped<ITransactionComponentRepository, TransactionComponentRepository>();
        services.AddScoped<ITransactionGridRepository, TransactionGridRepository>();
        services.AddScoped<ITransactionSaveRepository, TransactionSaveRepository>();
        return services;
    }
}
