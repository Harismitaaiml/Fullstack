using SchoolPortalEF.Api.Models;

namespace SchoolPortalEF.Api.DataAccess;

public interface ICourseRepository
{
    Task<IReadOnlyList<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int courseId);
    Task<int> CreateAsync(Course course);          // returns the new CourseId
    Task<bool> UpdateAsync(Course course);         // false = no such course
    Task<bool> DeleteAsync(int courseId);          // false = no such course
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(User user);              // returns the new UserId
}
