CREATE OR ALTER PROCEDURE dbo.sp_GetSlabById
    @Id INT = NULL,
    @ShortName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        CAST(Id AS int) AS Id,
        ISNULL(CAST(PTLocationId AS int), 0) AS PTLocationId,
        Name,
        ShortName,
        SlabType,
        Month1,
        Month2,
        Purpose
    FROM dbo.SlabMaster
    WHERE
        (@Id IS NOT NULL AND CAST(Id AS int) = @Id)
        OR (@Id IS NULL AND @ShortName IS NOT NULL AND ShortName = @ShortName);
END;
