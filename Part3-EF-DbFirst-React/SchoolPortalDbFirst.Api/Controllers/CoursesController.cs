using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolPortalDbFirst.Api.DataAccess;
using SchoolPortalDbFirst.Api.Models;

namespace SchoolPortalDbFirst.Api.Controllers;

/// <summary>
/// Controller (the "C" in MVC): handles HTTP requests for Courses.
/// Any logged-in user (Student or Teacher) can READ.
/// Only Teachers can CREATE, UPDATE and DELETE.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]   // every action needs a valid JWT
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repository;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(ICourseRepository repository, ILogger<CoursesController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET api/courses  (Student + Teacher)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var courses = await _repository.GetAllAsync();
            return Ok(courses.Select(CourseDto.From).ToList());
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/courses/5  (Student + Teacher)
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
            return Ok(CourseDto.From(course));
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // POST api/courses  (Teacher only)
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
            return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, CourseDto.From(course));
        }
        catch (DataAccessException ex)
        {
            return DatabaseError(ex);
        }
    }

    // PUT api/courses/5  (Teacher only)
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

    // DELETE api/courses/5  (Teacher only)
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
        _logger.LogError(ex, "Database error in CoursesController");
        return StatusCode(StatusCodes.Status500InternalServerError,
            new { message = "A database error occurred. Please try again later." });
    }
}
