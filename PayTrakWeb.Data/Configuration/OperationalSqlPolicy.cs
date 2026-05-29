namespace PayTrakWeb.Data.Configuration;

public static class OperationalSqlPolicy
{
    public const int LongRunningCommandTimeoutSeconds = 300;
    public const int ApplicationLockCommandTimeoutSeconds = 30;
    public const int ImmediateApplicationLockTimeoutMilliseconds = 0;
    public const string ExclusiveLockMode = "Exclusive";
    public const string TransactionLockOwner = "Transaction";
    public const string SessionLockOwner = "Session";
}
