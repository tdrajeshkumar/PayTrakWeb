using PayTrakWeb.Business.Abstractions.Utilities;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services.Utilities;

public sealed class PaySheetReportDefinitionRegistry : IPaySheetReportDefinitionRegistry
{
    private static readonly IReadOnlyList<PaySheetReportDefinition> Definitions =
    [
        Grid("COMPONENT_MASTER", "COMPONENT MASTER", "USPComponentMaster", requiresEmployeeScope: false, requiresMonth: false, requiresYear: false),
        Grid("EMPLOYEE_MASTER_DETAILS", "EMPLOYEEE MASTER DETAILS", "USPEmployeeDetails", requiresMonth: false, requiresYear: false),
        Grid("FIXED_SALARY_DETAILS", "FIXED SALARY DETIALS", "USP_getEmpFixedSalaryMaster", requiresMonth: false, requiresYear: false),
        Grid("FORM_16_DATA", "FORM 16 DATA", "[dbo].[Form16ReportForExcel]"),
        Grid("IT_DEDUCTED", "IT DEDUCTED", "GetITDeduct", requiresMonth: false),
        Grid("PAY_REGISTER", "PAY REGISTER", "usp_getPaySheet"),
        Grid("REIMBURSEMENT_REGISTER", "REIMBURSEMENT REGISTER", "USPGetReimbursementReigsterReport"),
        Grid("TAX_DECLARATION", "TAX DECLARATION", "TaxDeclationReport", requiresMonth: false, requiresYear: false),
        Grid("RENT_DECLARATION", "RENT DECLARATION", "USP_GetAllRentDeclReport", requiresMonth: false, declProof: "D"),
        Placeholder("EMPLOYEE_OTHER_INFORMATION", "EMPLOYEES OTHER INFORMATION"),
        Placeholder("SALARY_JV", "SALARY JV"),
        Grid("RENT_PROOF", "RENT PROOF", "USP_GetAllRentDeclReport", requiresMonth: false, declProof: "P"),
        Grid("TAX_PROOF", "TAX PROOF", "TaxProofReport", requiresMonth: false, requiresYear: false),
        Csv("ESI", "ESI", "USPgetAllESIReports"),
        MultiSheet("PT_LOCATION", "PT LOCATION", "USPgetAllPTLOCATIONIReports"),
        MultiSheet("LWF", "LWF", "USP_LWFDetails"),
        Csv("PF", "PF", "USPgetAllPFReports"),
        MultiSheet("BANK_DETAIL", "BANK DETAIL", "USP_BankDetailsReport", requiresEmployeeScope: false),
        MultiSheet("PT_LOCATION_STATEWISE", "PT LOCATION STATEWISE", "USPgetAllPTLOCATIONIReportsLocationWise", requiresPtLocation: true)
    ];

    public IReadOnlyList<PaySheetReportDefinition> GetAll() => Definitions;

    public PaySheetReportDefinition GetByKey(string? key)
    {
        var definition = Definitions.FirstOrDefault(item =>
            string.Equals(item.Key, key?.Trim(), StringComparison.OrdinalIgnoreCase)
            || string.Equals(item.LegacyLabel, key?.Trim(), StringComparison.OrdinalIgnoreCase));

        return definition ?? throw new AppException("Select a valid report type.");
    }

    private static PaySheetReportDefinition Grid(
        string key,
        string label,
        string storedProcedure,
        bool requiresEmployeeScope = true,
        bool requiresMonth = true,
        bool requiresYear = true,
        string? declProof = null)
    {
        return new PaySheetReportDefinition
        {
            Key = key,
            LegacyLabel = label,
            StoredProcedure = storedProcedure,
            SupportsPreview = true,
            SupportsExport = true,
            RequiresEmployeeScope = requiresEmployeeScope,
            RequiresMonth = requiresMonth,
            RequiresYear = requiresYear,
            DeclProof = declProof,
            StrategyKind = PaySheetReportStrategyKind.GridSingleSheet,
            OutputKind = PaySheetReportOutputKind.ExcelWorkbook
        };
    }

    private static PaySheetReportDefinition MultiSheet(
        string key,
        string label,
        string storedProcedure,
        bool requiresEmployeeScope = true,
        bool requiresPtLocation = false)
    {
        return new PaySheetReportDefinition
        {
            Key = key,
            LegacyLabel = label,
            StoredProcedure = storedProcedure,
            SupportsPreview = false,
            SupportsExport = true,
            RequiresEmployeeScope = requiresEmployeeScope,
            RequiresMonth = true,
            RequiresYear = true,
            RequiresPtLocation = requiresPtLocation,
            StrategyKind = PaySheetReportStrategyKind.ExportOnlyMultiSheet,
            OutputKind = PaySheetReportOutputKind.ExcelWorkbook
        };
    }

    private static PaySheetReportDefinition Csv(string key, string label, string storedProcedure)
    {
        return new PaySheetReportDefinition
        {
            Key = key,
            LegacyLabel = label,
            StoredProcedure = storedProcedure,
            SupportsPreview = false,
            SupportsExport = true,
            RequiresEmployeeScope = true,
            RequiresMonth = true,
            RequiresYear = true,
            StrategyKind = PaySheetReportStrategyKind.ExportOnlyCsv,
            OutputKind = PaySheetReportOutputKind.Csv
        };
    }

    private static PaySheetReportDefinition Placeholder(string key, string label)
    {
        return new PaySheetReportDefinition
        {
            Key = key,
            LegacyLabel = label,
            SupportsPreview = false,
            SupportsExport = false,
            AvailabilityStatus = PaySheetReportAvailabilityStatus.LegacyPlaceholder,
            StrategyKind = PaySheetReportStrategyKind.Unsupported
        };
    }
}
