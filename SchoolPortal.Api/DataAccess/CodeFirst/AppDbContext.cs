using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.DataAccess.CodeFirst.Entities;
using Roles = SchoolPortal.Api.Models.Roles;

namespace SchoolPortal.Api.DataAccess.CodeFirst;

/// <summary>
/// PART 2 (Code First) - DbContext = the central EF Core class. It knows every table (DbSet), and
/// OnModelCreating uses the Fluent API to add the rules that Data Annotations
/// cannot express: unique indexes, check constraints, relationships, delete
/// behaviour and seed data. Migrations are generated from this class.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Users ------------------------------------------------------
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.ToTable(t => t.HasCheckConstraint("CK_Users_Designation", "[Designation] IN ('Student', 'Teacher')"));
        });

        // ---- Courses ----------------------------------------------------
        modelBuilder.Entity<Course>(e =>
        {
            e.Property(c => c.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.ToTable(t => t.HasCheckConstraint("CK_Courses_Credits", "[Credits] BETWEEN 1 AND 10"));

            // One Teacher -> many Courses. Restrict = cannot delete a user who created courses.
            e.HasOne(c => c.Creator)
             .WithMany(u => u.CoursesCreated)
             .HasForeignKey(c => c.CreatedBy)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Enrollments (many-to-many link) ------------------------------
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();

            e.HasOne(x => x.User)
             .WithMany(u => u.Enrollments)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Course)
             .WithMany(c => c.Enrollments)
             .HasForeignKey(x => x.CourseId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- Seed data (inserted by the migration) --------------------------
        // teacher@school.com / Teacher@123   and   student@school.com / Student@123
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1, Name = "Asha Teacher", DateOfBirth = new DateTime(1985, 6, 15),
                Designation = Roles.Teacher, Email = "teacher@school.com", CreatedAt = seedDate,
                PasswordHash = "100000.pRrq3yt63zBrsJGE9HC9uw==.5EBUd4vyRvbCqjBbEQ9dcfjOKcMMBMCE44ACcfnns8M="
            },
            new User
            {
                UserId = 2, Name = "Ravi Student", DateOfBirth = new DateTime(2004, 2, 20),
                Designation = Roles.Student, Email = "student@school.com", CreatedAt = seedDate,
                PasswordHash = "100000.CMgB98Tkzeky//aHA7ugAg==.6qwncSOSDCjrgOuIThG8bpNTiyXpqPb4YsWOvFUfi84="
            });

        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId = 1, Title = "Database Systems", Description = "Relational design, normalization and SQL.", Credits = 4, CreatedBy = 1, CreatedAt = seedDate },
            new Course { CourseId = 2, Title = "Web API Development", Description = "Building RESTful services with ASP.NET Core.", Credits = 3, CreatedBy = 1, CreatedAt = seedDate },
            new Course { CourseId = 3, Title = "Software Testing", Description = "Unit, integration and end-to-end testing.", Credits = 3, CreatedBy = 1, CreatedAt = seedDate });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { EnrollmentId = 1, UserId = 2, CourseId = 1, EnrolledOn = seedDate },
            new Enrollment { EnrollmentId = 2, UserId = 2, CourseId = 3, EnrolledOn = seedDate });
    }
}
