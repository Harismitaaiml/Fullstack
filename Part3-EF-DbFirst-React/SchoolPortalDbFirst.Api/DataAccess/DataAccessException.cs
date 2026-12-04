namespace SchoolPortalDbFirst.Api.DataAccess;

/// <summary>
/// Thrown by the repositories when the database fails (wraps DbUpdateException / SqlException).
/// Controllers catch this one type, and unit tests can simulate a database failure
/// with Moq: repo.Setup(...).ThrowsAsync(new DataAccessException("...")).
/// </summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
