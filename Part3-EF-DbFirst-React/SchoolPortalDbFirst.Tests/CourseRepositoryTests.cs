using Microsoft.EntityFrameworkCore;
using SchoolPortalDbFirst.Api.Data;
using SchoolPortalDbFirst.Api.DataAccess;
using SchoolPortalDbFirst.Api.Models;

namespace SchoolPortalDbFirst.Tests;

/// <summary>
/// Tests the EF Core repository (using the scaffolded DbContext) against EF's in-memory database provider.
/// No SQL Server is needed; every test gets its own fresh, empty database.
/// </summary>
public class CourseRepositoryTests
{
    private static SchoolPortalContext NewContext()
    {
        var options = new DbContextOptionsBuilder<SchoolPortalContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new SchoolPortalContext(options);
    }

    [Fact]
    public async Task Create_ThenGetById_ReturnsSavedCourse()
    {
        // Arrange
        await using var db = NewContext();
        var repo = new CourseRepository(db);

        // Act
        var id = await repo.CreateAsync(new Course { Title = "Networks", Credits = 3 });
        var loaded = await repo.GetByIdAsync(id);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal("Networks", loaded!.Title);
    }

    [Fact]
    public async Task GetAll_ReturnsCoursesOrderedById()
    {
        await using var db = NewContext();
        db.Courses.AddRange(
            new Course { CourseId = 20, Title = "B", Credits = 2 },
            new Course { CourseId = 10, Title = "A", Credits = 2 });
        await db.SaveChangesAsync();
        var repo = new CourseRepository(db);

        var all = await repo.GetAllAsync();

        Assert.Equal(new[] { 10, 20 }, all.Select(c => c.CourseId));
    }

    [Fact]
    public async Task Update_ExistingCourse_ChangesValues()
    {
        await using var db = NewContext();
        var repo = new CourseRepository(db);
        var id = await repo.CreateAsync(new Course { Title = "Old", Credits = 2 });

        var updated = await repo.UpdateAsync(new Course { CourseId = id, Title = "New", Credits = 5 });

        Assert.True(updated);
        var reloaded = await repo.GetByIdAsync(id);
        Assert.Equal("New", reloaded!.Title);
        Assert.Equal(5, reloaded.Credits);
    }

    [Fact]
    public async Task Update_And_Delete_UnknownId_ReturnFalse()
    {
        await using var db = NewContext();
        var repo = new CourseRepository(db);

        Assert.False(await repo.UpdateAsync(new Course { CourseId = 999, Title = "X", Credits = 1 }));
        Assert.False(await repo.DeleteAsync(999));
    }

    [Fact]
    public async Task Delete_ExistingCourse_RemovesIt()
    {
        await using var db = NewContext();
        var repo = new CourseRepository(db);
        var id = await repo.CreateAsync(new Course { Title = "Temp", Credits = 1 });

        var deleted = await repo.DeleteAsync(id);

        Assert.True(deleted);
        Assert.Null(await repo.GetByIdAsync(id));
    }
}
