CREATE OR ALTER PROCEDURE dbo.sp_Slab_GetPTLocations
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(Id AS int) AS Id,
        Name
    FROM dbo.PTLocationMaster
    ORDER BY Name;
END;
