CREATE OR ALTER PROCEDURE dbo.sp_Employee_Delete
    @Id INT,
    @ActiveStatusId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF COL_LENGTH('dbo.Employees', 'IsDeleted') IS NULL
       OR COL_LENGTH('dbo.Employees', 'DeletedOn') IS NULL
    BEGIN
        THROW 50001, 'Soft delete requires dbo.Employees.IsDeleted and dbo.Employees.DeletedOn columns.', 1;
    END;

    DECLARE @Sql NVARCHAR(MAX) =
    N'UPDATE dbo.Employees
      SET
          IsDeleted = 1,
          DeletedOn = GETDATE(),
          ActiveStatusId = @ActiveStatusId
      WHERE CAST(Id AS int) = @Id;';

    EXEC sp_executesql
        @Sql,
        N'@Id INT, @ActiveStatusId INT',
        @Id = @Id,
        @ActiveStatusId = @ActiveStatusId;

    SELECT @Id AS Id;
END;
