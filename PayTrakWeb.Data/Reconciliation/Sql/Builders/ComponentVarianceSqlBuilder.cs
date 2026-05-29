namespace PayTrakWeb.Data.Reconciliation.Sql.Builders;

public static class ComponentVarianceSqlBuilder
{
    public static string Build() => Sql;

    private const string Sql = """
        declare @WagePeriodStartDate date = datefromparts(@WageYear, @WageMonth, 1);
        declare @WagePeriodEndDate date = eomonth(@WagePeriodStartDate);
        declare @PreviousWagePeriodStartDate date = dateadd(month, -1, @WagePeriodStartDate);
        declare @PreviousWagePeriodEndDate date = dbo.GetMonthEnd(@PreviousWagePeriodStartDate);
        declare @ComponentValueSql nvarchar(max);
        declare @ProjectionSql nvarchar(max);
        declare @RawSql nvarchar(max);

        create table #ComponentMetadata
        (
            ComponentCode nvarchar(30) not null,
            ComponentName nvarchar(120) not null,
            SequenceNo int not null,
            PreviousExpression nvarchar(max) not null,
            CurrentExpression nvarchar(max) not null
        );

        create table #ComponentRawRows
        (
            EmployeeCode nvarchar(20) not null
        );

        create table #FilteredRows
        (
            EmployeeCode nvarchar(20) not null,
            EmployeeName nvarchar(200) null,
            ComponentCode nvarchar(30) not null,
            ComponentName nvarchar(120) not null,
            PreviousAmount decimal(18, 4) not null,
            CurrentAmount decimal(18, 4) not null,
            VarianceAmount decimal(18, 4) not null,
            VariancePercent decimal(18, 4) not null,
            VarianceReason nvarchar(200) null,
            HasAdjustmentImpact bit not null
        );

        insert into #ComponentMetadata
        (
            ComponentCode,
            ComponentName,
            SequenceNo,
            PreviousExpression,
            CurrentExpression
        )
        select
            CM.ShortName as ComponentCode,
            CM.Name as ComponentName,
            coalesce(CM.SequenceOrder, CM.Id) as SequenceNo,
            case
                when CM.CalculationTypeId = 1 then N'coalesce(A.' + quotename(CM.ShortName + N'_EAA') + N', 0)'
                when CM.CalculationTypeId = 2 then N'coalesce(A.' + quotename(CM.ShortName) + N', 0) + coalesce(A.' + quotename(CM.ShortName + N'_Adjustments') + N', 0)'
                else N'coalesce(A.' + quotename(CM.ShortName) + N', 0)'
            end as PreviousExpression,
            case
                when CM.CalculationTypeId = 1 then N'coalesce(B.' + quotename(CM.ShortName + N'_EAA') + N', 0)'
                when CM.CalculationTypeId = 2 then N'coalesce(B.' + quotename(CM.ShortName) + N', 0) + coalesce(B.' + quotename(CM.ShortName + N'_Adjustments') + N', 0)'
                else N'coalesce(B.' + quotename(CM.ShortName) + N', 0)'
            end as CurrentExpression
        from dbo.ComponentMaster CM
        where
        (
            (
                CM.CalculationTypeId = 1
                and CM.DataTypeId = 2
                and CM.ComponentTypeId in (1, 2)
            )
            or
            (
                CM.CalculationTypeId = 2
                and CM.DataTypeId = 2
                and CM.ComponentTypeId in (1, 2, 3)
            )
            or
            (
                CM.CalculationTypeId = 3
                and CM.DataTypeId = 2
                and CM.ComponentTypeId in (1, 2)
            )
        )
        and (@ComponentCode is null or CM.ShortName collate database_default = @ComponentCode collate database_default);

        select *
        into #PreviousPaySheet
        from dbo.FinalPaySheet
        where WagePeriodStartDate = @PreviousWagePeriodStartDate
          and WagePeriodEndDate = @PreviousWagePeriodEndDate
          and (@EmployeeCode is null or EmpCode collate database_default = @EmployeeCode collate database_default);

        select *
        into #CurrentPaySheet
        from dbo.TemporarySalaryPaySheet
        where WagePeriodStartDate = @WagePeriodStartDate
          and WagePeriodEndDate = @WagePeriodEndDate
          and (@EmployeeCode is null or EmpCode collate database_default = @EmployeeCode collate database_default);

        create index IX_PreviousPaySheet_EmpCode on #PreviousPaySheet (EmpCode);
        create index IX_CurrentPaySheet_EmpCode on #CurrentPaySheet (EmpCode);

        select @ComponentValueSql = string_agg(
            cast(
                N'(N''' + replace(ComponentCode, '''', '''''') + N''', N''' +
                replace(ComponentName, '''', '''''') + N''', cast(' +
                PreviousExpression + N' as decimal(18, 4)), cast(' +
                CurrentExpression + N' as decimal(18, 4)))'
                as nvarchar(max)),
            N','
        ) within group (order by SequenceNo, ComponentCode)
        from #ComponentMetadata;

        if @ComponentValueSql is null
        begin
            set @ComponentValueSql = N'(N''__NO_COMPONENT__'', N''No component metadata'', cast(0 as decimal(18, 4)), cast(0 as decimal(18, 4)))';
        end;

        set @RawSql = N'
            insert into #ComponentRawRows (EmployeeCode)
            select distinct
                coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default) as EmployeeCode
            from #PreviousPaySheet A
            full outer join #CurrentPaySheet B
                on A.EmpCode collate database_default = B.EmpCode collate database_default
            inner join dbo.EmployeeView C
                on C.EmpCode collate database_default = coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default)
               and C.PayGroupId = @DynamicPayGroupId
               and
               (
                    C.DOL between dateadd(month, -1, @DynamicWagePeriodStartDate) and @DynamicWagePeriodEndDate
                    or C.DOL is null
                    or @DynamicWagePeriodStartDate < C.DOL
               )
            where @DynamicEmployeeCode is null
               or coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default) = @DynamicEmployeeCode collate database_default
            option (recompile);';

        set @ProjectionSql = N'
            insert into #FilteredRows
            (
                EmployeeCode,
                EmployeeName,
                ComponentCode,
                ComponentName,
                PreviousAmount,
                CurrentAmount,
                VarianceAmount,
                VariancePercent,
                VarianceReason,
                HasAdjustmentImpact
            )
            select
                coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default) as EmployeeCode,
                C.Name as EmployeeName,
                V.ComponentCode,
                V.ComponentName,
                V.PreviousAmount,
                V.CurrentAmount,
                cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4)) as VarianceAmount,
                cast(
                    case
                        when V.PreviousAmount = 0 and V.CurrentAmount = 0 then 0
                        when V.PreviousAmount = 0 then 100
                        else ((V.CurrentAmount - V.PreviousAmount) / nullif(abs(V.PreviousAmount), 0)) * 100
                    end as decimal(18, 4)
                ) as VariancePercent,
                case
                    when V.PreviousAmount = V.CurrentAmount then null
                    when V.PreviousAmount = 0 then N''New current-period component amount''
                    when V.CurrentAmount = 0 then N''Current-period component amount reduced to zero''
                    when V.CurrentAmount > V.PreviousAmount then N''Current component amount increased from previous finalized payroll''
                    else N''Current component amount decreased from previous finalized payroll''
                end as VarianceReason,
                cast(case when exists
                (
                    select 1
                    from dbo.SalaryAdjustment SA
                    where SA.EmpCode collate database_default = coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default)
                      and SA.[Month] = @DynamicWageMonth
                      and SA.[Year] = @DynamicWageYear
                ) then 1 else 0 end as bit) as HasAdjustmentImpact
            from #PreviousPaySheet A
            full outer join #CurrentPaySheet B
                on A.EmpCode collate database_default = B.EmpCode collate database_default
            inner join dbo.EmployeeView C
                on C.EmpCode collate database_default = coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default)
               and C.PayGroupId = @DynamicPayGroupId
               and
               (
                    C.DOL between dateadd(month, -1, @DynamicWagePeriodStartDate) and @DynamicWagePeriodEndDate
                    or C.DOL is null
                    or @DynamicWagePeriodStartDate < C.DOL
               )
            cross apply
            (
                values ' + @ComponentValueSql + N'
            ) V(ComponentCode, ComponentName, PreviousAmount, CurrentAmount)
            where (@DynamicEmployeeCode is null or coalesce(B.EmpCode collate database_default, A.EmpCode collate database_default) = @DynamicEmployeeCode collate database_default)
              and (@DynamicComponentCode is null or V.ComponentCode collate database_default = @DynamicComponentCode collate database_default)
              and (@DynamicExcludeZeroVariance = 0 or cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4)) <> 0)
              and (@DynamicVarianceThreshold is null or abs(cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4))) >= @DynamicVarianceThreshold)
            option (recompile);';

        exec sys.sp_executesql
            @RawSql,
            N'@DynamicPayGroupId int, @DynamicWageMonth int, @DynamicWageYear int, @DynamicWagePeriodStartDate date, @DynamicWagePeriodEndDate date, @DynamicPreviousWagePeriodStartDate date, @DynamicPreviousWagePeriodEndDate date, @DynamicEmployeeCode nvarchar(20)',
            @DynamicPayGroupId = @PayGroupId,
            @DynamicWageMonth = @WageMonth,
            @DynamicWageYear = @WageYear,
            @DynamicWagePeriodStartDate = @WagePeriodStartDate,
            @DynamicWagePeriodEndDate = @WagePeriodEndDate,
            @DynamicPreviousWagePeriodStartDate = @PreviousWagePeriodStartDate,
            @DynamicPreviousWagePeriodEndDate = @PreviousWagePeriodEndDate,
            @DynamicEmployeeCode = @EmployeeCode;

        exec sys.sp_executesql
            @ProjectionSql,
            N'@DynamicPayGroupId int, @DynamicWageMonth int, @DynamicWageYear int, @DynamicWagePeriodStartDate date, @DynamicWagePeriodEndDate date, @DynamicPreviousWagePeriodStartDate date, @DynamicPreviousWagePeriodEndDate date, @DynamicEmployeeCode nvarchar(20), @DynamicComponentCode nvarchar(30), @DynamicExcludeZeroVariance bit, @DynamicVarianceThreshold decimal(18, 4)',
            @DynamicPayGroupId = @PayGroupId,
            @DynamicWageMonth = @WageMonth,
            @DynamicWageYear = @WageYear,
            @DynamicWagePeriodStartDate = @WagePeriodStartDate,
            @DynamicWagePeriodEndDate = @WagePeriodEndDate,
            @DynamicPreviousWagePeriodStartDate = @PreviousWagePeriodStartDate,
            @DynamicPreviousWagePeriodEndDate = @PreviousWagePeriodEndDate,
            @DynamicEmployeeCode = @EmployeeCode,
            @DynamicComponentCode = @ComponentCode,
            @DynamicExcludeZeroVariance = @ExcludeZeroVariance,
            @DynamicVarianceThreshold = @VarianceThreshold;

        select
            count(1) as TotalRows,
            (select count(1) from #ComponentRawRows) * (select count(1) from #ComponentMetadata) as NormalizedRows,
            (select count(1) from #ComponentRawRows) as RawRows
        from #FilteredRows;

        select
            EmployeeCode,
            EmployeeName,
            ComponentCode,
            ComponentName,
            PreviousAmount,
            CurrentAmount,
            VarianceAmount,
            VariancePercent,
            VarianceReason,
            HasAdjustmentImpact
        from #FilteredRows
        order by abs(VarianceAmount) desc, EmployeeCode, ComponentCode
        offset @Offset rows fetch next @PageSize rows only;
        """;
}
