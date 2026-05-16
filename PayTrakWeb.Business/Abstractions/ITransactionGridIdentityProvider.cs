namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionGridIdentityProvider
{
    string CreateRowId(
        string moduleKey,
        int payGroupId,
        string employeeCode);

    string CreateCellId(
        string rowId,
        string columnKey);
}
