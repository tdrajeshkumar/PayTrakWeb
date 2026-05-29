using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Abstractions.Common;
using PayTrakWeb.Data.Abstractions.Adjustments;
using PayTrakWeb.Data.Abstractions.ConfirmProcess;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Abstractions.Processing;
using PayTrakWeb.Data.Abstractions.Reconciliation;
using PayTrakWeb.Data.Abstractions.RevokeProcess;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Abstractions.Utilities;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Repositories.Adjustments;
using PayTrakWeb.Data.Repositories.ConfirmProcess;
using PayTrakWeb.Data.Repositories;
using PayTrakWeb.Data.Repositories.Common;
using PayTrakWeb.Data.Repositories.Imports;
using PayTrakWeb.Data.Repositories.Legacy;
using PayTrakWeb.Data.Repositories.Processing;
using PayTrakWeb.Data.Repositories.Reconciliation;
using PayTrakWeb.Data.Repositories.RevokeProcess;
using PayTrakWeb.Data.Repositories.Transactions;
using PayTrakWeb.Data.Repositories.Utilities;

namespace PayTrakWeb.Data.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DataAccessOptions>(configuration.GetSection(DataAccessOptions.SectionName));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEmployeeLookupRepository, EmployeeLookupRepository>();
        services.AddScoped<IEmployeeSearchRepository, EmployeeSearchRepository>();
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
        services.AddScoped<IAdjustmentRepository, AdjustmentRepository>();
        services.AddScoped<IAdjustmentLedgerRepository, AdjustmentLedgerRepository>();
        services.AddScoped<IManualAdjustmentRepository, ManualAdjustmentRepository>();
        services.AddScoped<IAdjustmentWorkflowAuditRepository, AdjustmentWorkflowAuditRepository>();
        services.AddScoped<ITransactionSaveRepository, TransactionSaveRepository>();
        services.AddScoped<IImportSessionRepository, ImportSessionRepository>();
        services.AddScoped<IImportWorkbookVersionRepository, ImportWorkbookVersionRepository>();
        services.AddScoped<IImportAuditRepository, ImportAuditRepository>();
        services.AddScoped<IImportWorkflowDefinitionRepository, ImportWorkflowDefinitionRepository>();
        services.AddScoped<IMasterImportSessionContextRepository, MasterImportSessionContextRepository>();
        services.AddScoped<IMasterImportStageRepository, MasterImportStageRepository>();
        services.AddScoped<IMasterImportCommitRepository, MasterImportCommitRepository>();
        services.AddScoped<IEmployeeImportStageRepository, EmployeeImportStageRepository>();
        services.AddScoped<IPairedImportStageRepository, PairedImportStageRepository>();
        services.AddScoped<ILeaveReimbursementImportStageRepository, LeaveReimbursementImportStageRepository>();
        services.AddScoped<ILeaveReimbursementImportRepository, LeaveReimbursementImportRepository>();
        services.AddScoped<IAdjustmentComponentRepository, AdjustmentComponentRepository>();
        services.AddScoped<IAdjustmentImportCommitRepository, AdjustmentImportCommitRepository>();
        services.AddScoped<IAdjustmentImportReferenceRepository, AdjustmentImportReferenceRepository>();
        services.AddScoped<IAdjustmentImportStageRepository, AdjustmentImportStageRepository>();
        services.AddScoped<IFixedSalaryImportStagingRepository, FixedSalaryImportStagingRepository>();
        services.AddScoped<IFixedSalaryImportMetadataRepository, FixedSalaryImportMetadataRepository>();
        services.AddScoped<IFixedSalaryImportCommitRepository, FixedSalaryImportCommitRepository>();
        services.AddScoped<IReconciliationRepository, ReconciliationRepository>();
        services.AddScoped<IPayrollProcessRepository, PayrollProcessRepository>();
        services.AddScoped<IProcessStatusRepository, ProcessStatusRepository>();
        services.AddScoped<IConfirmProcessRepository, ConfirmProcessRepository>();
        services.AddScoped<IRevokeProcessRepository, RevokeProcessRepository>();
        services.AddScoped<ILeaveEntryRepository, LeaveEntryRepository>();
        services.AddScoped<IDeclarationEntryRepository, DeclarationEntryRepository>();
        services.AddScoped<ITaxWorkspaceRepository, TaxWorkspaceRepository>();
        services.AddScoped<IPaySheetHeaderSettingRepository, PaySheetHeaderSettingRepository>();
        services.AddScoped<ITaxSheetHeaderSettingRepository, TaxSheetHeaderSettingRepository>();
        services.AddScoped<IUtilitiesTaxSheetWorkspaceRepository, UtilitiesTaxSheetWorkspaceRepository>();
        services.AddScoped<IUtilitiesTaxRegisterRepository, UtilitiesTaxRegisterRepository>();
        services.AddScoped<IUtilitiesTaxSheetExportRepository, UtilitiesTaxSheetExportRepository>();
        services.AddScoped<IUtilitiesPaySheetReportRepository, UtilitiesPaySheetReportRepository>();
        services.AddScoped<IViewSalaryDataRepository, ViewSalaryDataRepository>();
        services.AddScoped<IViewTaxDataRepository, ViewTaxDataRepository>();
        return services;
    }
}
