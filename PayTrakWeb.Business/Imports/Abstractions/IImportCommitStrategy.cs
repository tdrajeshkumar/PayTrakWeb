namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportCommitStrategy
{
    string ImportType { get; }

    Task<int> CommitAsync(Models.ImportSession session, CancellationToken cancellationToken = default);
}
