using System.Data;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.DataAccess;

/// <summary>Data Access Layer for Users (ADO.NET + stored procedures).</summary>
public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("dbo.sp_Users_GetByEmail", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new User
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash"))
            };
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not load the user.", ex);
        }
    }

    public async Task<int> CreateAsync(User user)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("dbo.sp_Users_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
            command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = user.DateOfBirth.Date;
            command.Parameters.Add("@Designation", SqlDbType.NVarChar, 10).Value = user.Designation;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = user.Email;
            command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = user.PasswordHash;

            await connection.OpenAsync();
            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not create the user.", ex);
        }
    }
}
