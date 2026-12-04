using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Api.DataAccess;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Controllers;

/// <summary>
/// Controller (the "C" in MVC) for Courses - written ONCE and shared by all three parts.
/// Any logged-in user (Student or Teacher) can READ. Only Teachers can CREATE, UPDATE, DELETE.
/// The three small controllers below only choose the URL and the data-access approach.
/// </summary>
[ApiController]
[Authorize]   // every action needs a valid JWT
public abstract class CoursesControllerBase : ControllerBase
{
    private readonly ICourseRepository _repository;
    private readonly ILogger _logger;

    protected CoursesControllerBase(ICourseRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET api/{approach}/courses  (Student + Teacher)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var courses = await _repository.GetAllAsync();
            return Ok(courses);
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/{approach}/courses/5  (Student + Teacher)
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Id must be a positive number." });

        try
        {
            var course = await _repository.GetByIdAsync(id);
            if (course == null)
                return NotFound(new { message = $"Course {id} was not found." });
            return Ok(course);
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // POST api/{approach}/courses  (Teacher only)
    [HttpPost]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Create([FromBody] CourseRequest? request)
    {
        var validationError = Validate(request);
        if (validationError != null)
            return BadRequest(new { message = validationError });

        try
        {
            var course = new Course
            {
                Title = request!.Title.Trim(),
                Description = request.Description?.Trim(),
                Credits = request.Credits,
                CreatedBy = CurrentUserId()
            };
            course.CourseId = await _repository.CreateAsync(course);
            course.CreatedAt = DateTime.UtcNow;
            return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, course);
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // PUT api/{approach}/courses/5  (Teacher only)
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Update(int id, [FromBody] CourseRequest? request)
    {
        if (id <= 0)
            return BadRequest(new { message = "Id must be a positive number." });

        var validationError = Validate(request);
        if (validationError != null)
            return BadRequest(new { message = validationError });

        try
        {
            var updated = await _repository.UpdateAsync(new Course
            {
                CourseId = id,
                Title = request!.Title.Trim(),
                Description = request.Description?.Trim(),
                Credits = request.Credits
            });
            if (!updated)
                return NotFound(new { message = $"Course {id} was not found." });
            return NoContent();
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // DELETE api/{approach}/courses/5  (Teacher only)
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Id must be a positive number." });

        try
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Course {id} was not found." });
            return NoContent();
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // ---- helpers ---------------------------------------------------------

    // Checked here (not only by [ApiController]) so the rules also apply in unit tests.
    private static string? Validate(CourseRequest? request)
    {
        if (request == null) return "Request body is required.";
        if (string.IsNullOrWhiteSpace(request.Title)) return "Title is required.";
        if (request.Title.Length > 150) return "Title must be 150 characters or fewer.";
        if (request.Description?.Length > 1000) return "Description must be 1000 characters or fewer.";
        if (request.Credits < 1 || request.Credits > 10) return "Credits must be between 1 and 10.";
        return null;
    }

    private int? CurrentUserId()
    {
        var value = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    private ObjectResult DatabaseError(Exception ex)
    {
        _logger.LogError(ex, "Database error in {Controller}", GetType().Name);
        return StatusCode(StatusCodes.Status500InternalServerError,
            new { message = "A database error occurred. Please try again later." });
    }
}

/// <summary>PART 1 - /api/ado/courses -> ADO.NET + stored procedures -> SchoolPortalDb</summary>
[Route("api/" + Approaches.AdoNet + "/courses")]
public class AdoCoursesController : CoursesControllerBase
{
    public AdoCoursesController(IServiceProvider services, ILogger<AdoCoursesController> logger)
        : base(services.GetRequiredKeyedService<ICourseRepository>(Approaches.AdoNet), logger) { }
}

/// <summary>PART 2 - /api/codefirst/courses -> EF Core Code First -> SchoolPortalEfDb</summary>
[Route("api/" + Approaches.CodeFirst + "/courses")]
public class CodeFirstCoursesController : CoursesControllerBase
{
    public CodeFirstCoursesController(IServiceProvider services, ILogger<CodeFirstCoursesController> logger)
        : base(services.GetRequiredKeyedService<ICourseRepository>(Approaches.CodeFirst), logger) { }
}

/// <summary>PART 3 - /api/dbfirst/courses -> EF Core Database First -> SchoolPortalDbFirstDb</summary>
[Route("api/" + Approaches.DbFirst + "/courses")]
public class DbFirstCoursesController : CoursesControllerBase
{
    public DbFirstCoursesController(IServiceProvider services, ILogger<DbFirstCoursesController> logger)
        : base(services.GetRequiredKeyedService<ICourseRepository>(Approaches.DbFirst), logger) { }
}
