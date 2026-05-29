CREATE OR ALTER PROCEDURE dbo.sp_SearchSlabs
    @SearchText NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(M.Id AS int) AS Id,
        ISNULL(CAST(M.PTLocationId AS int), 0) AS PTLocationId,
        M.Name,
        M.ShortName,
        M.SlabType,
        CASE M.SlabType
            WHEN 'M' THEN 'Monthly'
            WHEN 'H' THEN 'Half-Yearly'
            WHEN 'A' THEN 'Annual'
            ELSE M.SlabType
        END AS SlabTypeName,
        M.Month1,
        M.Month2,
        M.Purpose,
        CASE
            WHEN COUNT(DISTINCT NULLIF(D.Gender, '')) = 1 THEN MAX(NULLIF(D.Gender, ''))
            ELSE ''
        END AS Gender,
        COUNT(D.Id) AS RangeCount
    FROM dbo.SlabMaster M
    LEFT JOIN dbo.SlabDetail D
        ON D.SlabId = M.Id
    WHERE
        @SearchText IS NULL
        OR LTRIM(RTRIM(@SearchText)) = ''
        OR M.ShortName LIKE @SearchText + '%'
        OR M.Name LIKE @SearchText + '%'
    GROUP BY
        M.Id,
        M.PTLocationId,
        M.Name,
        M.ShortName,
        M.SlabType,
        M.Month1,
        M.Month2,
        M.Purpose
    ORDER BY
        M.Name,
        M.ShortName;
END;
