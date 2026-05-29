CREATE OR ALTER PROCEDURE dbo.sp_Employee_GetMasterLookups
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, ShortName AS Name FROM dbo.ActiveStatusMaster ORDER BY ShortName;
    SELECT Id, ShortName AS Name FROM dbo.TitleMaster ORDER BY ShortName;
    SELECT Id, ShortName AS Name FROM dbo.PayModeMaster ORDER BY ShortName;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.BankMaster ORDER BY Name;
    SELECT Id, ShortName AS Name FROM dbo.ProcessStatusMaster ORDER BY ShortName;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.PayGroupMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.LeaveGroupMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.DepartmentMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.DesignationMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.LevelMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.CategoryMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.CostCentreMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.LocationMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.DivisionMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.StateMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.PTLocationMaster ORDER BY Name;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.TDSLocationMaster ORDER BY Name;
    SELECT Id, ShortName AS Name FROM dbo.MaritalStatusMaster ORDER BY ShortName;
    SELECT Id, Name + ' - ' + ShortName AS Name FROM dbo.GradeMaster ORDER BY Name;
END;
