namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IMasterImportCommitRepository
{
    Task<HashSet<string>> GetExistingShortNamesAsync(string targetTableName, CancellationToken cancellationToken = default);

    Task<HashSet<string>> GetExistingNamesAsync(string targetTableName, CancellationToken cancellationToken = default);

    Task<int> CommitAsync(string targetTableName, IReadOnlyCollection<(string ShortName, string Name)> rows, CancellationToken cancellationToken = default);
}
