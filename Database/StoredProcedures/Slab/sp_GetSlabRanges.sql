CREATE OR ALTER PROCEDURE dbo.sp_GetSlabRanges
    @SlabId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(Id AS int) AS Id,
        CAST(SlabId AS int) AS SlabId,
        CAST(Lower AS decimal(18, 2)) AS Lower,
        CAST(Higher AS decimal(18, 2)) AS Higher,
        CAST(PAge AS decimal(18, 2)) AS PAge,
        CAST(Value AS decimal(18, 2)) AS Value,
        Gender,
        CAST(MinAge AS decimal(18, 2)) AS MinAge,
        CAST(MaxAge AS decimal(18, 2)) AS MaxAge,
        CAST(EmployeeStatus AS int) AS EmployeeStatus
    FROM dbo.SlabDetail
    WHERE CAST(SlabId AS int) = @SlabId
    ORDER BY CAST(Id AS int);
END;
