using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Common;
using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Abstractions.Utilities;
using PayTrakWeb.Business.Adjustments.Services;
using PayTrakWeb.Business.Adjustments.Workflow;
using PayTrakWeb.Business.ConfirmProcess.Contracts;
using PayTrakWeb.Business.ConfirmProcess.Services;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Services;
using PayTrakWeb.Business.Execution.Communication.Abstractions;
using PayTrakWeb.Business.Execution.Communication.Services;
using PayTrakWeb.Business.Execution.Output.Abstractions;
using PayTrakWeb.Business.Execution.Output.Services;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Services;
using PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Services;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Services;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;
using PayTrakWeb.Business.Imports.MasterImports.Abstractions;
using PayTrakWeb.Business.Imports.MasterImports.Services;
using PayTrakWeb.Business.Imports.PairedImports.Abstractions;
using PayTrakWeb.Business.Imports.PairedImports.Services;
using PayTrakWeb.Business.Services;
using PayTrakWeb.Business.Services.Common;
using PayTrakWeb.Business.Services.Common.EmployeeSearch;
using PayTrakWeb.Business.Services.Utilities;
using PayTrakWeb.Business.Imports.Services;
using PayTrakWeb.Business.Imports.Services.Validation;
using PayTrakWeb.Business.Processing.Contracts;
using PayTrakWeb.Business.Processing.Services;
using PayTrakWeb.Business.Reconciliation.Contracts;
using PayTrakWeb.Business.Reconciliation.Services;
using PayTrakWeb.Business.RevokeProcess.Contracts;
using PayTrakWeb.Business.RevokeProcess.Services;
using PayTrakWeb.Business.Services.Transactions;
using PayTrakWeb.Business.Transactions.Declarations.Contracts;
using PayTrakWeb.Business.Transactions.Declarations.Services;
using PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;
using PayTrakWeb.Business.Transactions.LeaveEntry.Services;
using PayTrakWeb.Business.Transactions.Tax.Contracts;
using PayTrakWeb.Business.Transactions.Tax.Services;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TransactionTestingOptions>(configuration.GetSection(TransactionTestingOptions.SectionName));
        services.Configure<ImportStorageOptions>(configuration.GetSection(ImportStorageOptions.SectionName));
        services.Configure<ImportProcessingOptions>(configuration.GetSection(ImportProcessingOptions.SectionName));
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
            SupportsInlineEditing = true,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = true,
            SupportsDraftWorkflow = false,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = false,
            SupportsStaging = false,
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
            SupportsInlineEditing = true,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = true,
            SupportsDraftWorkflow = false,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = false,
            SupportsStaging = false,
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
            SupportsInlineEditing = true,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = true,
            SupportsDraftWorkflow = false,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = false,
            SupportsStaging = false,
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
            SupportsGridRetrieval = true,
            SupportsGridSave = false,
            SupportsInlineEditing = false,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = false,
            SupportsDraftWorkflow = true,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = true,
            SupportsStaging = true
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
            SupportsGridRetrieval = true,
            SupportsGridSave = false,
            SupportsInlineEditing = false,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = false,
            SupportsDraftWorkflow = true,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = true,
            SupportsStaging = true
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
            SupportsGridRetrieval = true,
            SupportsGridSave = false,
            SupportsInlineEditing = false,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = false,
            SupportsDraftWorkflow = true,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = true,
            SupportsStaging = true
        });
        services.AddSingleton(new TransactionModuleConfigurationDto
        {
            ModuleType = TransactionModuleType.TaxAdjustmentEntry,
            Title = "Tax Adjustment Entry",
            ComponentTypeId = 0,
            CalculationTypeId = 0,
            DataSourceKind = TransactionDataSourceKind.TaxAdjustmentEntry,
            SupportsEmployeeSelection = true,
            SupportsSaveSelection = true,
            SupportsLoadSelection = true,
            SupportsGridRetrieval = true,
            SupportsGridSave = true,
            SupportsInlineEditing = true,
            SupportsImportWorkflow = true,
            SupportsDirectPersistence = true,
            SupportsDraftWorkflow = false,
            SupportsApprovalWorkflow = false,
            SupportsRevisionMode = false,
            SupportsStaging = false,
            PeriodFromLabel = "Financial Year From",
            PeriodToLabel = "Financial Year To",
            PeriodInputsReadOnly = false,
            PeriodManagedByPayGroup = false
        });
        services.AddSingleton<IPayrollModeResolver, PayrollModeResolver>();
        services.AddScoped<ITransactionModuleResolver, TransactionModuleResolver>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IEmployeeLookupService, EmployeeLookupService>();
        services.AddScoped<IEmployeeSelectionParser, EmployeeSelectionParser>();
        services.AddScoped<IEmployeeFilterProvider, EmployeeFilterProvider>();
        services.AddScoped<IEmployeeScopeResolver, EmployeeScopeResolver>();
        services.AddScoped<IEmployeeSearchService, EmployeeSearchService>();
        services.AddScoped<IGeneratedArtifactService, GeneratedArtifactService>();
        services.AddScoped<ICopyComponentWorkspaceService, CopyComponentWorkspaceService>();
        services.AddScoped<IPaySheetHeaderSettingWorkspaceService, PaySheetHeaderSettingWorkspaceService>();
        services.AddScoped<ITaxSheetHeaderSettingWorkspaceService, TaxSheetHeaderSettingWorkspaceService>();
        services.AddScoped<IViewSalaryDataSurfaceResolver, ViewSalaryDataSurfaceResolver>();
        services.AddScoped<IViewSalaryDataWorkspaceService, ViewSalaryDataWorkspaceService>();
        services.AddScoped<IViewTaxDataSurfaceResolver, ViewTaxDataSurfaceResolver>();
        services.AddScoped<IViewTaxDataWorkspaceService, ViewTaxDataWorkspaceService>();
        services.AddScoped<ITaxSheetMetadataProvider, TaxSheetMetadataProvider>();
        services.AddScoped<ITaxSheetSectionBuilder, TaxSheetSectionBuilder>();
        services.AddScoped<ITaxSheetWorkspaceService, TaxSheetWorkspaceService>();
        services.AddSingleton<IPaySheetReportDefinitionRegistry, PaySheetReportDefinitionRegistry>();
        services.AddScoped<IPaySheetExecutionStrategyResolver, PaySheetExecutionStrategyResolver>();
        services.AddScoped<IPaySheetExecutionStrategy, GridReportStrategy>();
        services.AddScoped<IPaySheetExecutionStrategy, MultiSheetExcelStrategy>();
        services.AddScoped<IPaySheetExecutionStrategy, CsvExportStrategy>();
        services.AddScoped<IPaySheetExecutionStrategy, UnsupportedLegacyReportStrategy>();
        services.AddScoped<IPaySheetReportWorkspaceService, PaySheetReportWorkspaceService>();
        services.AddScoped<ISlabService, SlabService>();
        services.AddScoped<IPayGroupService, PayGroupService>();
        services.AddScoped<IComponentMasterService, ComponentMasterService>();
        services.AddScoped<ITaxComponentService, TaxComponentService>();
        services.AddScoped<ISalaryDetailService, SalaryDetailService>();
        services.AddScoped<ITransactionEmployeeService, TransactionEmployeeService>();
        services.AddScoped<ITransactionWorkspaceService, TransactionWorkspaceService>();
        services.AddScoped<ITransactionSelectionService, TransactionSelectionService>();
        services.AddScoped<ITransactionRetrievalStrategy, SalaryDetailsRetrievalStrategy>();
        services.AddScoped<ITransactionRetrievalStrategy, AdjustmentRetrievalStrategy>();
        services.AddScoped<ITransactionRetrievalStrategy, TaxAdjustmentRetrievalStrategy>();
        services.AddScoped<ITransactionGridBuilder, TransactionGridBuilder>();
        services.AddScoped<ITransactionGridIdentityProvider, TransactionGridIdentityProvider>();
        services.AddScoped<ITransactionSaveStrategy, SalaryDetailsSaveStrategy>();
        services.AddScoped<ITransactionSaveStrategy, TaxAdjustmentSaveStrategy>();
        services.AddScoped<ITransactionSaveValidator, TransactionSaveValidator>();
        services.AddScoped<ITransactionAuditBuilder, TransactionAuditBuilder>();
        services.AddScoped<IPayrollPeriodLockService, PayrollPeriodLockService>();
        services.AddScoped<ITransactionSaveService, TransactionSaveService>();
        services.AddScoped<ITransactionImportGridService, TransactionImportGridService>();
        services.AddScoped<ITaxAdjustmentImportSessionService, TaxAdjustmentImportSessionService>();
        services.AddSingleton<IImportDefinitionRegistry, ImportDefinitionRegistry>();
        services.AddScoped<IImportExecutionResolver, ImportExecutionResolver>();
        services.AddScoped<IOperationalExecutionResolver, OperationalExecutionResolver>();
        services.AddScoped<IOperationalContextService, OperationalContextService>();
        services.AddScoped<IEmployeeCommunicationWorkspaceService, EmployeeCommunicationWorkspaceService>();
        services.AddScoped<IDocumentExecutionService, DocumentExecutionService>();
        services.AddScoped<IImportWorkflowGuard, ImportWorkflowGuard>();
        services.AddScoped<ImportRecoveryGuard>();
        services.AddScoped<IImportOrchestrationService, ImportOrchestrationService>();
        services.AddScoped<IImportSessionRecoveryService, ImportSessionRecoveryService>();
        services.AddScoped<IImportCleanupService, ImportCleanupService>();
        services.AddScoped<IImportFileStorageService, LocalImportFileStorageService>();
        services.AddScoped<IExcelWorkbookParser, NpoiExcelWorkbookParser>();
        services.AddScoped<IWorkbookMetadataReader, NpoiWorkbookMetadataReader>();
        services.AddScoped<IImportWorkflowRegistryService, ImportWorkflowRegistryService>();
        services.AddScoped<IImportSchemaValidator, ImportSchemaValidator>();
        services.AddScoped<IImportValidationRuleRegistry, ImportValidationRuleRegistry>();
        services.AddScoped<IImportValidationPipeline, ImportValidationPipeline>();
        services.AddScoped<IImportValidationRule, RequiredColumnsImportValidationRule>();
        services.AddScoped<IImportValidationRule, DuplicateEmployeeImportValidationRule>();
        services.AddScoped<IImportValidationRule, EmployeeExistsImportValidationRule>();
        services.AddScoped<IImportValidationRule, ComponentExistsImportValidationRule>();
        services.AddScoped<IImportValidationRule, AmountNumericImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentRequiredColumnsImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentEmployeeExistsImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentComponentExistsImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentComponentAllowedImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentAmountNumericImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentNegativeAllowedImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentDuplicateRowImportValidationRule>();
        services.AddScoped<IImportValidationRule, AdjustmentConflictImportValidationRule>();
        services.AddScoped<IImportStagingService, ImportStagingService>();
        services.AddScoped<IFixedSalaryImportMetadataService, FixedSalaryImportMetadataService>();
        services.AddScoped<AdjustmentImportValidationContextFactory>();
        services.AddScoped<IAdjustmentComponentMetadataProvider, AdjustmentComponentMetadataProvider>();
        services.AddScoped<IAdjustmentComponentResolver, AdjustmentComponentResolver>();
        services.AddScoped<IAdjustmentImportTemplateBuilder, AdjustmentImportTemplateBuilder>();
        services.AddScoped<IHybridImportWorkspaceContextProvider, HybridImportWorkspaceContextProvider>();
        services.AddScoped<IHybridImportComponentMetadataResolver, HybridImportComponentMetadataResolver>();
        services.AddScoped<IHybridImportDynamicSchemaBuilder, HybridImportDynamicSchemaBuilder>();
        services.AddScoped<IHybridImportValidationContextResolver, HybridImportValidationContextResolver>();
        services.AddScoped<IHybridTransactionImportHost, HybridTransactionImportHost>();
        services.AddScoped<IAdjustmentImportStagingService, AdjustmentImportStagingService>();
        services.AddScoped<IAdjustmentImportCommitStrategy, AdjustmentImportCommitStrategy>();
        services.AddScoped<IAdjustmentImportWorkflowService, AdjustmentImportWorkflowService>();
        services.AddScoped<IAdjustmentLedgerQueryService, AdjustmentLedgerQueryService>();
        services.AddScoped<IManualAdjustmentWorkflowService, ManualAdjustmentWorkflowService>();
        services.AddScoped<IReconciliationQueryService, ReconciliationQueryService>();
        services.AddSingleton<IPayrollProcessingOrchestrator, PayrollProcessingOrchestrator>();
        services.AddScoped<IPayrollProcessingWorkspaceService, PayrollProcessingWorkspaceService>();
        services.AddScoped<IConfirmProcessWorkflowService, ConfirmProcessWorkflowService>();
        services.AddScoped<IRevokeProcessWorkflowService, RevokeProcessWorkflowService>();
        services.AddScoped<ILeaveEntryWorkspaceService, LeaveEntryWorkspaceService>();
        services.AddScoped<IDeclarationEntryService, DeclarationEntryService>();
        services.AddScoped<ITaxWorkspaceService, TaxWorkspaceService>();
        services.AddScoped<IImportCommitStrategy, FixedSalaryImportCommitStrategy>();
        services.AddScoped<IFixedSalaryImportWorkflowService, FixedSalaryImportWorkflowService>();
        services.AddScoped<IEmployeeImportCommitStrategy, NewJoineeImportCommitStrategy>();
        services.AddScoped<IEmployeeImportCommitStrategy, ExistingEmployeeImportCommitStrategy>();
        services.AddScoped<IEmployeeImportCommitStrategy, EmployeeOtherInformationImportCommitStrategy>();
        services.AddScoped<IEmployeeImportWorkflowService, EmployeeImportWorkflowService>();
        services.AddScoped<IPairedImportCommitStrategy, TaxDeclarationImportCommitStrategy>();
        services.AddScoped<IPairedImportCommitStrategy, TaxProofImportCommitStrategy>();
        services.AddScoped<IPairedImportCommitStrategy, RentDeclarationImportCommitStrategy>();
        services.AddScoped<IPairedImportCommitStrategy, RentProofImportCommitStrategy>();
        services.AddScoped<IPairedImportWorkflowService, PairedImportWorkflowService>();
        services.AddScoped<ILeaveReimbursementImportCommitStrategy, LeaveBalanceImportCommitStrategy>();
        services.AddScoped<ILeaveReimbursementImportCommitStrategy, LeaveEntryImportCommitStrategy>();
        services.AddScoped<ILeaveReimbursementImportCommitStrategy, ReimbursementEligibilityImportCommitStrategy>();
        services.AddScoped<ILeaveReimbursementImportCommitStrategy, ReimbursementClaimImportCommitStrategy>();
        services.AddScoped<ILeaveReimbursementImportCommitStrategy, PreviousYearBalanceImportCommitStrategy>();
        services.AddScoped<LeaveReimbursementImportWorkflowService>();
        services.AddScoped<ILeaveReimbursementImportWorkflowService, LeaveReimbursementImportWorkflowService>();
        services.AddScoped<IMasterImportWorkflowService, MasterImportWorkflowService>();
        return services;
    }
}
