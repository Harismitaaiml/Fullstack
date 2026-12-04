using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace SchoolPortal.Api.DataAccess.DbFirst.Models;

// ---------------------------------------------------------------------------
// DB FIRST TIP: never edit the scaffolded files (User.cs, Course.cs ...), because
// re-running Scaffold-DbContext -Force overwrites them. Instead, add Data
// Annotations here using "partial" classes + [ModelMetadataType]. This file is
// NOT generated, so your validation rules survive every re-scaffold.
// ---------------------------------------------------------------------------

[ModelMetadataType(typeof(CourseMetadata))]
public partial class Course { }

public class CourseMetadata
{
    [Required, StringLength(150)]
    public string Title { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, 10)]
    public int Credits { get; set; }
}

[ModelMetadataType(typeof(UserMetadata))]
public partial class User { }

public class UserMetadata
{
    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = null!;

    [Required, RegularExpression("^(Student|Teacher)$")]
    public string Designation { get; set; } = null!;
}
