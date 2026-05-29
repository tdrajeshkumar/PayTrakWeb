using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Adjustments;
using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Data.Repositories.Adjustments;

public sealed class ManualAdjustmentRepository : IManualAdjustmentRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ManualAdjustmentRepository> _logger;

    public ManualAdjustmentRepository(IConfiguration configuration, ILogger<ManualAdjustmentRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<int> CommitAsync(
        int wageMonth,
        int wageYear,
        DateTime payDate,
        IReadOnlyCollection<ManualAdjustmentCommitRecord> rows,
        Guid operationId,
        CancellationToken cancellationToken = default)
    {
        if (rows.Count == 0)
        {
            return 0;
        }

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await EnsureMetadataTableAsync(connection, cancellationToken).ConfigureAwait(false);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                var committed = 0;
                foreach (var row in rows)
                {
                    await AcquireCommitLockAsync(
                        connection,
                        (SqlTransaction)transaction,
                        row.EmployeeCode,
                        row.ComponentDescription,
                        wageMonth,
                        wageYear,
                        cancellationToken).ConfigureAwait(false);

                    var existingAmount = await LoadExistingAmountAsync(
                        connection,
                        (SqlTransaction)transaction,
                        row.EmployeeCode,
                        row.ComponentDescription,
                        wageMonth,
                        wageYear,
                        cancellationToken).ConfigureAwait(false);

                    if (existingAmount.HasValue)
                    {
                        if (existingAmount.Value == row.Amount)
                        {
                            throw new DataAccessException(
                                $"An identical adjustment already exists for employee '{row.EmployeeCode}' and component '{row.ComponentCode}'.");
                        }

                        throw new DataAccessException(
                            $"A conflicting adjustment already exists for employee '{row.EmployeeCode}' and component '{row.ComponentCode}'.");
                    }

                    var adjustmentId = await InsertAsync(
                        connection,
                        (SqlTransaction)transaction,
                        row,
                        wageMonth,
                        wageYear,
                        payDate,
                        cancellationToken).ConfigureAwait(false);

                    await InsertMetadataAsync(
                        connection,
                        (SqlTransaction)transaction,
                        adjustmentId,
                        row,
                        operationId,
                        cancellationToken).ConfigureAwait(false);

                    committed++;
                }

                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation(
                    "Manual adjustment commit completed OperationId={OperationId} WageMonth={WageMonth} WageYear={WageYear} RowCount={RowCount}",
                    operationId,
                    wageMonth,
                    wageYear,
                    committed);
                return committed;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw;
            }
        }
        catch (Exception ex) when (ex is not DataAccessException)
        {
            _logger.LogError(
                ex,
                "Manual adjustment commit failed OperationId={OperationId} WageMonth={WageMonth} WageYear={WageYear}",
                operationId,
                wageMonth,
                wageYear);
            throw new DataAccessException("Unable to commit manual adjustment rows.", ex);
        }
    }

    private static async Task<decimal?> LoadExistingAmountAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string employeeCode,
        string componentDescription,
        int wageMonth,
        int wageYear,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           select top 1 Amount
                           from dbo.SalaryAdjustment
                           where EmpCode = @EmpCode
                             and ComponentDescription = @ComponentDescription
                             and [Month] = @WageMonth
                             and [Year] = @WageYear;
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@EmpCode", employeeCode);
        command.Parameters.AddWithValue("@ComponentDescription", componentDescription);
        command.Parameters.AddWithValue("@WageMonth", wageMonth);
        command.Parameters.AddWithValue("@WageYear", wageYear);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return result == null || result == DBNull.Value ? null : Convert.ToDecimal(result);
    }

    private static async Task<long> InsertAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        ManualAdjustmentCommitRecord row,
        int wageMonth,
        int wageYear,
        DateTime payDate,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           insert into dbo.SalaryAdjustment
                           (
                               EmpCode,
                               ComponentDescription,
                               [Month],
                               [Year],
                               Amount,
                               PayDate,
                               IsProcessed
                           )
                           values
                           (
                               @EmpCode,
                               @ComponentDescription,
                               @WageMonth,
                               @WageYear,
                               @Amount,
                               @PayDate,
                               0
                           );

                           select cast(scope_identity() as bigint);
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@EmpCode", row.EmployeeCode);
        command.Parameters.AddWithValue("@ComponentDescription", row.ComponentDescription);
        command.Parameters.AddWithValue("@WageMonth", wageMonth);
        command.Parameters.AddWithValue("@WageYear", wageYear);
        command.Parameters.AddWithValue("@Amount", row.Amount);
        command.Parameters.AddWithValue("@PayDate", payDate);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return result == null || result == DBNull.Value ? 0L : Convert.ToInt64(result);
    }

    private static async Task AcquireCommitLockAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string employeeCode,
        string componentDescription,
        int wageMonth,
        int wageYear,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           declare @lockResult int;

                           exec @lockResult = sp_getapplock
                               @Resource = @Resource,
                               @LockMode = 'Exclusive',
                               @LockOwner = 'Transaction',
                               @LockTimeout = 10000;

                           select @lockResult;
                           """;

        var resource = $"AdjustmentCommit:{employeeCode.Trim().ToUpperInvariant()}:{componentDescription.Trim().ToUpperInvariant()}:{wageMonth}:{wageYear}";

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@Resource", resource);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        var lockResult = result == null || result == DBNull.Value ? -999 : Convert.ToInt32(result);
        if (lockResult < 0)
        {
            throw new DataAccessException("Unable to acquire manual adjustment commit lock.");
        }
    }

    private static async Task InsertMetadataAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        long adjustmentId,
        ManualAdjustmentCommitRecord row,
        Guid operationId,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           insert into dbo.AdjustmentLedgerMetadata
                           (
                               AdjustmentId,
                               SourceType,
                               CreatedBy,
                               CreatedOn,
                               Remarks,
                               ImportSessionId,
                               OperationId
                           )
                           values
                           (
                               @AdjustmentId,
                               1,
                               @CreatedBy,
                               @CreatedOn,
                               @Remarks,
                               null,
                               @OperationId
                           );
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@AdjustmentId", adjustmentId);
        command.Parameters.AddWithValue("@CreatedBy", row.CreatedBy);
        command.Parameters.AddWithValue("@CreatedOn", row.CreatedOn);
        command.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(row.Remarks) ? DBNull.Value : row.Remarks.Trim());
        command.Parameters.AddWithValue("@OperationId", operationId);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task EnsureMetadataTableAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.AdjustmentLedgerMetadata', 'U') is null
                           begin
                               create table dbo.AdjustmentLedgerMetadata
                               (
                                   AdjustmentId bigint not null primary key,
                                   SourceType int not null,
                                   CreatedBy nvarchar(100) not null,
                                   CreatedOn datetime2 not null,
                                   Remarks nvarchar(500) null,
                                   ImportSessionId uniqueidentifier null,
                                   OperationId uniqueidentifier null
                               );

                               create index IX_AdjustmentLedgerMetadata_SourceType
                                   on dbo.AdjustmentLedgerMetadata(SourceType, CreatedOn desc);
                           end;
                           """;

        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
