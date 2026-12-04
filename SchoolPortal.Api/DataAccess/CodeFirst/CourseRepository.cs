using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using CourseEntity = SchoolPortal.Api.DataAccess.CodeFirst.Entities.Course;
using Course = SchoolPortal.Api.Models.Course;

namespace SchoolPortal.Api.DataAccess.CodeFirst;

/// <summary>
/// PART 2 - Repository for Courses using EF Core Code First (LINQ instead of SQL).
/// Works with the Code First entity classes and maps them to the shared API model.
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _db;

    public CourseRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<IReadOnlyList<Course>> GetAllAsync() =>
        Run<IReadOnlyList<Course>>(async () =>
            (await _db.Courses.AsNoTracking().OrderBy(c => c.CourseId).ToListAsync())
                .Select(ToModel).ToList(),
            "Could not load courses.");

    public Task<Course?> GetByIdAsync(int courseId) =>
        Run<Course?>(async () =>
        {
            var entity = await _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == courseId);
            return entity == null ? null : ToModel(entity);
        }, $"Could not load course {courseId}.");

    public Task<int> CreateAsync(Course course) =>
        Run(async () =>
        {
            var entity = new CourseEntity
            {
                Title = course.Title,
                Description = course.Description,
                Credits = course.Credits,
                CreatedBy = course.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };
            _db.Courses.Add(entity);
            await _db.SaveChangesAsync();      // EF runs the INSERT and fills in CourseId
            return entity.CourseId;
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

    private static Course ToModel(CourseEntity e) => new()
    {
        CourseId = e.CourseId,
        Title = e.Title,
        Description = e.Description,
        Credits = e.Credits,
        CreatedBy = e.CreatedBy,
        CreatedAt = e.CreatedAt
    };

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
