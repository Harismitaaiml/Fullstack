using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolPortal.Api.DataAccess;
using AdoNet = SchoolPortal.Api.DataAccess.AdoNet;
using CodeFirst = SchoolPortal.Api.DataAccess.CodeFirst;
using DbFirst = SchoolPortal.Api.DataAccess.DbFirst;

namespace SchoolPortal.Tests;

/// <summary>
/// SqlException scenarios with a REAL SqlException (not a fake), for all three approaches.
/// Every repository is pointed at an address where no SQL Server is listening, so the
/// connection fails with a genuine SqlException. The tests prove each data-access layer
/// catches it and re-throws DataAccessException (which the controller turns into HTTP 500).
/// </summary>
public class SqlExceptionScenarioTests
{
    // Port 1 on the local machine: nothing listens there, so the connection is refused quickly.
    private const string UnreachableServer =
        "Server=tcp:127.0.0.1,1;Database=Nothing;User Id=test;Password=test;Connect Timeout=3;TrustServerCertificate=True;";

    private static IConfiguration BrokenAdoConfig() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:AdoNet"] = UnreachableServer })
        .Build();

    private static CodeFirst.AppDbContext BrokenCodeFirstContext() =>
        new(new DbContextOptionsBuilder<CodeFirst.AppDbContext>().UseSqlServer(UnreachableServer).Options);

    private static DbFirst.SchoolPortalContext BrokenDbFirstContext() =>
        new(new DbContextOptionsBuilder<DbFirst.SchoolPortalContext>().UseSqlServer(UnreachableServer).Options);

    // EF Core may hand back the SqlException directly or wrapped once more.
    private static bool ContainsSqlException(Exception? ex)
    {
        for (var e = ex; e != null; e = e.InnerException)
            if (e is SqlException) return true;
        return false;
    }

    // ---------- Part 1: ADO.NET ----------

    [Fact]
    public async Task AdoNet_CourseRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        // Arrange
        var repository = new AdoNet.CourseRepository(BrokenAdoConfig());

        // Act
        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetAllAsync());

        // Assert - the original SqlException is kept as the inner exception
        Assert.IsType<SqlException>(ex.InnerException);
    }

    [Fact]
    public async Task AdoNet_UserRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        var repository = new AdoNet.UserRepository(BrokenAdoConfig());

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetByEmailAsync("a@b.com"));

        Assert.IsType<SqlException>(ex.InnerException);
    }

    // ---------- Part 2: EF Core Code First ----------

    [Fact]
    public async Task CodeFirst_CourseRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        await using var db = BrokenCodeFirstContext();
        var repository = new CodeFirst.CourseRepository(db);

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetAllAsync());

        Assert.True(ContainsSqlException(ex.InnerException));
    }

    [Fact]
    public async Task CodeFirst_UserRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        await using var db = BrokenCodeFirstContext();
        var repository = new CodeFirst.UserRepository(db);

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetByEmailAsync("a@b.com"));

        Assert.True(ContainsSqlException(ex.InnerException));
    }

    // ---------- Part 3: EF Core Database First ----------

    [Fact]
    public async Task DbFirst_CourseRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        await using var db = BrokenDbFirstContext();
        var repository = new DbFirst.CourseRepository(db);

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetAllAsync());

        Assert.True(ContainsSqlException(ex.InnerException));
    }

    [Fact]
    public async Task DbFirst_UserRepository_WhenSqlServerIsUnreachable_WrapsTheSqlException()
    {
        await using var db = BrokenDbFirstContext();
        var repository = new DbFirst.UserRepository(db);

        var ex = await Assert.ThrowsAsync<DataAccessException>(() => repository.GetByEmailAsync("a@b.com"));

        Assert.True(ContainsSqlException(ex.InnerException));
    }
}
