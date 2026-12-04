using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SchoolPortalEF.Api.Models;

/// <summary>
/// Code First model: EF Core creates the Users table from this class.
/// Data Annotations below set keys, required columns, lengths and column types.
/// </summary>
[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "date")]
    public DateTime DateOfBirth { get; set; }

    [Required, MaxLength(10)]
    public string Designation { get; set; } = string.Empty;   // "Student" or "Teacher"

    [Required, MaxLength(256), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    [JsonIgnore]                                               // never send the hash to the browser
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Navigation properties (relationships)
    [JsonIgnore] public ICollection<Course> CoursesCreated { get; set; } = new List<Course>();
    [JsonIgnore] public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public static class Roles
{
    public const string Student = "Student";
    public const string Teacher = "Teacher";

    public static bool IsValid(string? role) => role == Student || role == Teacher;
}
