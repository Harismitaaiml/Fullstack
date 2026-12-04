namespace SchoolPortal.Api.DataAccess;

/// <summary>
/// Thrown by the repositories when SQL Server fails (wraps the original SqlException).
/// SqlException has no public constructor, so wrapping it lets the controllers
/// handle database failures in one place AND lets unit tests simulate them with Moq.
/// </summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
