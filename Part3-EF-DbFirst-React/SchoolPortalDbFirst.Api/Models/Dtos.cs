using System.ComponentModel.DataAnnotations;

namespace SchoolPortalDbFirst.Api.Models;

// DTOs = the shapes of JSON that travel between the React app and the API.

public class RegisterRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public string Designation { get; set; } = string.Empty;   // "Student" or "Teacher"

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

/// <summary>
/// What the API sends back for a course. We return a DTO instead of the scaffolded
/// entity so the JSON shape does not change when the database is re-scaffolded,
/// and navigation properties (CreatedByNavigation, Enrollments) are never serialized.
/// </summary>
public class CourseDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Credits { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public static CourseDto From(Course c) => new()
    {
        CourseId = c.CourseId,
        Title = c.Title,
        Description = c.Description,
        Credits = c.Credits,
        CreatedBy = c.CreatedBy,
        CreatedAt = c.CreatedAt
    };
}

public class CourseRequest
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, 10)]
    public int Credits { get; set; }
}

public enum RegisterStatus
{
    Success,
    InvalidInput,
    EmailTaken
}

public record RegisterResult(RegisterStatus Status, string? Error = null);
