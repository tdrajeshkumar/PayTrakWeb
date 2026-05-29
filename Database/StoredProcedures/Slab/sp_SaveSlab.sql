CREATE OR ALTER PROCEDURE dbo.sp_SaveSlab
    @Id INT,
    @PTLocationId INT = NULL,
    @Name NVARCHAR(200),
    @ShortName NVARCHAR(100),
    @SlabType CHAR(1),
    @Month1 NVARCHAR(20),
    @Month2 NVARCHAR(20),
    @Purpose CHAR(2),
    @SlabDetailsXml XML
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @ResolvedPTLocation NVARCHAR(200) =
        (
            SELECT TOP 1 Name
            FROM dbo.PTLocationMaster
            WHERE CAST(Id AS int) = @PTLocationId
        );

        SET @ResolvedPTLocation = ISNULL(@ResolvedPTLocation, '');

        IF @Id = 0
        BEGIN
            INSERT INTO dbo.SlabMaster
            (
                PTLocationId,
                PTLocation,
                Name,
                ShortName,
                SlabType,
                Month1,
                Month2,
                Purpose
            )
            VALUES
            (
                @PTLocationId,
                @ResolvedPTLocation,
                @Name,
                @ShortName,
                @SlabType,
                @Month1,
                @Month2,
                @Purpose
            );

            SET @Id = CAST(SCOPE_IDENTITY() AS int);
        END;
        ELSE
        BEGIN
            UPDATE dbo.SlabMaster
            SET
                PTLocationId = @PTLocationId,
                PTLocation = @ResolvedPTLocation,
                Name = @Name,
                ShortName = @ShortName,
                SlabType = @SlabType,
                Month1 = @Month1,
                Month2 = @Month2,
                Purpose = @Purpose
            WHERE CAST(Id AS int) = @Id;
        END;

        DELETE FROM dbo.SlabDetail
        WHERE CAST(SlabId AS int) = @Id;

        INSERT INTO dbo.SlabDetail
        (
            SlabId,
            Lower,
            Higher,
            PAge,
            Value,
            Gender,
            MinAge,
            MaxAge,
            EmployeeStatus
        )
        SELECT
            @Id,
            ISNULL(J.Lower, 0),
            ISNULL(J.Higher, 0),
            ISNULL(J.PAge, 0),
            ISNULL(J.Value, 0),
            ISNULL(J.Gender, ''),
            ISNULL(J.MinAge, 0),
            ISNULL(J.MaxAge, 0),
            ISNULL(J.EmployeeStatusId, 1)
        FROM @SlabDetailsXml.nodes('/details/detail') AS X(Item)
        CROSS APPLY
        (
            SELECT
                X.Item.value('(Lower/text())[1]', 'decimal(18,2)') AS Lower,
                X.Item.value('(Higher/text())[1]', 'decimal(18,2)') AS Higher,
                X.Item.value('(PAge/text())[1]', 'decimal(18,2)') AS PAge,
                X.Item.value('(Value/text())[1]', 'decimal(18,2)') AS Value,
                X.Item.value('(Gender/text())[1]', 'nvarchar(10)') AS Gender,
                X.Item.value('(MinAge/text())[1]', 'decimal(18,2)') AS MinAge,
                X.Item.value('(MaxAge/text())[1]', 'decimal(18,2)') AS MaxAge,
                X.Item.value('(EmployeeStatusId/text())[1]', 'int') AS EmployeeStatusId,
                X.Item.value('(IsToBeDeleted/text())[1]', 'bit') AS IsToBeDeleted
        ) J
        WHERE ISNULL(J.IsToBeDeleted, 0) = 0;

        COMMIT TRANSACTION;
        SELECT @Id AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;
    END CATCH;
END;
