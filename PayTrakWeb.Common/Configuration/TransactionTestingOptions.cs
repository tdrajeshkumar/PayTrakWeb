namespace PayTrakWeb.Common.Configuration;

public sealed class TransactionTestingOptions
{
    public const string SectionName = "TransactionTesting";

    public bool ForceRollbackTestFailure { get; set; }
}
