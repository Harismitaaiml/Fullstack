using System.Data;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.DataAccess;

/// <summary>
/// Data Access Layer for Courses, written with plain ADO.NET (no ORM).
/// Every call opens a SqlConnection, runs a stored procedure through a SqlCommand
/// with parameters (prevents SQL injection) and maps the result by hand.
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly string _connectionString;

    public CourseRepository(IConfiguration configuration)
    {
        // Connection string comes from appsettings.json and is injected via IConfiguration.
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    // SqlDataReader: fast, forward-only, read-only.
    public async Task<IReadOnlyList<Course>> GetAllAsync()
    {
        var courses = new List<Course>();
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("dbo.sp_Courses_GetAll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                courses.Add(MapCourse(reader));
            }
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not load courses.", ex);
        }
        return courses;
    }

    // SqlDataAdapter + DataSet: the "disconnected" approach. The adapter opens the
    // connection, fills the DataSet in memory and closes the connection again.
    public Task<Course?> GetByIdAsync(int courseId)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.sp_Courses_GetById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;

            using var adapter = new SqlDataAdapter(command);
            var dataSet = new DataSet();
            adapter.Fill(dataSet, "Courses");

            var table = dataSet.Tables["Courses"];
            if (table == null || table.Rows.Count == 0)
            {
                return Task.FromResult<Course?>(null);
            }

            var row = table.Rows[0];
            var course = new Course
            {
                CourseId = (int)row["CourseId"],
                Title = (string)row["Title"],
                Description = row["Description"] == DBNull.Value ? null : (string)row["Description"],
                Credits = (int)row["Credits"],
                CreatedBy = row["CreatedBy"] == DBNull.Value ? null : (int)row["CreatedBy"],
                CreatedAt = (DateTime)row["CreatedAt"]
            };
            return Task.FromResult<Course?>(course);
        }
        catch (SqlException ex)
        {
            throw new DataAccessException($"Could not load course {courseId}.", ex);
        }
    }

    public async Task<int> CreateAsync(Course course)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("dbo.sp_Courses_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
            command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value =
                (object?)course.Description ?? DBNull.Value;
            command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;
            command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value =
                (object?)course.CreatedBy ?? DBNull.Value;

            await connection.OpenAsync();
            var newId = await command.ExecuteScalarAsync();
            return Convert.ToInt32(newId);
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not create the course.", ex);
        }
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("dbo.sp_Courses_Update", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@CourseId", SqlDbType.Int).Value = course.CourseId;
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
            command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value =
                (object?)course.Description ?? DBNull.Value;
            command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;

            await connection.OpenAsync();
            var rows = Convert.ToInt32(await command.ExecuteScalarAsync());
            return rows > 0;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException($"Could not update course {course.CourseId}.", ex);
        }
    }

    public async Task<bool> DeleteAsync(int courseId)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("dbo.sp_Courses_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;

            await connection.OpenAsync();
            var rows = Convert.ToInt32(await command.ExecuteScalarAsync());
            return rows > 0;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException($"Could not delete course {courseId}.", ex);
        }
    }

    private static Course MapCourse(SqlDataReader reader) => new()
    {
        CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
        Title = reader.GetString(reader.GetOrdinal("Title")),
        Description = reader.IsDBNull(reader.GetOrdinal("Description"))
            ? null : reader.GetString(reader.GetOrdinal("Description")),
        Credits = reader.GetInt32(reader.GetOrdinal("Credits")),
        CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy"))
            ? null : reader.GetInt32(reader.GetOrdinal("CreatedBy")),
        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
    };
}
