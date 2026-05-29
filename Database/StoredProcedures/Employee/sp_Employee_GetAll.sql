CREATE OR ALTER PROCEDURE dbo.sp_Employee_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(E.Id AS int) AS Id,
        E.EmpCode AS EmployeeCode,
        LTRIM(RTRIM(CONCAT(
            ISNULL(E.Name, ''),
            CASE WHEN NULLIF(E.MiddleName, '') IS NULL THEN '' ELSE ' ' + E.MiddleName END,
            CASE WHEN NULLIF(E.LastName, '') IS NULL THEN '' ELSE ' ' + E.LastName END
        ))) AS EmployeeName,
        ISNULL(D.Name, '') AS DepartmentName,
        ISNULL(A.ShortName, '') AS StatusName
    FROM dbo.Employees E
    LEFT JOIN dbo.DepartmentMaster D ON D.Id = E.DepartmentID
    LEFT JOIN dbo.ActiveStatusMaster A ON A.Id = E.ActiveStatusId
    ORDER BY E.EmpCode;
END;
