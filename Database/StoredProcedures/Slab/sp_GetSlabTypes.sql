CREATE OR ALTER PROCEDURE dbo.sp_GetSlabTypes
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 1 AS Id, 'Monthly' AS Name
    UNION ALL
    SELECT 2, 'Half-Yearly'
    UNION ALL
    SELECT 3, 'Annual';
END;
