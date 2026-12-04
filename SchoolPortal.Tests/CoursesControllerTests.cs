using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SchoolPortal.Api.Controllers;
using SchoolPortal.Api.DataAccess;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Tests;

/// <summary>
/// Unit tests for the shared course controller logic (CoursesControllerBase).
/// The same code serves /api/ado, /api/codefirst and /api/dbfirst, so it is tested once here.
/// The ADO.NET repository is replaced by a Moq mock, so no test touches SQL Server.
/// Every test follows Arrange - Act - Assert.
/// </summary>
public class CoursesControllerTests
{
    private readonly Mock<ICourseRepository> _repoMock = new();
    private readonly TestCoursesController _controller;

    public CoursesControllerTests()
    {
        _controller = new TestCoursesController(_repoMock.Object)
        {
            // Pretend a Teacher (UserId 1) is logged in.
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "1"),
                        new Claim(ClaimTypes.Role, Roles.Teacher)
                    }, "TestAuth"))
                }
            }
        };
    }

    private static List<Course> SampleCourses() => new()
    {
        new Course { CourseId = 1, Title = "Database Systems", Credits = 4 },
        new Course { CourseId = 2, Title = "Web API Development", Credits = 3 }
    };

    // ---------- READ ----------

    [Fact]
    public async Task GetAll_ReturnsOk_WithAllCourses()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(SampleCourses());

        // Act
        var result = await _controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var courses = Assert.IsAssignableFrom<IEnumerable<Course>>(ok.Value);
        Assert.Equal(2, courses.Count());
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOk_WithCourse()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(SampleCourses()[0]);

        var result = await _controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var course = Assert.IsType<Course>(ok.Value);
        Assert.Equal("Database Systems", course.Title);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Theory]                      // Edge cases: zero and negative ids
    [InlineData(0)]
    [InlineData(-5)]
    public async Task GetById_InvalidId_ReturnsBadRequest_AndNeverCallsDatabase(int id)
    {
        var result = await _controller.GetById(id);

        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    // ---------- CREATE ----------

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreated_AndSavesOnce()
    {
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(10);
        var request = new CourseRequest { Title = "  Cloud Computing  ", Description = "Azure basics", Credits = 3 };

        var result = await _controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var course = Assert.IsType<Course>(created.Value);
        Assert.Equal(10, course.CourseId);
        Assert.Equal("Cloud Computing", course.Title);           // title is trimmed
        Assert.Equal(1, course.CreatedBy);                        // taken from the JWT
        _repoMock.Verify(r => r.CreateAsync(It.Is<Course>(c => c.Title == "Cloud Computing")), Times.Once);
    }

    [Fact]
    public async Task Create_NullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Create(null);

        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Theory]                      // Invalid values
    [InlineData("", 3)]           // empty title
    [InlineData("   ", 3)]        // whitespace title
    [InlineData("Maths", 0)]      // credits below range
    [InlineData("Maths", 11)]     // credits above range
    public async Task Create_InvalidData_ReturnsBadRequest(string title, int credits)
    {
        var result = await _controller.Create(new CourseRequest { Title = title, Credits = credits });

        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    // ---------- UPDATE ----------

    [Fact]
    public async Task Update_ExistingCourse_ReturnsNoContent()
    {
        _repoMock.Setup(r => r.UpdateAsync(It.Is<Course>(c => c.CourseId == 1))).ReturnsAsync(true);

        var result = await _controller.Update(1, new CourseRequest { Title = "Advanced DB", Credits = 5 });

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Update_UnknownCourse_ReturnsNotFound()
    {
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(false);

        var result = await _controller.Update(42, new CourseRequest { Title = "Anything", Credits = 2 });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task Delete_ExistingCourse_ReturnsNoContent()
    {
        _repoMock.Setup(r => r.DeleteAsync(2)).ReturnsAsync(true);

        var result = await _controller.Delete(2);

        Assert.IsType<NoContentResult>(result);
        _repoMock.Verify(r => r.DeleteAsync(2), Times.Once);
    }

    [Fact]
    public async Task Delete_UnknownCourse_ReturnsNotFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(77)).ReturnsAsync(false);

        var result = await _controller.Delete(77);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- EXCEPTION HANDLING (SQL Server failures) ----------

    [Fact]
    public async Task GetAll_WhenDatabaseFails_Returns500()
    {
        _repoMock.Setup(r => r.GetAllAsync())
                 .ThrowsAsync(new DataAccessException("SQL Server is unreachable"));

        var result = await _controller.GetAll();

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status500InternalServerError, error.StatusCode);
    }

    [Fact]
    public async Task Create_WhenDatabaseFails_Returns500()
    {
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Course>()))
                 .ThrowsAsync(new DataAccessException("Constraint violation"));

        var result = await _controller.Create(new CourseRequest { Title = "Physics", Credits = 4 });

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status500InternalServerError, error.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenDatabaseFails_Returns500()
    {
        _repoMock.Setup(r => r.DeleteAsync(It.IsAny<int>()))
                 .ThrowsAsync(new DataAccessException("Timeout expired"));

        var result = await _controller.Delete(3);

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status500InternalServerError, error.StatusCode);
    }
}

/// <summary>
/// A concrete controller for unit tests: it hands the mocked repository straight to the
/// shared base class (the real controllers get theirs from dependency injection).
/// </summary>
public class TestCoursesController : CoursesControllerBase
{
    public TestCoursesController(ICourseRepository repository)
        : base(repository, NullLogger.Instance) { }
}
