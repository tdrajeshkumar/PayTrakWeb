CREATE OR ALTER PROCEDURE dbo.sp_Employee_ExistsByCode
    @EmployeeCode NVARCHAR(60),
    @CurrentEmployeeId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(CASE
        WHEN EXISTS
        (
            SELECT 1
            FROM dbo.Employees
            WHERE EmpCode = @EmployeeCode
              AND CAST(Id AS int) <> @CurrentEmployeeId
        )
        THEN 1
        ELSE 0
    END AS bit) AS ExistsFlag;
END;
