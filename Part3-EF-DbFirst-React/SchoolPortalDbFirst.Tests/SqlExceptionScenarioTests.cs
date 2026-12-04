using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolPortalDbFirst.Api.Data;
using SchoolPortalDbFirst.Api.DataAccess;

namespace SchoolPortalDbFirst.Tests;

/// <summary>
/// SqlException scenarios with a REAL SqlException (not a fake).
/// The DbContext is pointed at an address where no SQL Server is listening, so
/// EF Core fails with a genuine SqlException. The tests prove the repositories
/// catch it and re-throw DataAccessException (which the controllers turn into
/// HTTP 500 - see CoursesControllerTests).
/// </summary>
public class SqlExceptionScenarioTests
{
    // Port 1 on the local machine: nothing listens there, so the connection is refused quickly.
    private const string UnreachableServer =
        "Server=tcp:127.0.0.1,1;Database=Nothing;User Id=test;Password=test;Connect Timeout=3;TrustServerCertificate=True;";

    private static SchoolPortalContext BrokenContext() =>
        new(new DbContextOptionsBuilder<SchoolPortalContext>().UseSqlServer(UnreachableServer).Options);

    // EF Core may hand back the SqlException directly or wrapped once more.
    private static bool ContainsSqlException(Exception? ex)
    {
        for (var e = ex; e != null; e = e.InnerException)
            if (e is SqlException) return true;
        return false;
    }

    [Fact]
    public async Task CourseRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        // Arrange
        await using var db = BrokenContext();
        var repository = new CourseRepository(db);

        // Act
        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetAllAsync());

        // Assert - the original SqlException is kept inside
        Assert.True(ContainsSqlException(ex.InnerException));
    }

    [Fact]
    public async Task UserRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        await using var db = BrokenContext();
        var repository = new UserRepository(db);

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetByEmailAsync("a@b.com"));

        Assert.True(ContainsSqlException(ex.InnerException));
    }
}
