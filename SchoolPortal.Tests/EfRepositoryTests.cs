using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.DataAccess;
using SchoolPortal.Api.Models;
using CodeFirst = SchoolPortal.Api.DataAccess.CodeFirst;
using DbFirst = SchoolPortal.Api.DataAccess.DbFirst;

namespace SchoolPortal.Tests;

/// <summary>
/// Tests the two EF Core repositories (Code First and Database First) against EF's
/// in-memory provider. No SQL Server is needed; every test gets a fresh, empty database.
/// Each test runs once for each approach.
/// </summary>
public class EfRepositoryTests
{
    public static IEnumerable<object[]> EfApproaches => new[]
    {
        new object[] { Approaches.CodeFirst },
        new object[] { Approaches.DbFirst }
    };

    private static ICourseRepository NewRepository(string approach)
    {
        var name = Guid.NewGuid().ToString();
        return approach == Approaches.CodeFirst
            ? new CodeFirst.CourseRepository(new CodeFirst.AppDbContext(
                new DbContextOptionsBuilder<CodeFirst.AppDbContext>().UseInMemoryDatabase(name).Options))
            : new DbFirst.CourseRepository(new DbFirst.SchoolPortalContext(
                new DbContextOptionsBuilder<DbFirst.SchoolPortalContext>().UseInMemoryDatabase(name).Options));
    }

    [Theory, MemberData(nameof(EfApproaches))]
    public async Task Create_ThenGetById_ReturnsSavedCourse(string approach)
    {
        // Arrange
        var repo = NewRepository(approach);

        // Act
        var id = await repo.CreateAsync(new Course { Title = "Networks", Credits = 3 });
        var loaded = await repo.GetByIdAsync(id);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal("Networks", loaded!.Title);
        Assert.Equal(3, loaded.Credits);
    }

    [Theory, MemberData(nameof(EfApproaches))]
    public async Task GetAll_ReturnsCoursesOrderedById(string approach)
    {
        var repo = NewRepository(approach);
        await repo.CreateAsync(new Course { Title = "A", Credits = 2 });
        await repo.CreateAsync(new Course { Title = "B", Credits = 2 });

        var all = await repo.GetAllAsync();

        Assert.Equal(new[] { "A", "B" }, all.Select(c => c.Title));
        Assert.True(all[0].CourseId < all[1].CourseId);
    }

    [Theory, MemberData(nameof(EfApproaches))]
    public async Task Update_ExistingCourse_ChangesValues(string approach)
    {
        var repo = NewRepository(approach);
        var id = await repo.CreateAsync(new Course { Title = "Old", Credits = 2 });

        var updated = await repo.UpdateAsync(new Course { CourseId = id, Title = "New", Credits = 5 });

        Assert.True(updated);
        var reloaded = await repo.GetByIdAsync(id);
        Assert.Equal("New", reloaded!.Title);
        Assert.Equal(5, reloaded.Credits);
    }

    [Theory, MemberData(nameof(EfApproaches))]
    public async Task Update_And_Delete_UnknownId_ReturnFalse(string approach)
    {
        var repo = NewRepository(approach);

        Assert.False(await repo.UpdateAsync(new Course { CourseId = 999, Title = "X", Credits = 1 }));
        Assert.False(await repo.DeleteAsync(999));
    }

    [Theory, MemberData(nameof(EfApproaches))]
    public async Task Delete_ExistingCourse_RemovesIt(string approach)
    {
        var repo = NewRepository(approach);
        var id = await repo.CreateAsync(new Course { Title = "Temp", Credits = 1 });

        var deleted = await repo.DeleteAsync(id);

        Assert.True(deleted);
        Assert.Null(await repo.GetByIdAsync(id));
    }
}
