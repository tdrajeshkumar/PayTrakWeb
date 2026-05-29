CREATE OR ALTER PROCEDURE dbo.sp_Employee_Save
    @Id INT,
    @EmployeeCode NVARCHAR(60),
    @ClientCode NVARCHAR(60) = NULL,
    @ActiveStatusId INT,
    @TitleId INT = NULL,
    @FirstName NVARCHAR(MAX) = NULL,
    @MiddleName NVARCHAR(MAX) = NULL,
    @LastName NVARCHAR(MAX) = NULL,
    @Gender CHAR(2) = NULL,
    @Dob DATETIME = NULL,
    @Doj DATETIME = NULL,
    @JoiningAppliedFrom DATETIME = NULL,
    @Dol DATETIME = NULL,
    @Dor DATETIME = NULL,
    @DolStatus BIT,
    @DorStatus BIT,
    @PayGroupId INT = NULL,
    @LeaveGroupId INT = NULL,
    @DepartmentId INT = NULL,
    @CostCenterId INT = NULL,
    @GradeId INT = NULL,
    @DivisionId INT = NULL,
    @DesignationId INT = NULL,
    @CategoryId INT = NULL,
    @LocationId INT = NULL,
    @PtLocationId INT = NULL,
    @TdsLocationId INT = NULL,
    @StateId INT = NULL,
    @PayModeId INT = NULL,
    @BankId INT = NULL,
    @AccountNo NVARCHAR(MAX) = NULL,
    @IfscCode NVARCHAR(MAX) = NULL,
    @PfNo NVARCHAR(MAX) = NULL,
    @UanNo NVARCHAR(MAX) = NULL,
    @AadhaarNo NVARCHAR(MAX) = NULL,
    @EsiNo NVARCHAR(MAX) = NULL,
    @FatherName NVARCHAR(MAX) = NULL,
    @CompanyAddress1 NVARCHAR(MAX) = NULL,
    @CompanyAddress2 NVARCHAR(MAX) = NULL,
    @CompanyCity NVARCHAR(MAX) = NULL,
    @CompanyState NVARCHAR(MAX) = NULL,
    @Email NVARCHAR(MAX) = NULL,
    @MaritalStatusId INT = NULL,
    @NoOfChildren INT = NULL,
    @ReimbursementPayModeId INT = NULL,
    @ReimbursementBankId INT = NULL,
    @ReimbursementAcNo NVARCHAR(60) = NULL,
    @PreCompanyPfNo NVARCHAR(60) = NULL,
    @PreCompanyUanNo NVARCHAR(60) = NULL,
    @NewJoineePensionEligibility BIT = 0,
    @ProcessStatusId INT = NULL,
    @IncEffectiveFrom DATETIME = NULL,
    @IncAppliedFrom DATETIME = NULL,
    @Col1 NVARCHAR(MAX) = NULL,
    @Col2 NVARCHAR(MAX) = NULL,
    @Col3 NVARCHAR(MAX) = NULL,
    @Col4 NVARCHAR(MAX) = NULL,
    @Col5 NVARCHAR(MAX) = NULL,
    @Col6 NVARCHAR(MAX) = NULL,
    @Col7 NVARCHAR(MAX) = NULL,
    @Col8 NVARCHAR(MAX) = NULL,
    @Col9 NVARCHAR(MAX) = NULL,
    @Col10 NVARCHAR(MAX) = NULL,
    @PanNo NVARCHAR(MAX) = NULL,
    @LevelGroupId INT = NULL,
    @ReimbursementIfscCode NVARCHAR(MAX) = NULL,
    @PfApplicable BIT = 0,
    @EsiApplicable BIT = 0,
    @PensionApplicable BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Id = 0
        BEGIN
            INSERT INTO dbo.Employees
            (
                EmpCode, ClientCode, Title, Name, MiddleName, LastName, Gender, DOB, DOJ, JoiningAppliedFrom,
                DOL, DOR, PayGroupId, LeaveGroupId, DepartmentID, CostCentreId, GradeId, DivisionId,
                DesignationId, CategoryId, LocationId, PTLocationId, TDSLocationId, State, PayModeId, Bank,
                ACNo, IFSCCode, PFNo, UANNo, AadhaarNo, ESINo, FatherName, CompanyAddress1, CompanyAddress2,
                CompanyCity, CompanyState, OfficialEmailId, MaritalStatusId, NoOfChildren, ReimbursementPayModeId,
                ReimbursementBank, ReimbursementAcNo, PreCompanyPFNo, PreCompanyUANNo, NewJoineePensionEligibility,
                ProcessStatusId, ActiveStatusId, IncEffectiveFrom, IncAppliedFrom, Col1, Col2, Col3, Col4, Col5,
                Col6, Col7, Col8, Col9, Col10, CreatedOn, CreatedBy, PANNo, LevelGroupId, ReimbursementIFSCCode,
                DOLStatus, DORStatus, IsPFApplicable, IsESIApplicable, IsPensionApplicable
            )
            VALUES
            (
                @EmployeeCode, @ClientCode, @TitleId, @FirstName, @MiddleName, @LastName, @Gender, @Dob, @Doj, @JoiningAppliedFrom,
                @Dol, @Dor, @PayGroupId, @LeaveGroupId, @DepartmentId, @CostCenterId, @GradeId, @DivisionId,
                @DesignationId, @CategoryId, @LocationId, @PtLocationId, @TdsLocationId, @StateId, @PayModeId, @BankId,
                @AccountNo, @IfscCode, @PfNo, @UanNo, @AadhaarNo, @EsiNo, @FatherName, @CompanyAddress1, @CompanyAddress2,
                @CompanyCity, @CompanyState, @Email, @MaritalStatusId, @NoOfChildren, @ReimbursementPayModeId,
                @ReimbursementBankId, @ReimbursementAcNo, @PreCompanyPfNo, @PreCompanyUanNo, @NewJoineePensionEligibility,
                @ProcessStatusId, @ActiveStatusId, @IncEffectiveFrom, @IncAppliedFrom, @Col1, @Col2, @Col3, @Col4, @Col5,
                @Col6, @Col7, @Col8, @Col9, @Col10, GETDATE(), 'Web', @PanNo, @LevelGroupId, @ReimbursementIfscCode,
                @DolStatus, @DorStatus, @PfApplicable, @EsiApplicable, @PensionApplicable
            );

            DECLARE @NewId INT = CAST(SCOPE_IDENTITY() AS int);
            COMMIT TRANSACTION;
            SELECT @NewId AS Id;
            RETURN;
        END;

        UPDATE dbo.Employees
        SET
            EmpCode = @EmployeeCode,
            ClientCode = @ClientCode,
            Title = @TitleId,
            Name = @FirstName,
            MiddleName = @MiddleName,
            LastName = @LastName,
            Gender = @Gender,
            DOB = @Dob,
            DOJ = @Doj,
            JoiningAppliedFrom = @JoiningAppliedFrom,
            DOL = @Dol,
            DOR = @Dor,
            DOLStatus = @DolStatus,
            DORStatus = @DorStatus,
            PayGroupId = @PayGroupId,
            LeaveGroupId = @LeaveGroupId,
            DepartmentID = @DepartmentId,
            CostCentreId = @CostCenterId,
            GradeId = @GradeId,
            DivisionId = @DivisionId,
            DesignationId = @DesignationId,
            CategoryId = @CategoryId,
            LocationId = @LocationId,
            PTLocationId = @PtLocationId,
            TDSLocationId = @TdsLocationId,
            State = @StateId,
            PayModeId = @PayModeId,
            Bank = @BankId,
            ACNo = @AccountNo,
            IFSCCode = @IfscCode,
            PFNo = @PfNo,
            UANNo = @UanNo,
            AadhaarNo = @AadhaarNo,
            ESINo = @EsiNo,
            FatherName = @FatherName,
            CompanyAddress1 = @CompanyAddress1,
            CompanyAddress2 = @CompanyAddress2,
            CompanyCity = @CompanyCity,
            CompanyState = @CompanyState,
            OfficialEmailId = @Email,
            MaritalStatusId = @MaritalStatusId,
            NoOfChildren = @NoOfChildren,
            ReimbursementPayModeId = @ReimbursementPayModeId,
            ReimbursementBank = @ReimbursementBankId,
            ReimbursementAcNo = @ReimbursementAcNo,
            PreCompanyPFNo = @PreCompanyPfNo,
            PreCompanyUANNo = @PreCompanyUanNo,
            NewJoineePensionEligibility = @NewJoineePensionEligibility,
            ProcessStatusId = @ProcessStatusId,
            ActiveStatusId = @ActiveStatusId,
            IncEffectiveFrom = @IncEffectiveFrom,
            IncAppliedFrom = @IncAppliedFrom,
            Col1 = @Col1,
            Col2 = @Col2,
            Col3 = @Col3,
            Col4 = @Col4,
            Col5 = @Col5,
            Col6 = @Col6,
            Col7 = @Col7,
            Col8 = @Col8,
            Col9 = @Col9,
            Col10 = @Col10,
            PANNo = @PanNo,
            LevelGroupId = @LevelGroupId,
            ReimbursementIFSCCode = @ReimbursementIfscCode,
            IsPFApplicable = @PfApplicable,
            IsESIApplicable = @EsiApplicable,
            IsPensionApplicable = @PensionApplicable
        WHERE CAST(Id AS int) = @Id;

        COMMIT TRANSACTION;
        SELECT @Id AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;
    END CATCH;
END;
