using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolPortalDbFirst.Api.Data;
using SchoolPortalDbFirst.Api.Models;

namespace SchoolPortalDbFirst.Api.DataAccess;

/// <summary>Repository for Users using EF Core.</summary>
public class UserRepository : IUserRepository
{
    private readonly SchoolPortalContext _db;

    public UserRepository(SchoolPortalContext db)
    {
        _db = db;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        try
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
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
            user.CreatedAt = DateTime.UtcNow;
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user.UserId;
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
