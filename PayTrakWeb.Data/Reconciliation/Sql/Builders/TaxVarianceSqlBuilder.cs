namespace PayTrakWeb.Data.Reconciliation.Sql.Builders;

public static class TaxVarianceSqlBuilder
{
    public static string Build() => Sql;

    private const string Sql = """
        declare @WagePeriodStartDate date = datefromparts(@WageYear, @WageMonth, 1);
        declare @WagePeriodEndDate date = eomonth(@WagePeriodStartDate);
        declare @PreviousWagePeriodStartDate date = dateadd(month, -1, @WagePeriodStartDate);
        declare @PreviousWagePeriodEndDate date = eomonth(@PreviousWagePeriodStartDate);
        declare @TaxValueSql nvarchar(max);
        declare @ProjectionSql nvarchar(max);

        create table #TaxComponentMetadata
        (
            ComponentCode nvarchar(30) not null,
            ComponentName nvarchar(120) not null,
            SequenceNo int not null,
            PreviousExpression nvarchar(max) not null,
            CurrentExpression nvarchar(max) not null,
            AdjustmentExpression nvarchar(max) not null
        );

        create table #TaxRawRows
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

        insert into #TaxComponentMetadata
        (
            ComponentCode,
            ComponentName,
            SequenceNo,
            PreviousExpression,
            CurrentExpression,
            AdjustmentExpression
        )
        select
            TCM.ShortName as ComponentCode,
            TCM.Name as ComponentName,
            coalesce(TCM.SeqOrder, TCM.Id) as SequenceNo,
            N'coalesce(A.' + quotename(TCM.ShortName) + N', 0)' as PreviousExpression,
            N'coalesce(B.' + quotename(TCM.ShortName) + N', 0)' as CurrentExpression,
            case
                when TCM.TaxAdjustmentChk = 1 then N'coalesce(TA.' + quotename(TCM.ShortName) + N', 0)'
                else N'0'
            end as AdjustmentExpression
        from dbo.TaxComponentMaster TCM
        where TCM.ShowInTaxReg = 1
          and (@ComponentCode is null or TCM.ShortName collate database_default = @ComponentCode collate database_default);

        select *
        into #PreviousTaxRegister
        from dbo.FinalTaxRegister
        where WagePeriodStartDate = @PreviousWagePeriodStartDate
          and WagePeriodEndDate = @PreviousWagePeriodEndDate
          and (@EmployeeCode is null or EmpCode collate database_default = @EmployeeCode collate database_default);

        select *
        into #CurrentTaxRegister
        from dbo.TaxRegister
        where WagePeriodStartDate = @WagePeriodStartDate
          and WagePeriodEndDate = @WagePeriodEndDate
          and (@EmployeeCode is null or EmpCode collate database_default = @EmployeeCode collate database_default);

        create index IX_PreviousTaxRegister_EmpCode on #PreviousTaxRegister (EmpCode);
        create index IX_CurrentTaxRegister_EmpCode on #CurrentTaxRegister (EmpCode);

        insert into #TaxRawRows (EmployeeCode)
        select C.EmpCode
        from dbo.EmployeeView C
        where C.PayGroupId = @PayGroupId
          and (@EmployeeCode is null or C.EmpCode collate database_default = @EmployeeCode collate database_default);

        select @TaxValueSql = string_agg(
            cast(
                N'(N''' + replace(ComponentCode, '''', '''''') + N''', N''' +
                replace(ComponentName, '''', '''''') + N''', cast(' +
                PreviousExpression + N' as decimal(18, 4)), cast(' +
                CurrentExpression + N' as decimal(18, 4)), cast(' +
                AdjustmentExpression + N' as decimal(18, 4)))'
                as nvarchar(max)),
            N','
        ) within group (order by SequenceNo, ComponentCode)
        from #TaxComponentMetadata;

        if @TaxValueSql is null
        begin
            set @TaxValueSql = N'(N''__NO_TAX_COMPONENT__'', N''No tax component metadata'', cast(0 as decimal(18, 4)), cast(0 as decimal(18, 4)), cast(0 as decimal(18, 4)))';
        end;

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
                C.EmpCode as EmployeeCode,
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
                    when V.PreviousAmount = 0 then N''New current-period tax amount''
                    when V.CurrentAmount = 0 then N''Current-period tax amount reduced to zero''
                    when V.CurrentAmount > V.PreviousAmount then N''Current tax amount increased from previous finalized tax register''
                    else N''Current tax amount decreased from previous finalized tax register''
                end as VarianceReason,
                cast(case when V.AdjustmentAmount <> 0 then 1 else 0 end as bit) as HasAdjustmentImpact
            from dbo.EmployeeView C
            left join #CurrentTaxRegister B
                on B.EmpCode collate database_default = C.EmpCode collate database_default
            left join #PreviousTaxRegister A
                on A.EmpCode collate database_default = B.EmpCode collate database_default
            left join dbo.TaxAdjustmentsDecl TA
                on TA.EmpCode collate database_default = C.EmpCode collate database_default
               and TA.PayGroupId = @DynamicPayGroupId
               and TA.FYDateFrom = coalesce(B.FYStartDate, A.FYStartDate)
               and TA.FYDateTo = coalesce(B.FYEndDate, A.FYEndDate)
            cross apply
            (
                values ' + @TaxValueSql + N'
            ) V(ComponentCode, ComponentName, PreviousAmount, CurrentAmount, AdjustmentAmount)
            where C.PayGroupId = @DynamicPayGroupId
              and (@DynamicEmployeeCode is null or C.EmpCode collate database_default = @DynamicEmployeeCode collate database_default)
              and (@DynamicComponentCode is null or V.ComponentCode collate database_default = @DynamicComponentCode collate database_default)
              and (@DynamicExcludeZeroVariance = 0 or cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4)) <> 0)
              and (@DynamicVarianceThreshold is null or abs(cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4))) >= @DynamicVarianceThreshold)
            option (recompile);';

        exec sys.sp_executesql
            @ProjectionSql,
            N'@DynamicPayGroupId int, @DynamicEmployeeCode nvarchar(20), @DynamicComponentCode nvarchar(30), @DynamicExcludeZeroVariance bit, @DynamicVarianceThreshold decimal(18, 4)',
            @DynamicPayGroupId = @PayGroupId,
            @DynamicEmployeeCode = @EmployeeCode,
            @DynamicComponentCode = @ComponentCode,
            @DynamicExcludeZeroVariance = @ExcludeZeroVariance,
            @DynamicVarianceThreshold = @VarianceThreshold;

        select
            count(1) as TotalRows,
            (select count(1) from #TaxRawRows) * (select count(1) from #TaxComponentMetadata) as NormalizedRows,
            (select count(1) from #TaxRawRows) as RawRows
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
