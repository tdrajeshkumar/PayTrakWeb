using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Business.Services.Common.EmployeeSearch;
using PayTrakWeb.Business.Services.Utilities;

namespace PayTrakWeb.ParityTests.Utilities;

public sealed class PaySheetReportDefinitionRegistryParityTests
{
    [Fact]
    public void Catalog_preserves_legacy_report_labels_and_order()
    {
        var registry = new PaySheetReportDefinitionRegistry();

        var labels = registry.GetAll().Select(item => item.LegacyLabel).ToList();

        Assert.Equal(
            [
                "COMPONENT MASTER",
                "EMPLOYEEE MASTER DETAILS",
                "FIXED SALARY DETIALS",
                "FORM 16 DATA",
                "IT DEDUCTED",
                "PAY REGISTER",
                "REIMBURSEMENT REGISTER",
                "TAX DECLARATION",
                "RENT DECLARATION",
                "EMPLOYEES OTHER INFORMATION",
                "SALARY JV",
                "RENT PROOF",
                "TAX PROOF",
                "ESI",
                "PT LOCATION",
                "LWF",
                "PF",
                "BANK DETAIL",
                "PT LOCATION STATEWISE"
            ],
            labels);
    }

    [Fact]
    public void Catalog_marks_legacy_menu_items_without_identified_handlers_as_placeholders()
    {
        var registry = new PaySheetReportDefinitionRegistry();

        var employeeOtherInformation = registry.GetByKey("EMPLOYEE_OTHER_INFORMATION");
        var salaryJv = registry.GetByKey("SALARY_JV");

        Assert.Equal(PaySheetReportAvailabilityStatus.LegacyPlaceholder, employeeOtherInformation.AvailabilityStatus);
        Assert.Equal(PaySheetReportAvailabilityStatus.LegacyPlaceholder, salaryJv.AvailabilityStatus);
        Assert.False(employeeOtherInformation.SupportsPreview);
        Assert.False(salaryJv.SupportsExport);
    }

    [Fact]
    public void Catalog_preserves_csv_output_contract_for_esi_and_pf()
    {
        var registry = new PaySheetReportDefinitionRegistry();

        Assert.Equal(PaySheetReportOutputKind.Csv, registry.GetByKey("ESI").OutputKind);
        Assert.Equal(PaySheetReportOutputKind.Csv, registry.GetByKey("PF").OutputKind);
    }

    [Fact]
    public void Employee_selection_parser_normalizes_legacy_comma_input()
    {
        var parser = new EmployeeSelectionParser();

        var codes = parser.Parse(" E0002, E0001,E0002,,e0001 ");

        Assert.Equal(["E0001", "E0002"], codes);
    }
}
