using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolPortal.Api.Controllers;
using SchoolPortal.Api.DataAccess;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Tests;

/// <summary>
/// Checks the [Authorize] and [Route] attributes (fast, pure unit tests).
/// </summary>
public class RoleAttributeTests
{
    [Theory]
    [InlineData(nameof(CoursesControllerBase.Create))]
    [InlineData(nameof(CoursesControllerBase.Update))]
    [InlineData(nameof(CoursesControllerBase.Delete))]
    public void WriteActions_RequireTeacherRole(string actionName)
    {
        var method = typeof(CoursesControllerBase).GetMethod(actionName)!;

        var authorize = method.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(Roles.Teacher, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(CoursesControllerBase.GetAll))]
    [InlineData(nameof(CoursesControllerBase.GetById))]
    public void ReadActions_AreOpenToAnyLoggedInUser(string actionName)
    {
        var method = typeof(CoursesControllerBase).GetMethod(actionName)!;

        // No role restriction on the action itself...
        Assert.Null(method.GetCustomAttribute<AuthorizeAttribute>());
        // ...but the controller still demands a logged-in user.
        Assert.NotNull(typeof(CoursesControllerBase).GetCustomAttribute<AuthorizeAttribute>());
    }

    [Theory]   // One API: each part has its own URL inside it
    [InlineData(typeof(AdoCoursesController), "api/ado/courses")]
    [InlineData(typeof(CodeFirstCoursesController), "api/codefirst/courses")]
    [InlineData(typeof(DbFirstCoursesController), "api/dbfirst/courses")]
    [InlineData(typeof(AdoAuthController), "api/ado/auth")]
    [InlineData(typeof(CodeFirstAuthController), "api/codefirst/auth")]
    [InlineData(typeof(DbFirstAuthController), "api/dbfirst/auth")]
    public void EachApproach_HasItsOwnRoute(Type controller, string expectedRoute)
    {
        var route = controller.GetCustomAttribute<RouteAttribute>();

        Assert.NotNull(route);
        Assert.Equal(expectedRoute, route!.Template);
    }
}

/// <summary>
/// Runs the real API in memory with real JWT validation, with every data-access approach's
/// repository mocked. Each test runs once per approach (ado, codefirst, dbfirst) and proves
/// Students get 403 on create/update/delete while Teachers succeed.
/// </summary>
public class RoleAccessIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly Mock<ICourseRepository> _repoMock = new();

    public static IEnumerable<object[]> AllApproaches => Approaches.All.Select(a => new object[] { a });

    public RoleAccessIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>());
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(1);
        _repoMock.Setup(r => r.DeleteAsync(It.IsAny<int>())).ReturnsAsync(true);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(true);

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                // Later registrations win: every approach now uses the mock (no database needed).
                foreach (var approach in Approaches.All)
                    services.AddKeyedSingleton(approach, _repoMock.Object);
            });
            // The in-memory test server has no HTTPS port; hide that harmless warning.
            builder.ConfigureLogging(logging =>
                logging.AddFilter("Microsoft.AspNetCore.HttpsPolicy", LogLevel.Error));
        });
    }

    private HttpClient ClientFor(string? role)
    {
        var client = _factory.CreateClient();
        if (role != null)
        {
            var tokens = _factory.Services.GetRequiredService<ITokenService>();
            var (token, _) = tokens.CreateToken(new User
            {
                UserId = 1, Name = "Test " + role, Email = role.ToLower() + "@test.com", Designation = role
            });
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    private static readonly CourseRequest NewCourse = new() { Title = "Chemistry", Credits = 3 };

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task NoToken_GetCourses_Returns401(string approach)
    {
        var response = await ClientFor(null).GetAsync($"/api/{approach}/courses");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Student_CanReadCourses(string approach)
    {
        var response = await ClientFor(Roles.Student).GetAsync($"/api/{approach}/courses");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Student_CannotCreateCourse_Returns403(string approach)
    {
        var response = await ClientFor(Roles.Student).PostAsJsonAsync($"/api/{approach}/courses", NewCourse);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Student_CannotUpdateCourse_Returns403(string approach)
    {
        var response = await ClientFor(Roles.Student).PutAsJsonAsync($"/api/{approach}/courses/1", NewCourse);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Student_CannotDeleteCourse_Returns403(string approach)
    {
        var response = await ClientFor(Roles.Student).DeleteAsync($"/api/{approach}/courses/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Teacher_CanCreateCourse_Returns201(string approach)
    {
        var response = await ClientFor(Roles.Teacher).PostAsJsonAsync($"/api/{approach}/courses", NewCourse);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Teacher_CanUpdateCourse_Returns204(string approach)
    {
        var response = await ClientFor(Roles.Teacher).PutAsJsonAsync($"/api/{approach}/courses/1", NewCourse);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory, MemberData(nameof(AllApproaches))]
    public async Task Teacher_CanDeleteCourse_Returns204(string approach)
    {
        var response = await ClientFor(Roles.Teacher).DeleteAsync($"/api/{approach}/courses/1");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
