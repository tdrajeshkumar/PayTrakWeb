using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class LeaveReimbursementImportRepository : ILeaveReimbursementImportRepository
{
    private readonly string _connectionString;
    private readonly ILogger<LeaveReimbursementImportRepository> _logger;

    public LeaveReimbursementImportRepository(IConfiguration configuration, ILogger<LeaveReimbursementImportRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public Task<IReadOnlyList<ImportLookupItemRecord>> GetLeaveTypesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  ShortName,
                                  Name
                           from dbo.LeaveTypeMaster
                           order by ShortName;
                           """;
        return LoadLookupsAsync(sql, "ShortName", cancellationToken);
    }

    public Task<IReadOnlyList<ImportLookupItemRecord>> GetReimbursementTypesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  ShortName,
                                  Name
                           from dbo.ReimbursementTypeMaster
                           order by Name;
                           """;
        return LoadLookupsAsync(sql, "ShortName", cancellationToken);
    }

    public async Task UpsertLeaveBalanceAsync(LeaveBalanceImportRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if exists
                           (
                               select 1
                               from dbo.LeaveBalanceMaster
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and LEAVE_TYPE = @LeaveTypeId
                           )
                           begin
                               update dbo.LeaveBalanceMaster
                               set OPBAL = @OpeningBalance,
                                   AVAILED_LEAVE = @AvailedLeave,
                                   LEAVE_ADJUSTMENT = @LeaveAdjustment,
                                   LEAVE_TAKEN = @LeaveTaken,
                                   CLBAL = @ClosingBalance,
                                   ImportDate = getdate(),
                                   ImportFileName = @ImportFileName
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and LEAVE_TYPE = @LeaveTypeId;
                           end
                           else
                           begin
                               insert into dbo.LeaveBalanceMaster
                               (
                                   EmpCode, PayGroupId, WageDateFrom, WageDateTo, LEAVE_TYPE,
                                   OPBAL, AVAILED_LEAVE, LEAVE_ADJUSTMENT, LEAVE_TAKEN, CLBAL,
                                   ImportDate, ImportFileName, IsClosed, IsProcessed
                               )
                               values
                               (
                                   @EmployeeCode, @PayGroupId, @WageDateFrom, @WageDateTo, @LeaveTypeId,
                                   @OpeningBalance, @AvailedLeave, @LeaveAdjustment, @LeaveTaken, @ClosingBalance,
                                   getdate(), @ImportFileName, 0, 0
                               );
                           end
                           """;
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
            command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
            command.Parameters.AddWithValue("@WageDateFrom", record.WageDateFrom.Date);
            command.Parameters.AddWithValue("@WageDateTo", record.WageDateTo.Date);
            command.Parameters.AddWithValue("@LeaveTypeId", record.LeaveTypeId);
            command.Parameters.AddWithValue("@OpeningBalance", record.OpeningBalance);
            command.Parameters.AddWithValue("@AvailedLeave", record.AvailedLeave);
            command.Parameters.AddWithValue("@LeaveAdjustment", record.LeaveAdjustment);
            command.Parameters.AddWithValue("@LeaveTaken", record.LeaveTaken);
            command.Parameters.AddWithValue("@ClosingBalance", record.ClosingBalance);
            command.Parameters.AddWithValue("@ImportFileName", string.IsNullOrWhiteSpace(record.ImportFileName) ? DBNull.Value : record.ImportFileName);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave balance upsert failed for {EmployeeCode}", record.EmployeeCode);
            throw new DataAccessException("Unable to persist leave balance import row.", ex);
        }
    }

    public async Task UpsertReimbursementEligibilityAsync(ReimbursementEligibilityImportRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if exists
                           (
                               select 1
                               from dbo.ReimbursementEligibility
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and ReimbursementType = @ReimbursementTypeId
                           )
                           begin
                               update dbo.ReimbursementEligibility
                               set Effective_From = @EffectiveFrom,
                                   Annual_Eligibility = @AnnualEligibility,
                                   Name = @EmployeeName,
                                   PayDate = @PayDate
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and ReimbursementType = @ReimbursementTypeId;
                           end
                           else
                           begin
                               insert into dbo.ReimbursementEligibility
                               (
                                   EmpCode, ReimbursementType, Effective_From, Annual_Eligibility,
                                   PayGroupId, WageDateFrom, WageDateTo, Name, IsProcessed, PayDate
                               )
                               values
                               (
                                   @EmployeeCode, @ReimbursementTypeId, @EffectiveFrom, @AnnualEligibility,
                                   @PayGroupId, @WageDateFrom, @WageDateTo, @EmployeeName, 0, @PayDate
                               );
                           end
                           """;
        await ExecuteReimbursementAsync(
            sql,
            command =>
            {
                command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
                command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
                command.Parameters.AddWithValue("@WageDateFrom", record.WageDateFrom.Date);
                command.Parameters.AddWithValue("@WageDateTo", record.WageDateTo.Date);
                command.Parameters.AddWithValue("@ReimbursementTypeId", record.ReimbursementTypeId);
                command.Parameters.AddWithValue("@EffectiveFrom", record.EffectiveFrom.Date);
                command.Parameters.AddWithValue("@AnnualEligibility", record.AnnualEligibility);
                command.Parameters.AddWithValue("@EmployeeName", string.IsNullOrWhiteSpace(record.EmployeeName) ? DBNull.Value : record.EmployeeName);
                command.Parameters.AddWithValue("@PayDate", record.PayDate.HasValue ? record.PayDate.Value.Date : DBNull.Value);
            },
            "eligibility",
            record.EmployeeCode,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertReimbursementClaimAsync(ReimbursementClaimImportRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if exists
                           (
                               select 1
                               from dbo.ReimbursementClaim
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and ReimbursementType = @ReimbursementTypeId
                           )
                           begin
                               update dbo.ReimbursementClaim
                               set BillSubmittedAmount = @BillSubmittedAmount,
                                   ApprovedAmount = @ApprovedAmount,
                                   RejectedAmount = @RejectedAmount,
                                   RejectReason = @RejectReason,
                                   PayDate = @PayDate,
                                   IsClosed = @IsClosed
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and ReimbursementType = @ReimbursementTypeId;
                           end
                           else
                           begin
                               insert into dbo.ReimbursementClaim
                               (
                                   EmpCode, PayGroupId, WageDateFrom, WageDateTo, ReimbursementType,
                                   BillSubmittedAmount, ApprovedAmount, RejectedAmount, RejectReason,
                                   PayDate, IsClosed, IsProcessed
                               )
                               values
                               (
                                   @EmployeeCode, @PayGroupId, @WageDateFrom, @WageDateTo, @ReimbursementTypeId,
                                   @BillSubmittedAmount, @ApprovedAmount, @RejectedAmount, @RejectReason,
                                   @PayDate, @IsClosed, 0
                               );
                           end
                           """;
        await ExecuteReimbursementAsync(
            sql,
            command =>
            {
                command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
                command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
                command.Parameters.AddWithValue("@WageDateFrom", record.WageDateFrom.Date);
                command.Parameters.AddWithValue("@WageDateTo", record.WageDateTo.Date);
                command.Parameters.AddWithValue("@ReimbursementTypeId", record.ReimbursementTypeId);
                command.Parameters.AddWithValue("@BillSubmittedAmount", record.BillSubmittedAmount);
                command.Parameters.AddWithValue("@ApprovedAmount", record.ApprovedAmount);
                command.Parameters.AddWithValue("@RejectedAmount", record.RejectedAmount);
                command.Parameters.AddWithValue("@RejectReason", string.IsNullOrWhiteSpace(record.RejectReason) ? DBNull.Value : record.RejectReason);
                command.Parameters.AddWithValue("@PayDate", record.PayDate.HasValue ? record.PayDate.Value.Date : DBNull.Value);
                command.Parameters.AddWithValue("@IsClosed", record.IsClosed);
            },
            "claim",
            record.EmployeeCode,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertPreviousYearBalanceAsync(PreviousYearBalanceImportRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if exists
                           (
                               select 1
                               from dbo.ReimbursementPreviousYearBalance
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and ReimbursementType = @ReimbursementTypeId
                           )
                           begin
                               update dbo.ReimbursementPreviousYearBalance
                               set PrevYearBalance = @PreviousYearBalance,
                                   FYStartDate = @FinancialYearStart,
                                   FYEndDate = @FinancialYearEnd,
                                   PayDate = @PayDate
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo
                                 and ReimbursementType = @ReimbursementTypeId;
                           end
                           else
                           begin
                               insert into dbo.ReimbursementPreviousYearBalance
                               (
                                   EmpCode, PayGroupId, ReimbursementType, PrevYearBalance,
                                   FYStartDate, FYEndDate, WageDateFrom, WageDateTo, PayDate, IsProcessed
                               )
                               values
                               (
                                   @EmployeeCode, @PayGroupId, @ReimbursementTypeId, @PreviousYearBalance,
                                   @FinancialYearStart, @FinancialYearEnd, @WageDateFrom, @WageDateTo, @PayDate, 0
                               );
                           end
                           """;
        await ExecuteReimbursementAsync(
            sql,
            command =>
            {
                command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
                command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
                command.Parameters.AddWithValue("@WageDateFrom", record.WageDateFrom.Date);
                command.Parameters.AddWithValue("@WageDateTo", record.WageDateTo.Date);
                command.Parameters.AddWithValue("@ReimbursementTypeId", record.ReimbursementTypeId);
                command.Parameters.AddWithValue("@PreviousYearBalance", record.PreviousYearBalance);
                command.Parameters.AddWithValue("@FinancialYearStart", record.FinancialYearStart.Date);
                command.Parameters.AddWithValue("@FinancialYearEnd", record.FinancialYearEnd.Date);
                command.Parameters.AddWithValue("@PayDate", record.PayDate.HasValue ? record.PayDate.Value.Date : DBNull.Value);
            },
            "previous year balance",
            record.EmployeeCode,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<ImportLookupItemRecord>> LoadLookupsAsync(string sql, string codeColumn, CancellationToken cancellationToken)
    {
        try
        {
            var result = new List<ImportLookupItemRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new ImportLookupItemRecord
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    Code = reader[codeColumn]?.ToString()?.Trim() ?? string.Empty,
                    Name = reader["Name"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import lookup load failed.");
            throw new DataAccessException("Unable to load import reference data.", ex);
        }
    }

    private async Task ExecuteReimbursementAsync(
        string sql,
        Action<SqlCommand> bind,
        string operationName,
        string employeeCode,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            bind(command);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Reimbursement import {OperationName} upsert failed for {EmployeeCode}", operationName, employeeCode);
            throw new DataAccessException($"Unable to persist reimbursement {operationName} import row.", ex);
        }
    }
}
