using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SchoolPortal.Api.DataAccess.CodeFirst.Entities;

/// <summary>PART 2 - Code First entity for the Courses table (the records Teachers manage).</summary>
[Table("Courses")]
public class Course
{
    [Key]
    public int CourseId { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(1, 10)]
    public int Credits { get; set; }

    // Foreign key to Users (the Teacher who created it) - configured in AppDbContext
    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    [JsonIgnore] public User? Creator { get; set; }
    [JsonIgnore] public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

/// <summary>Link table: which Student is enrolled in which Course (many-to-many).</summary>
[Table("Enrollments")]
public class Enrollment
{
    [Key]
    public int EnrollmentId { get; set; }

    public int UserId { get; set; }
    public int CourseId { get; set; }

    [Column(TypeName = "date")]
    public DateTime EnrolledOn { get; set; }

    [JsonIgnore] public User? User { get; set; }
    [JsonIgnore] public Course? Course { get; set; }
}
