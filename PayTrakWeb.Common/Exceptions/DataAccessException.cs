namespace PayTrakWeb.Common.Exceptions;

public sealed class DataAccessException : AppException
{
    public DataAccessException(string message)
        : base(message)
    {
    }

    public DataAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
