using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class UtilitiesTaxSheetExportRepository : IUtilitiesTaxSheetExportRepository
{
    private static readonly string[] MonthColumns = ["APRIL", "APR", "MAY", "JUNE", "JULY", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"];

    private readonly string _connectionString;
    private readonly ILogger<UtilitiesTaxSheetExportRepository> _logger;

    public UtilitiesTaxSheetExportRepository(
        IConfiguration configuration,
        ILogger<UtilitiesTaxSheetExportRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<TaxSheetWorkbookDataRecord> GetTaxSheetWorkbookDataAsync(
        string employeeCode,
        DateTime wagePeriodStartDate,
        DateTime wagePeriodEndDate,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("TaxSheetReportExcel", connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 180
            };

            command.Parameters.AddWithValue("@EmpCode", employeeCode);
            command.Parameters.AddWithValue("@WagePeriodStartDate", wagePeriodStartDate);
            command.Parameters.AddWithValue("@WagePeriodEndDate", wagePeriodEndDate);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            // ADO.NET connects with ARITHABORT OFF by default; SSMS uses ON.
            // SQL Server caches separate plans per setting — the OFF plan can be
            // orders of magnitude slower for views with implicit conversions.
            await using (var setCmd = new SqlCommand("SET ARITHABORT ON;", connection))
            {
                await setCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            var dataSet = new DataSet();
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(dataSet);

            return Map(dataSet);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Sheet workbook data for employee {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to load Tax Sheet data.", ex);
        }
    }

    private static TaxSheetWorkbookDataRecord Map(DataSet dataSet)
    {
        // SP TaxSheetReportExcel returns 3 result sets:
        //   [0] Employee  : EmpCode, Name, DESIGNATION, PANNO, DOJ, DOL
        //   [1] GrossSal  : [S.NO], DESCRIPTION, APRIL..MAR, [GROSS SALARY]
        //   [2] TaxDetail : COL1..COL8
        var employeeTable = dataSet.Tables.Count > 0 ? dataSet.Tables[0] : new DataTable();
        var grossTable = dataSet.Tables.Count > 1 ? dataSet.Tables[1] : new DataTable();
        var detailTable = dataSet.Tables.Count > 2 ? dataSet.Tables[2] : new DataTable();

        var workbook = new TaxSheetWorkbookDataRecord();

        if (employeeTable.Rows.Count > 0)
        {
            var row = employeeTable.Rows[0];
            workbook.EmployeeSummary = new TaxSheetEmployeeSummaryRecord
            {
                EmployeeCode = GetString(row, "EmpCode"),
                EmployeeName = GetString(row, "Name"),
                Designation = GetString(row, "DESIGNATION"),
                PanNumber = GetString(row, "PANNO"),
                Gender = GetString(row, "Gender"),
                DateOfJoining = GetDateString(row, "DOJ"),
                DateOfLeaving = GetDateString(row, "DOL")
            };
        }

        workbook.GrossSalaryRows = grossTable.Rows.Cast<DataRow>()
            .Select(row => new TaxSheetGrossSalaryRowRecord
            {
                Description = GetString(row, "DESCRIPTION"),
                MonthValues = BuildMonthValues(row),
                GrossSalary = GetDecimal(row, "GROSS SALARY")
            }).ToList();

        workbook.DetailRows = detailTable.Rows.Cast<DataRow>()
            .Select(row => new TaxSheetDetailRowRecord
            {
                Label1 = GetString(row, "COL1"),
                Amount1 = GetDecimal(row, "COL2"),
                Label2 = GetString(row, "COL3"),
                Amount2 = GetDecimal(row, "COL4"),
                Label3 = GetString(row, "COL5"),
                Amount3 = GetDecimal(row, "COL6"),
                Label4 = GetString(row, "COL7"),
                TextOrAmount4 = GetTextOrAmount(row, "COL8")
            }).ToList();

        return workbook;
    }

    private static IReadOnlyDictionary<string, decimal?> BuildMonthValues(DataRow row)
    {
        var values = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
        foreach (var column in MonthColumns)
        {
            if (row.Table.Columns.Contains(column))
            {
                values[column] = GetDecimal(row, column);
            }
        }

        return values;
    }

    private static string GetString(DataRow row, string columnName)
    {
        return row.Table.Columns.Contains(columnName)
            ? Convert.ToString(row[columnName])?.Trim() ?? string.Empty
            : string.Empty;
    }

    private static decimal? GetDecimal(DataRow row, string columnName)
    {
        if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
        {
            return null;
        }

        return Convert.ToDecimal(row[columnName]);
    }

    private static string GetTextOrAmount(DataRow row, string columnName)
    {
        if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
        {
            return string.Empty;
        }

        return row[columnName] switch
        {
            decimal decimalValue => decimalValue.ToString("0.##"),
            double doubleValue => doubleValue.ToString("0.##"),
            float floatValue => floatValue.ToString("0.##"),
            _ => Convert.ToString(row[columnName])?.Trim() ?? string.Empty
        };
    }

    private static string GetDateString(DataRow row, string columnName)
    {
        if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
        {
            return string.Empty;
        }

        return Convert.ToDateTime(row[columnName]).ToString("dd-MMM-yyyy");
    }
}
