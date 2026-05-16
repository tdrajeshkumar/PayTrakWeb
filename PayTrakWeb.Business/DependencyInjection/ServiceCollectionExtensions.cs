using Microsoft.Extensions.DependencyInjection;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Services;
using PayTrakWeb.Business.Services.Transactions;
using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddSingleton(new PayrollModeConfiguration
        {
            Mode = SalaryProcessingMode.FixedEarning,
            ComponentTypeId = 2,
            CalculationTypeId = 1,
            RetrieveStoredProcedure = "USPGetSalaryDetailFixed",
            RetrieveAllStoredProcedure = "USPGetSalaryDetailFixedAllEmployee",
            SourceTableName = "EmpFixedSalaryMaster",
            AllowSelection = true,
            IsSelectionMandatory = true,
            EnableLoad = true,
            PersistSelectionSeparately = true,
            AllowNegative = false,
            EnableValueEditing = true,
            EnableBulkPaste = false,
            IsMasterModule = true
        });
        services.AddSingleton(new PayrollModeConfiguration
        {
            Mode = SalaryProcessingMode.FixedDeduction,
            ComponentTypeId = 1,
            CalculationTypeId = 1,
            RetrieveStoredProcedure = "USPGetSalaryDetailFixed",
            RetrieveAllStoredProcedure = "USPGetSalaryDetailFixedAllEmployee",
            SourceTableName = "EmpFixedSalaryMaster",
            AllowSelection = true,
            IsSelectionMandatory = true,
            EnableLoad = true,
            PersistSelectionSeparately = true,
            AllowNegative = false,
            EnableValueEditing = true,
            EnableBulkPaste = false,
            IsMasterModule = true
        });
        services.AddSingleton(new PayrollModeConfiguration
        {
            Mode = SalaryProcessingMode.FixedOther,
            ComponentTypeId = 3,
            CalculationTypeId = 1,
            RetrieveStoredProcedure = "USPGetSalaryDetailFixed",
            RetrieveAllStoredProcedure = "USPGetSalaryDetailFixedAllEmployee",
            SourceTableName = "EmpFixedSalaryMaster",
            AllowSelection = true,
            IsSelectionMandatory = true,
            EnableLoad = true,
            PersistSelectionSeparately = true,
            AllowNegative = false,
            EnableValueEditing = true,
            EnableBulkPaste = false,
            IsMasterModule = true
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.VariableEarning,
            Title = "Salary Details Variable Earnings",
            ComponentTypeId = 2,
            CalculationTypeId = 3,
            DataSourceKind = TransactionDataSourceKind.SalaryDetails,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = true,
            SupportsGridSave = true,
            VariableTableName = "VariableEarning"
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.VariableDeduction,
            Title = "Salary Details Variable Deductions",
            ComponentTypeId = 1,
            CalculationTypeId = 3,
            DataSourceKind = TransactionDataSourceKind.SalaryDetails,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = true,
            SupportsGridSave = true,
            VariableTableName = "VariableDeduction"
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.VariableOthers,
            Title = "Salary Details Variable Others",
            ComponentTypeId = 3,
            CalculationTypeId = 3,
            DataSourceKind = TransactionDataSourceKind.SalaryDetails,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = true,
            SupportsGridSave = true,
            VariableTableName = "VariableOthers"
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.AdjustmentEarning,
            Title = "Adjustment Entry Earnings",
            ComponentTypeId = 2,
            CalculationTypeId = 0,
            DataSourceKind = TransactionDataSourceKind.AdjustmentEntry,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = false,
            SupportsGridSave = false
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.AdjustmentDeduction,
            Title = "Adjustment Entry Deductions",
            ComponentTypeId = 1,
            CalculationTypeId = 0,
            DataSourceKind = TransactionDataSourceKind.AdjustmentEntry,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = false,
            SupportsGridSave = false
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.AdjustmentOthers,
            Title = "Adjustment Entry Others",
            ComponentTypeId = 3,
            CalculationTypeId = 0,
            DataSourceKind = TransactionDataSourceKind.AdjustmentEntry,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = false,
            SupportsGridSave = false
        });
        services.AddSingleton<IPayrollModeResolver, PayrollModeResolver>();
        services.AddScoped<ITransactionModuleResolver, TransactionModuleResolver>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ISlabService, SlabService>();
        services.AddScoped<IPayGroupService, PayGroupService>();
        services.AddScoped<IComponentMasterService, ComponentMasterService>();
        services.AddScoped<ITaxComponentService, TaxComponentService>();
        services.AddScoped<ISalaryDetailService, SalaryDetailService>();
        services.AddScoped<ITransactionEmployeeService, TransactionEmployeeService>();
        services.AddScoped<ITransactionWorkspaceService, TransactionWorkspaceService>();
        services.AddScoped<ITransactionSelectionService, TransactionSelectionService>();
        services.AddScoped<ITransactionRetrievalStrategy, SalaryDetailsRetrievalStrategy>();
        services.AddScoped<ITransactionGridBuilder, TransactionGridBuilder>();
        services.AddScoped<ITransactionGridIdentityProvider, TransactionGridIdentityProvider>();
        services.AddScoped<ITransactionSaveStrategy, SalaryDetailsSaveStrategy>();
        services.AddScoped<ITransactionSaveValidator, TransactionSaveValidator>();
        services.AddScoped<ITransactionSaveService, TransactionSaveService>();
        return services;
    }
}
