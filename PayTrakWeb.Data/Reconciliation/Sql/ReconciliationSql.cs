namespace PayTrakWeb.Data.Reconciliation.Sql;

public static class ReconciliationSql
{
    public const string GrossVariance = """
        declare @WagePeriodStartDate date = datefromparts(@WageYear, @WageMonth, 1);
        declare @WagePeriodEndDate date = eomonth(@WagePeriodStartDate);

        create table #GrossRaw
        (
            EmpCode nvarchar(20) not null,
            EmployeeName nvarchar(200) null,
            GrossEarnPrevious decimal(18, 4) not null,
            GrossEarnCurrent decimal(18, 4) not null,
            GrossDedPrevious decimal(18, 4) not null,
            GrossDedCurrent decimal(18, 4) not null,
            NetPayPrevious decimal(18, 4) not null,
            NetPayCurrent decimal(18, 4) not null
        );

        create table #FilteredRows
        (
            EmployeeCode nvarchar(20) not null,
            EmployeeName nvarchar(200) null,
            ComponentCode nvarchar(30) not null,
            ComponentName nvarchar(80) not null,
            PreviousAmount decimal(18, 4) not null,
            CurrentAmount decimal(18, 4) not null,
            VarianceAmount decimal(18, 4) not null,
            VariancePercent decimal(18, 4) not null,
            VarianceReason nvarchar(200) null,
            HasAdjustmentImpact bit not null
        );

        insert into #GrossRaw
        (
            EmpCode,
            EmployeeName,
            GrossEarnPrevious,
            GrossEarnCurrent,
            GrossDedPrevious,
            GrossDedCurrent,
            NetPayPrevious,
            NetPayCurrent
        )
        select
            B.EmpCode,
            C.Name as EmployeeName,
            cast(coalesce(A.GROSS_EARN, 0) as decimal(18, 4)) as GrossEarnPrevious,
            cast(coalesce(B.GROSS_EARN, 0) as decimal(18, 4)) as GrossEarnCurrent,
            cast(coalesce(A.GROSS_DED, 0) as decimal(18, 4)) as GrossDedPrevious,
            cast(coalesce(B.GROSS_DED, 0) as decimal(18, 4)) as GrossDedCurrent,
            cast(coalesce(A.NET_PAY, 0) as decimal(18, 4)) as NetPayPrevious,
            cast(coalesce(B.NET_PAY, 0) as decimal(18, 4)) as NetPayCurrent
        from dbo.TemporarySalaryPaySheet B
        inner join dbo.EmployeeView C
            on C.EmpCode collate database_default = B.EmpCode collate database_default
           and C.PayGroupId = @PayGroupId
        left join dbo.FinalPaySheet A
            on A.EmpCode collate database_default = B.EmpCode collate database_default
           and A.WagePeriodStartDate = dateadd(month, -1, @WagePeriodStartDate)
           and A.WagePeriodEndDate = dbo.GetMonthEnd(dateadd(month, -1, @WagePeriodStartDate))
        where B.WagePeriodStartDate = @WagePeriodStartDate
          and B.WagePeriodEndDate = @WagePeriodEndDate
          and (@EmployeeCode is null or B.EmpCode = @EmployeeCode);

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
            R.EmpCode as EmployeeCode,
            R.EmployeeName,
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
                when V.PreviousAmount = 0 then 'New current-period amount'
                when V.CurrentAmount = 0 then 'Current-period amount reduced to zero'
                when V.CurrentAmount > V.PreviousAmount then 'Current amount increased from previous finalized payroll'
                else 'Current amount decreased from previous finalized payroll'
            end as VarianceReason,
            cast(case when exists
            (
                select 1
                from dbo.SalaryAdjustment SA
                where SA.EmpCode collate database_default = R.EmpCode collate database_default
                  and SA.[Month] = @WageMonth
                  and SA.[Year] = @WageYear
            ) then 1 else 0 end as bit) as HasAdjustmentImpact
        from #GrossRaw R
        cross apply
        (
            values
                ('GROSS_EARN', 'Gross Earnings', R.GrossEarnPrevious, R.GrossEarnCurrent),
                ('GROSS_DED', 'Gross Deductions', R.GrossDedPrevious, R.GrossDedCurrent),
                ('NET_PAY', 'Net Pay', R.NetPayPrevious, R.NetPayCurrent)
        ) V(ComponentCode, ComponentName, PreviousAmount, CurrentAmount)
        where (@ComponentCode is null or V.ComponentCode = @ComponentCode)
          and (@ExcludeZeroVariance = 0 or cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4)) <> 0)
          and (@VarianceThreshold is null or abs(cast(V.PreviousAmount - V.CurrentAmount as decimal(18, 4))) >= @VarianceThreshold);

        select
            count(1) as TotalRows,
            (select count(1) * 3 from #GrossRaw) as NormalizedRows,
            (select count(1) from #GrossRaw) as RawRows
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
