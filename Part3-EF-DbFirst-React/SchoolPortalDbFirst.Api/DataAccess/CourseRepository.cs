using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolPortalDbFirst.Api.Data;
using SchoolPortalDbFirst.Api.Models;

namespace SchoolPortalDbFirst.Api.DataAccess;

/// <summary>
/// Repository for Courses using the scaffolded EF Core DbContext (DB First).
/// Controllers talk to ICourseRepository, so tests can replace this class with a Moq mock.
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly SchoolPortalContext _db;

    public CourseRepository(SchoolPortalContext db)
    {
        _db = db;
    }

    public Task<IReadOnlyList<Course>> GetAllAsync() =>
        Run<IReadOnlyList<Course>>(async () =>
            await _db.Courses.AsNoTracking().OrderBy(c => c.CourseId).ToListAsync(),
            "Could not load courses.");

    public Task<Course?> GetByIdAsync(int courseId) =>
        Run(() => _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == courseId),
            $"Could not load course {courseId}.");

    public Task<int> CreateAsync(Course course) =>
        Run(async () =>
        {
            course.CreatedAt = DateTime.UtcNow;
            _db.Courses.Add(course);
            await _db.SaveChangesAsync();      // EF runs the INSERT and fills in CourseId
            return course.CourseId;
        }, "Could not create the course.");

    public Task<bool> UpdateAsync(Course course) =>
        Run(async () =>
        {
            var existing = await _db.Courses.FindAsync(course.CourseId);
            if (existing == null) return false;

            existing.Title = course.Title;
            existing.Description = course.Description;
            existing.Credits = course.Credits;
            await _db.SaveChangesAsync();      // change tracking -> UPDATE only changed columns
            return true;
        }, $"Could not update course {course.CourseId}.");

    public Task<bool> DeleteAsync(int courseId) =>
        Run(async () =>
        {
            var existing = await _db.Courses.FindAsync(courseId);
            if (existing == null) return false;

            _db.Courses.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }, $"Could not delete course {courseId}.");

    // Turns EF / SQL Server errors into one exception type for the controllers.
    private static async Task<T> Run<T>(Func<Task<T>> operation, string message)
    {
        try
        {
            return await operation();
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException(message, ex);
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(message, ex);
        }
        catch (InvalidOperationException ex) when (ex.InnerException is SqlException)
        {
            // EF Core wraps some connection failures ("transient failure") this way
            throw new DataAccessException(message, ex);
        }
    }
}
