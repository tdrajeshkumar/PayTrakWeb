using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString;
    private readonly DataAccessOptions _options;
    private readonly ICommonRepository _commonRepository;
    private readonly ILogger<EmployeeRepository> _logger;

    public EmployeeRepository(
        IConfiguration configuration,
        IOptions<DataAccessOptions> options,
        ICommonRepository commonRepository,
        ILogger<EmployeeRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _options = options.Value;
        _commonRepository = commonRepository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<EmployeeGridModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.EmployeeGetAllStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.EmployeeGetAllStoredProcedure, cancellationToken);
            var result = new List<EmployeeGridModel>();

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new EmployeeGridModel
                {
                    Id = ToInt(reader["Id"]),
                    EmployeeCode = reader["EmployeeCode"]?.ToString() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString() ?? string.Empty,
                    DepartmentName = reader["DepartmentName"]?.ToString() ?? string.Empty,
                    StatusName = reader["StatusName"]?.ToString() ?? string.Empty
                });
            }

            return result;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-all failed");
            throw new DataAccessException("Unable to load employee records.", ex);
        }
    }

    public async Task<IReadOnlyList<EmployeeCommunicationRecipientModel>> GetCommunicationRecipientsAsync(int? payGroupId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  EmpCode,
                                  Name,
                                  OfficialEmailId,
                                  PayGroupId
                           from dbo.Employees
                           where OfficialEmailId is not null
                                 and ltrim(rtrim(OfficialEmailId)) <> ''
                                 and (@PayGroupId is null or PayGroupId = @PayGroupId)
                           order by Name, EmpCode;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId.HasValue && payGroupId.Value > 0 ? payGroupId.Value : DBNull.Value);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var result = new List<EmployeeCommunicationRecipientModel>();

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new EmployeeCommunicationRecipientModel
                {
                    Id = ToInt(reader["Id"]),
                    EmployeeCode = reader["EmpCode"]?.ToString() ?? string.Empty,
                    EmployeeName = reader["Name"]?.ToString() ?? string.Empty,
                    Email = reader["OfficialEmailId"]?.ToString() ?? string.Empty,
                    PayGroupId = ToInt(reader["PayGroupId"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee communication recipient load failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employee communication recipients.", ex);
        }
    }

    public async Task<EmployeeModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.EmployeeGetByIdStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@Id", id);

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.EmployeeGetByIdStoredProcedure, cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return MapEmployee(reader);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-by-id failed for {EmployeeId}", id);
            throw new DataAccessException("Unable to load employee details.", ex);
        }
    }

    public async Task<EmployeeModel?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select top 1 Id, EmpCode, ClientCode, Title, Name, MiddleName, LastName, Gender, DOB, DOJ, JoiningAppliedFrom,
                                  DOL, DOR, PayGroupId, LeaveGroupId, DepartmentID, CostCentreId, GradeId, DivisionId, DesignationId,
                                  CategoryId, LocationId, PTLocationId, TDSLocationId, State, PayModeId, Bank, ACNo, IFSCCode, PFNo,
                                  UANNo, AadhaarNo, ESINo, FatherName, CompanyAddress1, CompanyAddress2, CompanyCity, CompanyState,
                                  OfficialEmailId, MaritalStatusId, NoOfChildren, ReimbursementPayModeId, ReimbursementBank, ReimbursementAcNo,
                                  PreCompanyPFNo, PreCompanyUANNo, NewJoineePensionEligibility, ProcessStatusId, ActiveStatusId,
                                  IncEffectiveFrom, IncAppliedFrom, Col1, Col2, Col3, Col4, Col5, Col6, Col7, Col8, Col9, Col10,
                                  PANNo, LevelGroupId, ReimbursementIFSCCode, IsPFApplicable, IsESIApplicable, IsPensionApplicable,
                                  DORStatus, DOLStatus
                           from dbo.Employees
                           where EmpCode = @EmployeeCode;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return MapEmployee(reader);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-by-code failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to load employee by code.", ex);
        }
    }

    public async Task<EmployeeLookupModel> GetEmployeeMasterLookupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.EmployeeMasterLookupsStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.EmployeeMasterLookupsStoredProcedure, cancellationToken);
            var lookups = new EmployeeLookupModel
            {
                ActiveStatuses = _commonRepository.GetLookupList(reader)
            };

            await reader.NextResultAsync(cancellationToken);
            lookups.Titles = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.PayModes = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Banks = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.ProcessStatuses = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.PayGroups = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.LeaveGroups = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Departments = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Designations = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Levels = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Categories = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.CostCenters = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Locations = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Divisions = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.States = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.PtLocations = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.TdsLocations = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.MaritalStatuses = _commonRepository.GetLookupList(reader);
            await reader.NextResultAsync(cancellationToken);
            lookups.Grades = _commonRepository.GetLookupList(reader);

            return lookups;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee lookup load failed");
            throw new DataAccessException("Unable to load employee lookups.", ex);
        }
    }

    public async Task<bool> EmployeeCodeExistsAsync(string employeeCode, int currentEmployeeId, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.EmployeeExistsByCodeStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode);
            command.Parameters.AddWithValue("@CurrentEmployeeId", currentEmployeeId);

            var result = await ExecuteScalarOrThrowAsync(command, _options.EmployeeExistsByCodeStoredProcedure, cancellationToken);
            return Convert.ToBoolean(result);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee code duplication check failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to validate employee code.", ex);
        }
    }

    public async Task<int> SaveAsync(EmployeeModel model, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.EmployeeSaveStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddSaveParameters(command, model);
            var result = await ExecuteScalarOrThrowAsync(command, _options.EmployeeSaveStoredProcedure, cancellationToken);
            return Convert.ToInt32(result);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee save failed for {EmployeeCode}", model.EmployeeCode);
            throw new DataAccessException("Unable to save employee record.", ex);
        }
    }

    private static void AddSaveParameters(SqlCommand command, EmployeeModel model)
    {
        command.Parameters.AddWithValue("@Id", model.Id);
        command.Parameters.AddWithValue("@EmployeeCode", model.EmployeeCode);
        command.Parameters.AddWithValue("@ClientCode", model.ClientCode);
        command.Parameters.AddWithValue("@ActiveStatusId", DbValue(model.ActiveStatusId));
        command.Parameters.AddWithValue("@TitleId", DbValue(model.TitleId));
        command.Parameters.AddWithValue("@FirstName", DbValue(model.FirstName));
        command.Parameters.AddWithValue("@MiddleName", DbValue(model.MiddleName));
        command.Parameters.AddWithValue("@LastName", DbValue(model.LastName));
        command.Parameters.AddWithValue("@Gender", DbValue(model.Gender));
        command.Parameters.AddWithValue("@Dob", DbValue(model.Dob));
        command.Parameters.AddWithValue("@Doj", DbValue(model.Doj));
        command.Parameters.AddWithValue("@JoiningAppliedFrom", DbValue(model.JoiningAppliedFrom));
        command.Parameters.AddWithValue("@Dol", DbValue(model.Dol));
        command.Parameters.AddWithValue("@Dor", DbValue(model.Dor));
        command.Parameters.AddWithValue("@DolStatus", model.DolStatus);
        command.Parameters.AddWithValue("@DorStatus", model.DorStatus);
        command.Parameters.AddWithValue("@PayGroupId", DbValue(model.PayGroupId));
        command.Parameters.AddWithValue("@LeaveGroupId", DbValue(model.LeaveGroupId));
        command.Parameters.AddWithValue("@DepartmentId", DbValue(model.DepartmentId));
        command.Parameters.AddWithValue("@CostCenterId", DbValue(model.CostCenterId));
        command.Parameters.AddWithValue("@GradeId", DbValue(model.GradeId));
        command.Parameters.AddWithValue("@DivisionId", DbValue(model.DivisionId));
        command.Parameters.AddWithValue("@DesignationId", DbValue(model.DesignationId));
        command.Parameters.AddWithValue("@CategoryId", DbValue(model.CategoryId));
        command.Parameters.AddWithValue("@LocationId", DbValue(model.LocationId));
        command.Parameters.AddWithValue("@PtLocationId", DbValue(model.PtLocationId));
        command.Parameters.AddWithValue("@TdsLocationId", DbValue(model.TdsLocationId));
        command.Parameters.AddWithValue("@StateId", DbValue(model.StateId));
        command.Parameters.AddWithValue("@PayModeId", DbValue(model.PayModeId));
        command.Parameters.AddWithValue("@BankId", DbValue(model.BankId));
        command.Parameters.AddWithValue("@AccountNo", DbValue(model.AccountNo));
        command.Parameters.AddWithValue("@IfscCode", DbValue(model.IfscCode));
        command.Parameters.AddWithValue("@PfNo", DbValue(model.PfNo));
        command.Parameters.AddWithValue("@UanNo", DbValue(model.UanNo));
        command.Parameters.AddWithValue("@AadhaarNo", DbValue(model.AadhaarNo));
        command.Parameters.AddWithValue("@EsiNo", DbValue(model.EsiNo));
        command.Parameters.AddWithValue("@FatherName", DbValue(model.FatherName));
        command.Parameters.AddWithValue("@CompanyAddress1", DbValue(model.CompanyAddress1));
        command.Parameters.AddWithValue("@CompanyAddress2", DbValue(model.CompanyAddress2));
        command.Parameters.AddWithValue("@CompanyCity", DbValue(model.CompanyCity));
        command.Parameters.AddWithValue("@CompanyState", DbValue(model.CompanyState));
        command.Parameters.AddWithValue("@Email", DbValue(model.Email));
        command.Parameters.AddWithValue("@MaritalStatusId", DbValue(model.MaritalStatusId));
        command.Parameters.AddWithValue("@NoOfChildren", DbValue(model.NoOfChildren));
        command.Parameters.AddWithValue("@ReimbursementPayModeId", DbValue(model.ReimbursementPayModeId));
        command.Parameters.AddWithValue("@ReimbursementBankId", DbValue(model.ReimbursementBankId));
        command.Parameters.AddWithValue("@ReimbursementAcNo", DbValue(model.ReimbursementAcNo));
        command.Parameters.AddWithValue("@PreCompanyPfNo", DbValue(model.PreCompanyPfNo));
        command.Parameters.AddWithValue("@PreCompanyUanNo", DbValue(model.PreCompanyUanNo));
        command.Parameters.AddWithValue("@NewJoineePensionEligibility", model.NewJoineePensionEligibility);
        command.Parameters.AddWithValue("@ProcessStatusId", DbValue(model.ProcessStatusId));
        command.Parameters.AddWithValue("@IncEffectiveFrom", DbValue(model.IncEffectiveFrom));
        command.Parameters.AddWithValue("@IncAppliedFrom", DbValue(model.IncAppliedFrom));
        command.Parameters.AddWithValue("@Col1", DbValue(model.Col1));
        command.Parameters.AddWithValue("@Col2", DbValue(model.Col2));
        command.Parameters.AddWithValue("@Col3", DbValue(model.Col3));
        command.Parameters.AddWithValue("@Col4", DbValue(model.Col4));
        command.Parameters.AddWithValue("@Col5", DbValue(model.Col5));
        command.Parameters.AddWithValue("@Col6", DbValue(model.Col6));
        command.Parameters.AddWithValue("@Col7", DbValue(model.Col7));
        command.Parameters.AddWithValue("@Col8", DbValue(model.Col8));
        command.Parameters.AddWithValue("@Col9", DbValue(model.Col9));
        command.Parameters.AddWithValue("@Col10", DbValue(model.Col10));
        command.Parameters.AddWithValue("@PanNo", DbValue(model.PanNo));
        command.Parameters.AddWithValue("@LevelGroupId", DbValue(model.LevelGroupId));
        command.Parameters.AddWithValue("@ReimbursementIfscCode", DbValue(model.ReimbursementIfscCode));
        command.Parameters.AddWithValue("@PfApplicable", model.PfApplicable);
        command.Parameters.AddWithValue("@EsiApplicable", model.EsiApplicable);
        command.Parameters.AddWithValue("@PensionApplicable", model.PensionApplicable);
    }

    private static EmployeeModel MapEmployee(SqlDataReader reader)
    {
        return new EmployeeModel
        {
            Id = ToInt(reader["Id"]),
            EmployeeCode = reader["EmpCode"]?.ToString() ?? string.Empty,
            ClientCode = reader["ClientCode"]?.ToString() ?? string.Empty,
            TitleId = ToInt(reader["Title"]),
            FirstName = reader["Name"]?.ToString() ?? string.Empty,
            MiddleName = reader["MiddleName"]?.ToString() ?? string.Empty,
            LastName = reader["LastName"]?.ToString() ?? string.Empty,
            Gender = reader["Gender"]?.ToString() ?? string.Empty,
            Dob = ToNullableDate(reader["DOB"]),
            Doj = ToNullableDate(reader["DOJ"]),
            JoiningAppliedFrom = ToNullableDate(reader["JoiningAppliedFrom"]),
            Dol = ToNullableDate(reader["DOL"]),
            Dor = ToNullableDate(reader["DOR"]),
            DolStatus = ToBool(reader["DOLStatus"]),
            DorStatus = ToBool(reader["DORStatus"]),
            PayGroupId = ToInt(reader["PayGroupId"]),
            LeaveGroupId = ToInt(reader["LeaveGroupId"]),
            DepartmentId = ToInt(reader["DepartmentID"]),
            CostCenterId = ToInt(reader["CostCentreId"]),
            GradeId = ToInt(reader["GradeId"]),
            DivisionId = ToInt(reader["DivisionId"]),
            DesignationId = ToInt(reader["DesignationId"]),
            CategoryId = ToInt(reader["CategoryId"]),
            LocationId = ToInt(reader["LocationId"]),
            PtLocationId = ToInt(reader["PTLocationId"]),
            TdsLocationId = ToInt(reader["TDSLocationId"]),
            StateId = ToInt(reader["State"]),
            PayModeId = ToInt(reader["PayModeId"]),
            BankId = ToInt(reader["Bank"]),
            AccountNo = reader["ACNo"]?.ToString() ?? string.Empty,
            IfscCode = reader["IFSCCode"]?.ToString() ?? string.Empty,
            PfNo = reader["PFNo"]?.ToString() ?? string.Empty,
            UanNo = reader["UANNo"]?.ToString() ?? string.Empty,
            AadhaarNo = reader["AadhaarNo"]?.ToString() ?? string.Empty,
            EsiNo = reader["ESINo"]?.ToString() ?? string.Empty,
            FatherName = reader["FatherName"]?.ToString() ?? string.Empty,
            CompanyAddress1 = reader["CompanyAddress1"]?.ToString() ?? string.Empty,
            CompanyAddress2 = reader["CompanyAddress2"]?.ToString() ?? string.Empty,
            CompanyCity = reader["CompanyCity"]?.ToString() ?? string.Empty,
            CompanyState = reader["CompanyState"]?.ToString() ?? string.Empty,
            Email = reader["OfficialEmailId"]?.ToString() ?? string.Empty,
            MaritalStatusId = ToInt(reader["MaritalStatusId"]),
            NoOfChildren = reader["NoOfChildren"] == DBNull.Value ? null : Convert.ToInt32(reader["NoOfChildren"]),
            ReimbursementPayModeId = ToInt(reader["ReimbursementPayModeId"]),
            ReimbursementBankId = ToInt(reader["ReimbursementBank"]),
            ReimbursementAcNo = reader["ReimbursementAcNo"]?.ToString() ?? string.Empty,
            PreCompanyPfNo = reader["PreCompanyPFNo"]?.ToString() ?? string.Empty,
            PreCompanyUanNo = reader["PreCompanyUANNo"]?.ToString() ?? string.Empty,
            NewJoineePensionEligibility = ToBool(reader["NewJoineePensionEligibility"]),
            ProcessStatusId = ToInt(reader["ProcessStatusId"]),
            ActiveStatusId = ToInt(reader["ActiveStatusId"]),
            IncEffectiveFrom = ToNullableDate(reader["IncEffectiveFrom"]),
            IncAppliedFrom = ToNullableDate(reader["IncAppliedFrom"]),
            Col1 = reader["Col1"]?.ToString() ?? string.Empty,
            Col2 = reader["Col2"]?.ToString() ?? string.Empty,
            Col3 = reader["Col3"]?.ToString() ?? string.Empty,
            Col4 = reader["Col4"]?.ToString() ?? string.Empty,
            Col5 = reader["Col5"]?.ToString() ?? string.Empty,
            Col6 = reader["Col6"]?.ToString() ?? string.Empty,
            Col7 = reader["Col7"]?.ToString() ?? string.Empty,
            Col8 = reader["Col8"]?.ToString() ?? string.Empty,
            Col9 = reader["Col9"]?.ToString() ?? string.Empty,
            Col10 = reader["Col10"]?.ToString() ?? string.Empty,
            PanNo = reader["PANNo"]?.ToString() ?? string.Empty,
            LevelGroupId = ToInt(reader["LevelGroupId"]),
            ReimbursementIfscCode = reader["ReimbursementIFSCCode"]?.ToString() ?? string.Empty,
            PfApplicable = ToBool(reader["IsPFApplicable"]),
            EsiApplicable = ToBool(reader["IsESIApplicable"]),
            PensionApplicable = ToBool(reader["IsPensionApplicable"])
        };
    }

    private static async Task<SqlDataReader> ExecuteReaderOrThrowAsync(SqlCommand command, string procedureName, CancellationToken cancellationToken)
    {
        try
        {
            return await command.ExecuteReaderAsync(cancellationToken);
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            throw new InvalidOperationException($"Required stored procedure {procedureName} not found", ex);
        }
    }

    private static async Task<object> ExecuteScalarOrThrowAsync(SqlCommand command, string procedureName, CancellationToken cancellationToken)
    {
        try
        {
            return (await command.ExecuteScalarAsync(cancellationToken)) ?? 0;
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            throw new InvalidOperationException($"Required stored procedure {procedureName} not found", ex);
        }
    }

    private static bool IsMissingStoredProcedure(SqlException ex)
    {
        return ex.Number == 2812;
    }

    private static object DbValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
    }

    private static object DbValue(int value)
    {
        return value <= 0 ? DBNull.Value : value;
    }

    private static object DbValue(int? value)
    {
        return !value.HasValue || value.Value <= 0 ? DBNull.Value : value.Value;
    }

    private static object DbValue(DateTime? value)
    {
        return value.HasValue ? value.Value : DBNull.Value;
    }

    private static int ToInt(object value)
    {
        return value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }

    private static bool ToBool(object value)
    {
        return value != DBNull.Value && Convert.ToBoolean(value);
    }

    private static DateTime? ToNullableDate(object value)
    {
        return value == DBNull.Value ? null : Convert.ToDateTime(value);
    }
}
