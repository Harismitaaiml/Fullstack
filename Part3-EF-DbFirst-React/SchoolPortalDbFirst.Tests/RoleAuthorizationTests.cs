using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolPortalDbFirst.Api.Controllers;
using SchoolPortalDbFirst.Api.DataAccess;
using SchoolPortalDbFirst.Api.Models;
using SchoolPortalDbFirst.Api.Services;

namespace SchoolPortalDbFirst.Tests;

/// <summary>
/// Part 1: checks the [Authorize] attributes on the controller (fast, pure unit test).
/// </summary>
public class RoleAttributeTests
{
    [Theory]
    [InlineData(nameof(CoursesController.Create))]
    [InlineData(nameof(CoursesController.Update))]
    [InlineData(nameof(CoursesController.Delete))]
    public void WriteActions_RequireTeacherRole(string actionName)
    {
        var method = typeof(CoursesController).GetMethod(actionName)!;

        var authorize = method.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(Roles.Teacher, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(CoursesController.GetAll))]
    [InlineData(nameof(CoursesController.GetById))]
    public void ReadActions_AreOpenToAnyLoggedInUser(string actionName)
    {
        var method = typeof(CoursesController).GetMethod(actionName)!;

        // No role restriction on the action itself...
        Assert.Null(method.GetCustomAttribute<AuthorizeAttribute>());
        // ...but the controller still demands a logged-in user.
        Assert.NotNull(typeof(CoursesController).GetCustomAttribute<AuthorizeAttribute>());
    }
}

/// <summary>
/// Part 2: runs the real API in memory with real JWT validation, but with the
/// EF Core repository mocked. Proves Students get 403 on CRUD and Teachers succeed.
/// </summary>
public class RoleAccessIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly Mock<ICourseRepository> _repoMock = new();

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
                services.RemoveAll<ICourseRepository>();
                services.AddSingleton(_repoMock.Object);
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

    [Fact]
    public async Task NoToken_GetCourses_Returns401()
    {
        var response = await ClientFor(null).GetAsync("/api/courses");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Student_CanReadCourses()
    {
        var response = await ClientFor(Roles.Student).GetAsync("/api/courses");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Student_CannotCreateCourse_Returns403()
    {
        var response = await ClientFor(Roles.Student).PostAsJsonAsync("/api/courses", NewCourse);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Fact]
    public async Task Student_CannotDeleteCourse_Returns403()
    {
        var response = await ClientFor(Roles.Student).DeleteAsync("/api/courses/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Student_CannotUpdateCourse_Returns403()
    {
        var response = await ClientFor(Roles.Student).PutAsJsonAsync("/api/courses/1", NewCourse);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Fact]
    public async Task Teacher_CanUpdateCourse_Returns204()
    {
        var response = await ClientFor(Roles.Teacher).PutAsJsonAsync("/api/courses/1", NewCourse);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Teacher_CanCreateCourse_Returns201()
    {
        var response = await ClientFor(Roles.Teacher).PostAsJsonAsync("/api/courses", NewCourse);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Teacher_CanDeleteCourse_Returns204()
    {
        var response = await ClientFor(Roles.Teacher).DeleteAsync("/api/courses/1");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
