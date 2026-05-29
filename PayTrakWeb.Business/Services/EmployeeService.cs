using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Business.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IEmployeeRepository employeeRepository, ILogger<EmployeeService> logger)
    {
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<EmployeeGridDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var employees = await _employeeRepository.GetAllAsync(cancellationToken);
            return employees.Select(MapGridDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-all failed");
            throw;
        }
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
            return employee is null ? null : MapDto(employee);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-by-id failed for {EmployeeId}", id);
            throw;
        }
    }

    public async Task<EmployeeDto?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        try
        {
            var employee = await _employeeRepository.GetByEmployeeCodeAsync(employeeCode, cancellationToken);
            return employee is null ? null : MapDto(employee);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-by-code failed for {EmployeeCode}", employeeCode);
            throw;
        }
    }

    public async Task<EmployeeMasterLookupsDto> GetEmployeeMasterLookupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var lookups = await _employeeRepository.GetEmployeeMasterLookupsAsync(cancellationToken);
            return new EmployeeMasterLookupsDto
            {
                ActiveStatuses = MapLookup(lookups.ActiveStatuses),
                Titles = MapLookup(lookups.Titles),
                PayModes = MapLookup(lookups.PayModes),
                Banks = MapLookup(lookups.Banks),
                ProcessStatuses = MapLookup(lookups.ProcessStatuses),
                PayGroups = MapLookup(lookups.PayGroups),
                LeaveGroups = MapLookup(lookups.LeaveGroups),
                Departments = MapLookup(lookups.Departments),
                Designations = MapLookup(lookups.Designations),
                Levels = MapLookup(lookups.Levels),
                Categories = MapLookup(lookups.Categories),
                CostCenters = MapLookup(lookups.CostCenters),
                Locations = MapLookup(lookups.Locations),
                Divisions = MapLookup(lookups.Divisions),
                States = MapLookup(lookups.States),
                PtLocations = MapLookup(lookups.PtLocations),
                TdsLocations = MapLookup(lookups.TdsLocations),
                MaritalStatuses = MapLookup(lookups.MaritalStatuses),
                Grades = MapLookup(lookups.Grades)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee lookup load failed");
            throw;
        }
    }

    public async Task<OperationResultDto> SaveAsync(EmployeeSaveRequestDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            Validate(dto);

            if (await _employeeRepository.EmployeeCodeExistsAsync(dto.EmployeeCode.Trim(), dto.Id, cancellationToken))
            {
                throw new AppException("Employee code already exists");
            }

            var savedId = await _employeeRepository.SaveAsync(MapModel(dto), cancellationToken);

            return new OperationResultDto
            {
                Success = true,
                Id = savedId,
                Message = dto.Id == 0
                    ? $"Employee saved successfully (ID: {savedId})"
                    : "Employee updated successfully"
            };
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Employee save failed");
            throw;
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Employee save failed");
            throw;
        }
    }

    private void Validate(EmployeeSaveRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.EmployeeCode))
        {
            throw new AppException("Employee code is required");
        }

        if (string.IsNullOrWhiteSpace(dto.FirstName))
        {
            throw new AppException("First name is required");
        }

        if (dto.PayGroupId <= 0)
        {
            throw new AppException("Pay group is required");
        }

        if (!dto.Dob.HasValue)
        {
            throw new AppException("Date of birth is required");
        }

        if (!dto.Doj.HasValue)
        {
            throw new AppException("Date of joining is required");
        }

        if (string.IsNullOrWhiteSpace(dto.Gender))
        {
            throw new AppException("Gender is required");
        }

        if (dto.PayModeId <= 0)
        {
            throw new AppException("Pay mode is required");
        }

        if (dto.Dor.HasValue && dto.Doj.Value.Date > dto.Dor.Value.Date)
        {
            throw new AppException("Date of joining cannot exceed date of resignation");
        }

        if (dto.Dol.HasValue && dto.Doj.Value.Date > dto.Dol.Value.Date)
        {
            throw new AppException("Date of joining cannot exceed date of leaving");
        }
    }

    private static EmployeeGridDto MapGridDto(EmployeeGridModel model)
    {
        return new EmployeeGridDto
        {
            Id = model.Id,
            EmployeeCode = model.EmployeeCode,
            EmployeeName = model.EmployeeName,
            DepartmentName = model.DepartmentName,
            StatusName = model.StatusName
        };
    }

    private static EmployeeDto MapDto(EmployeeModel model)
    {
        return new EmployeeDto
        {
            Id = model.Id,
            EmployeeCode = model.EmployeeCode,
            ClientCode = model.ClientCode,
            Personal = new EmployeePersonalInfoDto
            {
                ActiveStatusId = model.ActiveStatusId,
                TitleId = model.TitleId,
                FirstName = model.FirstName,
                MiddleName = model.MiddleName,
                LastName = model.LastName,
                Gender = model.Gender,
                Dob = model.Dob,
                Doj = model.Doj,
                JoiningAppliedFrom = model.JoiningAppliedFrom,
                Dol = model.Dol,
                Dor = model.Dor,
                DolStatus = model.DolStatus,
                DorStatus = model.DorStatus,
                MaritalStatusId = model.MaritalStatusId,
                NoOfChildren = model.NoOfChildren,
                ProcessStatusId = model.ProcessStatusId,
                FatherName = model.FatherName,
                Email = model.Email
            },
            Official = new EmployeeOfficialInfoDto
            {
                PayGroupId = model.PayGroupId,
                LeaveGroupId = model.LeaveGroupId,
                DepartmentId = model.DepartmentId,
                DesignationId = model.DesignationId,
                LevelGroupId = model.LevelGroupId,
                GradeId = model.GradeId,
                CategoryId = model.CategoryId,
                DivisionId = model.DivisionId,
                CostCenterId = model.CostCenterId,
                StateId = model.StateId,
                LocationId = model.LocationId,
                PtLocationId = model.PtLocationId,
                TdsLocationId = model.TdsLocationId,
                CompanyAddress1 = model.CompanyAddress1,
                CompanyAddress2 = model.CompanyAddress2,
                CompanyCity = model.CompanyCity,
                CompanyState = model.CompanyState,
                PreCompanyPfNo = model.PreCompanyPfNo,
                PreCompanyUanNo = model.PreCompanyUanNo,
                NewJoineePensionEligibility = model.NewJoineePensionEligibility,
                IncEffectiveFrom = model.IncEffectiveFrom,
                IncAppliedFrom = model.IncAppliedFrom
            },
            Statutory = new EmployeeStatutoryInfoDto
            {
                PayModeId = model.PayModeId,
                BankId = model.BankId,
                AccountNo = model.AccountNo,
                IfscCode = model.IfscCode,
                PfNo = model.PfNo,
                UanNo = model.UanNo,
                EsiNo = model.EsiNo,
                PanNo = model.PanNo,
                AadhaarNo = model.AadhaarNo,
                ReimbursementPayModeId = model.ReimbursementPayModeId,
                ReimbursementBankId = model.ReimbursementBankId,
                ReimbursementAcNo = model.ReimbursementAcNo,
                ReimbursementIfscCode = model.ReimbursementIfscCode,
                PfApplicable = model.PfApplicable,
                EsiApplicable = model.EsiApplicable,
                PensionApplicable = model.PensionApplicable
            },
            Common = new EmployeeCommonInfoDto
            {
                Col1 = model.Col1,
                Col2 = model.Col2,
                Col3 = model.Col3,
                Col4 = model.Col4,
                Col5 = model.Col5,
                Col6 = model.Col6,
                Col7 = model.Col7,
                Col8 = model.Col8,
                Col9 = model.Col9,
                Col10 = model.Col10
            }
        };
    }

    private static EmployeeModel MapModel(EmployeeSaveRequestDto dto)
    {
        return new EmployeeModel
        {
            Id = dto.Id,
            EmployeeCode = dto.EmployeeCode.Trim(),
            ClientCode = dto.ClientCode.Trim(),
            ActiveStatusId = dto.ActiveStatusId,
            TitleId = dto.TitleId,
            FirstName = dto.FirstName.Trim(),
            MiddleName = dto.MiddleName.Trim(),
            LastName = dto.LastName.Trim(),
            Gender = dto.Gender.Trim(),
            Dob = dto.Dob,
            Doj = dto.Doj,
            JoiningAppliedFrom = dto.JoiningAppliedFrom,
            Dol = dto.Dol,
            Dor = dto.Dor,
            DolStatus = dto.DolStatus,
            DorStatus = dto.DorStatus,
            PayModeId = dto.PayModeId,
            BankId = dto.BankId,
            AccountNo = dto.AccountNo.Trim(),
            IfscCode = dto.IfscCode.Trim(),
            PfNo = dto.PfNo.Trim(),
            UanNo = dto.UanNo.Trim(),
            EsiNo = dto.EsiNo.Trim(),
            PanNo = dto.PanNo.Trim(),
            AadhaarNo = dto.AadhaarNo.Trim(),
            ReimbursementPayModeId = dto.ReimbursementPayModeId,
            ReimbursementBankId = dto.ReimbursementBankId,
            ReimbursementAcNo = dto.ReimbursementAcNo.Trim(),
            ReimbursementIfscCode = dto.ReimbursementIfscCode.Trim(),
            IncEffectiveFrom = dto.IncEffectiveFrom,
            IncAppliedFrom = dto.IncAppliedFrom,
            FatherName = dto.FatherName.Trim(),
            Email = dto.Email.Trim(),
            MaritalStatusId = dto.MaritalStatusId,
            NoOfChildren = dto.NoOfChildren,
            ProcessStatusId = dto.ProcessStatusId,
            PayGroupId = dto.PayGroupId,
            LeaveGroupId = dto.LeaveGroupId,
            DepartmentId = dto.DepartmentId,
            DesignationId = dto.DesignationId,
            LevelGroupId = dto.LevelGroupId,
            GradeId = dto.GradeId,
            CategoryId = dto.CategoryId,
            DivisionId = dto.DivisionId,
            CostCenterId = dto.CostCenterId,
            StateId = dto.StateId,
            LocationId = dto.LocationId,
            PtLocationId = dto.PtLocationId,
            TdsLocationId = dto.TdsLocationId,
            CompanyAddress1 = dto.CompanyAddress1.Trim(),
            CompanyAddress2 = dto.CompanyAddress2.Trim(),
            CompanyCity = dto.CompanyCity.Trim(),
            CompanyState = dto.CompanyState.Trim(),
            PreCompanyPfNo = dto.PreCompanyPfNo.Trim(),
            PreCompanyUanNo = dto.PreCompanyUanNo.Trim(),
            NewJoineePensionEligibility = dto.NewJoineePensionEligibility,
            PfApplicable = dto.PfApplicable,
            EsiApplicable = dto.EsiApplicable,
            PensionApplicable = dto.PensionApplicable,
            Col1 = dto.Col1.Trim(),
            Col2 = dto.Col2.Trim(),
            Col3 = dto.Col3.Trim(),
            Col4 = dto.Col4.Trim(),
            Col5 = dto.Col5.Trim(),
            Col6 = dto.Col6.Trim(),
            Col7 = dto.Col7.Trim(),
            Col8 = dto.Col8.Trim(),
            Col9 = dto.Col9.Trim(),
            Col10 = dto.Col10.Trim()
        };
    }

    private static IReadOnlyList<LookupItemDto> MapLookup(IReadOnlyList<LookupItemModel> source)
    {
        return source.Select(x => new LookupItemDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
    }
}
