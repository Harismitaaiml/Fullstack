using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UserEntity = SchoolPortal.Api.DataAccess.CodeFirst.Entities.User;
using User = SchoolPortal.Api.Models.User;

namespace SchoolPortal.Api.DataAccess.CodeFirst;

/// <summary>PART 2 - Repository for Users using EF Core Code First.</summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        try
        {
            var e = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
            return e == null ? null : new User
            {
                UserId = e.UserId,
                Name = e.Name,
                DateOfBirth = e.DateOfBirth,
                Designation = e.Designation,
                Email = e.Email,
                PasswordHash = e.PasswordHash
            };
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not load the user.", ex);
        }
        catch (InvalidOperationException ex) when (ex.InnerException is SqlException)
        {
            throw new DataAccessException("Could not load the user.", ex);
        }
    }

    public async Task<int> CreateAsync(User user)
    {
        try
        {
            var entity = new UserEntity
            {
                Name = user.Name,
                DateOfBirth = user.DateOfBirth.Date,
                Designation = user.Designation,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                CreatedAt = DateTime.UtcNow
            };
            _db.Users.Add(entity);
            await _db.SaveChangesAsync();
            return entity.UserId;
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException("Could not create the user.", ex);
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not create the user.", ex);
        }
        catch (InvalidOperationException ex) when (ex.InnerException is SqlException)
        {
            throw new DataAccessException("Could not create the user.", ex);
        }
    }
}
