using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SchoolPortal.Api.DataAccess;

namespace SchoolPortal.Tests;

/// <summary>
/// SqlException scenarios with a REAL SqlException (not a fake).
/// The repositories are pointed at an address where no SQL Server is listening,
/// so SqlConnection.Open throws a genuine SqlException. The tests prove the
/// ADO.NET Data Access Layer catches it and re-throws DataAccessException
/// (which the controllers turn into HTTP 500 - see CoursesControllerTests).
/// </summary>
public class SqlExceptionScenarioTests
{
    // Port 1 on the local machine: nothing listens there, so the connection is refused quickly.
    private const string UnreachableServer =
        "Server=tcp:127.0.0.1,1;Database=Nothing;User Id=test;Password=test;Connect Timeout=3;TrustServerCertificate=True;";

    private static IConfiguration BrokenConfig() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = UnreachableServer
        })
        .Build();

    [Fact]
    public async Task CourseRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        // Arrange
        var repository = new CourseRepository(BrokenConfig());

        // Act
        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetAllAsync());

        // Assert - the original SqlException is kept as the inner exception
        Assert.IsType<SqlException>(ex.InnerException);
    }

    [Fact]
    public async Task UserRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        var repository = new UserRepository(BrokenConfig());

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetByEmailAsync("a@b.com"));

        Assert.IsType<SqlException>(ex.InnerException);
    }
}
