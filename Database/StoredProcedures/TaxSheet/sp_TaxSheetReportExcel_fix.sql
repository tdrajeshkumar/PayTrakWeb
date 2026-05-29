-- =====================================================================
-- Fix: TaxSheetReportExcel
-- Root cause: when @FYStartDate / @FYEndDate are NULL (no row in
--   TempFinalTaxRegisterView for the requested employee + period),
--   @YearlyCalendar remains empty, the column-SELECT loop builds an
--   empty @Query string, and the final dynamic SQL becomes
--   "select EmpCode,'X' AS ShortName , from dbo.Employees..."
--   which causes SQL Error 156 (Incorrect syntax near 'from').
-- Fix: guard the @FinalQuery build with an early-exit when @FYStartDate
--   is NULL, returning empty-but-valid result sets so the C# mapper
--   receives three tables without crashing.
-- =====================================================================

USE [PaytrakTest1Confirm];
GO

ALTER PROCEDURE [dbo].[TaxSheetReportExcel]
(
    @EmpCode             nvarchar(max),
    @WagePeriodStartDate [DATE],
    @WagePeriodEndDate   [DATE]
)
AS
BEGIN
    SET NOCOUNT ON;
    SET ARITHABORT ON;

    DECLARE @FYStartDate [DATE]
    DECLARE @FYEndDate   [DATE]

    SET @FYStartDate = (SELECT FYSTARTDATE FROM TempFinalTaxRegisterView
                        WHERE  WAGEPERIODSTARTDATE = @WagePeriodStartDate AND EMPCODE = @EmpCode)
    SET @FYEndDate   = (SELECT FYENDDATE   FROM TempFinalTaxRegisterView
                        WHERE  WAGEPERIODSTARTDATE = @WagePeriodStartDate AND EMPCODE = @EmpCode)

    -- ----------------------------------------------------------------
    -- Guard: if payroll has not been processed for this employee/period
    -- there is no FY context. Return empty result sets so the caller
    -- receives a valid (empty) workbook rather than a runtime error.
    -- ----------------------------------------------------------------
    IF @FYStartDate IS NULL OR @FYEndDate IS NULL
    BEGIN
        -- Result set 1 – employee (empty)
        SELECT TOP 0 EmpCode, Name, DESIGNATION_Description AS DESIGNATION,
                     PANNO, DOJ, DOL
        FROM   EMPLOYEEVIEW WHERE 1 = 0;

        -- Result set 2 – gross salary rows (empty)
        SELECT TOP 0
            CAST(NULL AS int)          AS [S.NO],
            CAST(NULL AS nvarchar(100)) AS DESCRIPTION,
            CAST(NULL AS numeric(18,2)) AS APRIL,
            CAST(NULL AS numeric(18,2)) AS MAY,
            CAST(NULL AS numeric(18,2)) AS JUNE,
            CAST(NULL AS numeric(18,2)) AS JULY,
            CAST(NULL AS numeric(18,2)) AS AUG,
            CAST(NULL AS numeric(18,2)) AS SEP,
            CAST(NULL AS numeric(18,2)) AS OCT,
            CAST(NULL AS numeric(18,2)) AS NOV,
            CAST(NULL AS numeric(18,2)) AS DEC,
            CAST(NULL AS numeric(18,2)) AS JAN,
            CAST(NULL AS numeric(18,2)) AS FEB,
            CAST(NULL AS numeric(18,2)) AS MAR,
            CAST(NULL AS numeric(18,2)) AS [GROSS SALARY]
        WHERE 1 = 0;

        -- Result set 3 – tax detail rows (empty)
        SELECT TOP 0
            CAST(NULL AS int)          AS ID,
            CAST(NULL AS varchar(100)) AS COL1,
            CAST(NULL AS numeric(18,2)) AS COL2,
            CAST(NULL AS varchar(100)) AS COL3,
            CAST(NULL AS numeric(18,2)) AS COL4,
            CAST(NULL AS varchar(100)) AS COL5,
            CAST(NULL AS numeric(18,2)) AS COL6,
            CAST(NULL AS varchar(100)) AS COL7,
            CAST(NULL AS varchar(100)) AS COL8
        WHERE 1 = 0;

        RETURN;
    END

    DECLARE @FixedYTD         [VARCHAR](MAX)
    DECLARE @FixedProjection  [VARCHAR](MAX)
    DECLARE @Query            [VARCHAR](MAX)
    DECLARE @FinalQuery       [VARCHAR](MAX)
    DECLARE @ComponentShortName [VARCHAR](10)
    DECLARE @DOl              datetime

    SET @DOl = (SELECT dol FROM Employees WHERE EmpCode = @EmpCode)

    DECLARE @YearlyCalendar TABLE
    (
        [MonthStart]  [Date],
        [Columns]     [VARCHAR](MAX),
        [TableName]   [VARCHAR](100),
        [WorkDays]    int,
        [DolworkDdays] int DEFAULT 0
    )

    DECLARE @MonthDetails TABLE
    (
        [S.No]          int          IDENTITY(1,1),
        EmpCode         nvarchar(10),
        DESCRIPTION     nvarchar(10),
        [COMPONENT TYPE] nvarchar(20),
        APRIL           numeric(18,2),
        MAY             numeric(18,2),
        JUNE            numeric(18,2),
        JULY            numeric(18,2),
        AUG             numeric(18,2),
        SEP             numeric(18,2),
        OCT             numeric(18,2),
        NOV             numeric(18,2),
        DEC             numeric(18,2),
        JAN             numeric(18,2),
        FEB             numeric(18,2),
        MAR             numeric(18,2),
        [GROSS SALARY]  numeric(18,2)
    )

    INSERT INTO @YearlyCalendar ([MonthStart])
    SELECT [MonthStartDate] FROM [DBO].[CreateFinancialMonths](@FYStartDate, @FYEndDate)

    UPDATE @YearlyCalendar SET [TableName] = 'TempFinalSalaryPaySheetView'
    UPDATE @YearlyCalendar SET [TableName] = 'TempFinalSalaryPaySheetView' WHERE [MonthStart] = @WagePeriodStartDate
    UPDATE @YearlyCalendar SET [TableName] = 'EMPFIXEDSALARYMASTER'        WHERE [MonthStart] > @WagePeriodStartDate

    UPDATE @YearlyCalendar
    SET    [WorkDays] = DATEDIFF(day,
                           DATEADD(day, 1-DAY([MonthStart]), [MonthStart]),
                           DATEADD(month, 1, DATEADD(day, 1-DAY([MonthStart]), [MonthStart])))
    WHERE  TableName LIKE 'EMPFIXEDSALARYMASTER'

    UPDATE @YearlyCalendar
    SET    [DolworkDdays] = CASE WHEN 0 > DATEDIFF(DAY, [MonthStart], @DOl)
                                 THEN 0
                                 ELSE DATEDIFF(DAY, [MonthStart], @DOl) + 1
                            END
    WHERE  TableName LIKE 'EMPFIXEDSALARYMASTER'

    UPDATE @YearlyCalendar SET DolworkDdays = 0 WHERE [TableName] = 'EMPFIXEDSALARYMASTER'

    IF (@DOl > @WagePeriodEndDate)
        SET @DOl = NULL

    SET @FixedYTD   = ''
    SET @FinalQuery = ''

    DECLARE @FixedEarnings TABLE ([FixedEarningColumns] [VARCHAR](100), [IsProcessed] [BIT])
    DECLARE @YTD            TABLE ([YTDColumnNames]     [VARCHAR](100))
    DECLARE @PROJECTION     TABLE ([ProjectionColumnNames] [VARCHAR](100))

    DECLARE @Fixed VARCHAR(500)
    SET @Fixed = 'EARNED,ARREARS,ADJUSTMENTS'

    INSERT INTO @FixedEarnings ([FixedEarningColumns], [IsProcessed])
    SELECT ShortName, 0
    FROM   [DBO].[ComponentMaster] A
           CROSS JOIN [DBO].[SPLIT](@Fixed, ',') B
    WHERE  CalculationTypeId = 1 AND DataTypeId = 2 AND ComponentTypeId = 2

    WHILE EXISTS (SELECT TOP 1 1 FROM @FixedEarnings WHERE ISPROCESSED = 0)
    BEGIN
        SET @FixedYTD       = ''
        SET @FixedProjection = ''
        SET @Query           = ''
        SET @ComponentShortName = ''

        DELETE FROM @YTD
        DELETE FROM @PROJECTION

        SELECT TOP 1 @ComponentShortName = [FixedEarningColumns]
        FROM   @FixedEarnings
        WHERE  IsProcessed = 0

        INSERT INTO @YTD ([YTDColumnNames])
        SELECT @ComponentShortName + '_' + Cola FROM [DBO].[SPLIT](@Fixed, ',')

        SELECT @FixedYTD = @FixedYTD + [YTDColumnNames] + '+'
        FROM   @YTD

        IF RIGHT(@FixedYTD, 1) = '+'
            SET @FixedYTD = LEFT(@FixedYTD, LEN(@FixedYTD) - 1)

        SET @FixedProjection = @ComponentShortName

        UPDATE @YearlyCalendar SET [Columns] = @FixedYTD         WHERE [MonthStart] <= @WagePeriodStartDate
        UPDATE @YearlyCalendar SET [Columns] = @FixedProjection   WHERE [MonthStart] >  @WagePeriodStartDate

        SET @Query = ''

        SELECT @Query = @Query + '( SELECT ' + [Columns] + ' FROM ' + [TableName]
                                + ' WHERE WagePeriodStartDate = ''' + CONVERT(VARCHAR, [MonthStart])
                                + ''' AND EmpCode = A.EMPCODE ) AS ['
                                + LEFT(UPPER(DATENAME(M, [MonthStart])), 3) + '],'
        FROM   @YearlyCalendar
        WHERE  [MonthStart] <= @WagePeriodStartDate

        IF (@DOl IS NULL)
        BEGIN
            SELECT @Query = @Query + '( SELECT TOP 1 ' + [Columns] + ' FROM ' + [TableName]
                                    + ' WHERE EffectiveDateFrom < ''' + CONVERT(VARCHAR, [MonthStart])
                                    + ''' AND EmpCode = A.EMPCODE ORDER BY EffectiveDateFrom DESC ) AS ['
                                    + LEFT(UPPER(DATENAME(M, [MonthStart])), 3) + '],'
            FROM   @YearlyCalendar
            WHERE  [MonthStart] > @WagePeriodStartDate
        END
        ELSE
        BEGIN
            SELECT @Query = @Query + '( SELECT TOP 1 ' + [Columns] + ' FROM ' + [TableName]
                                    + ' WHERE EffectiveDateFrom < ''' + CONVERT(VARCHAR, [MonthStart])
                                    + ''' AND EmpCode = A.EMPCODE ORDER BY EffectiveDateFrom DESC )/'
                                    + CONVERT(nvarchar(3), WorkDays) + ' * '
                                    + CONVERT(nvarchar(3), DolworkDdays) + ' AS ['
                                    + LEFT(UPPER(DATENAME(M, [MonthStart])), 3) + '],'
            FROM   @YearlyCalendar
            WHERE  [MonthStart] > @WagePeriodStartDate
        END

        IF RIGHT(@Query, 1) = ','
            SET @Query = LEFT(@Query, LEN(@Query) - 1)

        -- ----------------------------------------------------------------
        -- Guard: skip this component if @Query is still empty
        -- (can happen when @YearlyCalendar had no rows at all).
        -- Without this guard, the assembled SQL would be:
        --   "select EmpCode,'X' AS ShortName , from dbo.Employees..."
        -- which causes SQL Error 156.
        -- ----------------------------------------------------------------
        IF LEN(ISNULL(@Query, '')) = 0
        BEGIN
            UPDATE @FixedEarnings SET ISPROCESSED = 1 WHERE [FixedEarningColumns] = @ComponentShortName
            CONTINUE
        END

        SET @Query = 'select EmpCode ,''' + @ComponentShortName + ''' AS ShortName ,' + @Query
                   + ' from [dbo].[Employees] A where EmpCode = ''' + @EmpCode + ''''

        SET @FinalQuery = @FinalQuery + @Query + ' UNION ALL '

        UPDATE @FixedEarnings SET ISPROCESSED = 1 WHERE [FixedEarningColumns] = @ComponentShortName
    END

    SET @FinalQuery = LTRIM(RTRIM(@FinalQuery))
    IF RIGHT(@FinalQuery, 10) = ' UNION ALL '
        SET @FinalQuery = LEFT(@FinalQuery, LEN(@FinalQuery) - 10)

    -- Result set 1: employee
    SELECT EmpCode, Name, DESIGNATION_Description AS DESIGNATION, PANNO, DOJ, DOL
    FROM   EMPLOYEEVIEW
    WHERE  EmpCode = @EmpCode

    -- Result set 2: gross salary
    IF LEN(ISNULL(@FinalQuery, '')) > 0
    BEGIN
        INSERT INTO @MonthDetails(EmpCode, DESCRIPTION, APRIL, MAY, JUNE, JULY, AUG, SEP, OCT, NOV, DEC, JAN, FEB, MAR)
        EXEC(@FinalQuery)
    END

    UPDATE @MonthDetails
    SET    [GROSS SALARY] = APRIL + MAY + JUNE + JULY + AUG + SEP + OCT + NOV + DEC + JAN + FEB + MAR

    SELECT [S.NO], B.Name AS DESCRIPTION,
           APRIL, MAY, JUNE, JULY, AUG, SEP, OCT, NOV, DEC, JAN, FEB, MAR, [GROSS SALARY]
    FROM   @MonthDetails A
    JOIN   ComponentMaster B ON A.DESCRIPTION = B.ShortName
    UNION ALL
    SELECT NULL, 'GROSS EARNING TOTAL',
           SUM(APRIL), SUM(MAY), SUM(JUNE), SUM(JULY), SUM(AUG), SUM(SEP),
           SUM(OCT), SUM(NOV), SUM(DEC), SUM(JAN), SUM(FEB), SUM(MAR), SUM([GROSS SALARY])
    FROM   @MonthDetails

    -- Result set 3: tax detail
    DECLARE @TaxDetail TABLE
    (
        ID   int          IDENTITY(1,1),
        COL1 [VARCHAR](100),
        COL2 numeric(18,2),
        COL3 [VARCHAR](100),
        COL4 numeric(18,2),
        COL5 [VARCHAR](100),
        COL6 numeric(18,2),
        COL7 [VARCHAR](100),
        COL8 [VARCHAR](100)
    )

    DECLARE @TaxAmountWithComponent TABLE
    (
        Amount    numeric(18,2),
        Component nvarchar(18)
    )

    INSERT INTO @TaxDetail(COL1)
    SELECT colA FROM dbo.Split('PRE_SALARY,PREV_PT,INC_HOU_EN,HOU_INT_EN,PREV_IT,GROSINCOME,EXM_SEC_10,SAL_AFT_10,SAL_BEF_16,PROF_TAX,SAL_AFT_16,OTH_INCOME,INT_H_LOAN,NET_INCOME,DED_VIA_A,DED_VIA_B,TOT_DED_VI,TAX_INCOME,TAX_ON_IN,SURCHARGE,CESS,ANN_TAX,TAX_DEDUCT,NET_TAX,REBATE_87,STD_DEDUC', ',') A
    JOIN TaxHeaderSettingMaster B ON B.TaxColumnName = A.colA
    WHERE TaxSheet = 1
    ORDER BY B.SequenceOrder

    UPDATE @TaxDetail SET col3 = colA
    FROM   @TaxDetail A
    JOIN  (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT SequenceOrder)) AS RowNumber, colA
           FROM   dbo.Split('ANN_HRA,SAL_40_50,RENT_PAID,SALARY_10,RENT_NET10,HRA_EXEMPT,MEDI_EXEMP,EXM_SEC_10,LEAVE_EXEM,EXE_10_CON', ',') X
           JOIN   TaxHeaderSettingMaster B ON B.TaxColumnName = X.colA
           WHERE  TaxSheet = 1) B ON A.ID = B.RowNumber

    UPDATE @TaxDetail SET col5 = colA
    FROM   @TaxDetail A
    JOIN  (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT SequenceOrder)) AS RowNumber, colA
           FROM   dbo.split('PREV_PF,PEN_80CCC,INSURANCE,NSC_CURENT,NSC_INT,PPF,MUTAL_FUND,ULIP,TUTION_FEE,CTD,FIXED_DEPO,HOUS_PRINC,ELSS,SUK_SAMRDI,ANNUAL_PF,ANNUAL_VPF,DED_VIA_A,DED80CCD1B', ',') X
           JOIN   TaxHeaderSettingMaster B ON B.TaxColumnName = X.colA
           WHERE  TaxSheet = 1) B ON A.ID = B.RowNumber

    UPDATE @TaxDetail SET col7 = colA
    FROM   @TaxDetail A
    JOIN  (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT SequenceOrder)) AS RowNumber, colA
           FROM   dbo.split('DED_80CCG,DED_80D,DED_80DD,DED_80E,DED_80U,DED_80G,DED_VIA_B', ',') X
           JOIN   TaxHeaderSettingMaster B ON B.TaxColumnName = X.colA
           WHERE  TaxSheet = 1) B ON A.ID = B.RowNumber

    DECLARE @ShortName  nvarchar(max)
    DECLARE @ShortName2 nvarchar(max)
    DECLARE @ShortName3 nvarchar(max)
    DECLARE @Qry        nvarchar(max)

    CREATE TABLE #taxValue (id int)

    SET @ShortName  = ''
    SET @ShortName2 = ''
    SET @ShortName3 = ''

    SELECT @ShortName  = @ShortName  + ShortName + ',',
           @ShortName2 = @ShortName2 + ShortName + ' numeric(18,2),',
           @ShortName3 = @ShortName3 + 'Sum(' + ShortName + ')  ,'
    FROM   taxcomponentmaster
    WHERE  componenttype <> 's'

    SET @ShortName  = CASE WHEN RIGHT(@ShortName,  1) = ',' THEN LEFT(@ShortName,  LEN(@ShortName)  - 1) END
    SET @ShortName2 = CASE WHEN RIGHT(@ShortName2, 1) = ',' THEN LEFT(@ShortName2, LEN(@ShortName2) - 1) END
    SET @ShortName3 = CASE WHEN RIGHT(@ShortName3, 1) = ',' THEN LEFT(@ShortName3, LEN(@ShortName3) - 1) END

    SET @Qry = 'ALTER TABLE #taxValue ADD ' + @ShortName2
    EXEC (@Qry)

    SET @Qry = ' INSERT INTO #taxValue (' + @ShortName + ') SELECT ' + @ShortName3
             + ' FROM TempFinalTaxRegisterView WHERE Empcode = ''' + @EmpCode + ''''
             + ' AND WAGEPERIODSTARTDATE = ''' + CONVERT(nvarchar(20), @WagePeriodStartDate) + ''''
    EXEC (@Qry)

    SET @Qry = 'SELECT Amount, Component FROM #taxvalue UNPIVOT (Amount FOR Component IN (' + @ShortName + ')) unpvt'
    INSERT INTO @TaxAmountWithComponent
    EXEC (@Qry)

    DROP TABLE #taxValue

    UPDATE @TaxDetail SET COL2 = Amount, COL1 = Name
    FROM   @TaxDetail td
    JOIN   @TaxAmountWithComponent TWC ON td.COL1 = TWC.Component
    JOIN   taxcomponentmaster tcm ON td.COL1 = ShortName

    UPDATE @TaxDetail SET COL4 = Amount, COL3 = Name
    FROM   @TaxDetail td
    JOIN   @TaxAmountWithComponent TWC ON td.COL3 = TWC.Component
    JOIN   taxcomponentmaster tcm ON td.COL3 = ShortName

    UPDATE @TaxDetail SET COL6 = Amount, COL5 = Name
    FROM   @TaxDetail td
    JOIN   @TaxAmountWithComponent TWC ON td.COL5 = TWC.Component
    JOIN   taxcomponentmaster tcm ON td.COL5 = ShortName

    UPDATE @TaxDetail SET COL8 = Amount, COL7 = Name
    FROM   @TaxDetail td
    JOIN   @TaxAmountWithComponent TWC ON td.COL7 = TWC.Component
    JOIN   taxcomponentmaster tcm ON td.COL7 = ShortName

    UPDATE @TaxDetail SET Col7 = B.[Month], Col8 = B.IT
    FROM   @TaxDetail td
    JOIN  (SELECT ROW_NUMBER() OVER (ORDER BY WAGEPERIODSTARTDATE ASC) AS [Row#],
                  CONVERT(char(3), WAGEPERIODSTARTDATE, 0) AS [Month],
                  (IT + IT_ADJUSTMENTS) AS IT
           FROM   TempFinalSalaryPaySheetView
           WHERE  empcode = @EmpCode AND WagePeriodStartDate <= @WagePeriodStartDate) B ON td.Id = (B.[Row#] + 11)

    UPDATE @TaxDetail
    SET    Col7 = 'Total',
           Col8 = ISNULL((SELECT SUM(IT + IT_ADJUSTMENTS)
                          FROM   TempFinalSalaryPaySheetView
                          WHERE  empcode = @EmpCode AND WagePeriodStartDate <= @WagePeriodStartDate), 0)
    WHERE  id = 25

    UPDATE @TaxDetail SET Col7 = 'Month', Col8 = 'Tax Deduct Amount'
    WHERE  id = 11

    SELECT * FROM @TaxDetail

END
GO
