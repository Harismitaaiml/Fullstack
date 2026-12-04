using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Api.DataAccess;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Controllers;

/// <summary>
/// Registration and login - written ONCE and shared by all three parts.
/// Each part keeps its users in its own database, so each has its own auth URL.
/// </summary>
[ApiController]
[AllowAnonymous]
public abstract class AuthControllerBase : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ILogger _logger;

    protected AuthControllerBase(IAuthService auth, ILogger logger)
    {
        _auth = auth;
        _logger = logger;
    }

    // POST api/{approach}/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await _auth.RegisterAsync(request);
            return result.Status switch
            {
                RegisterStatus.Success => StatusCode(StatusCodes.Status201Created, new { message = "Account created." }),
                RegisterStatus.EmailTaken => Conflict(new { message = result.Error }),
                _ => BadRequest(new { message = result.Error })
            };
        }
        catch (DataAccessException ex)
        {
            _logger.LogError(ex, "Register failed");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Database error. Please try again later." });
        }
    }

    // POST api/{approach}/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _auth.LoginAsync(request);
            if (response == null)
                return Unauthorized(new { message = "Invalid email or password." });
            return Ok(response);
        }
        catch (DataAccessException ex)
        {
            _logger.LogError(ex, "Login failed");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Database error. Please try again later." });
        }
    }
}

/// <summary>PART 1 - /api/ado/auth (users in SchoolPortalDb)</summary>
[Route("api/" + Approaches.AdoNet + "/auth")]
public class AdoAuthController : AuthControllerBase
{
    public AdoAuthController(IServiceProvider services, ILogger<AdoAuthController> logger)
        : base(services.GetRequiredKeyedService<IAuthService>(Approaches.AdoNet), logger) { }
}

/// <summary>PART 2 - /api/codefirst/auth (users in SchoolPortalEfDb)</summary>
[Route("api/" + Approaches.CodeFirst + "/auth")]
public class CodeFirstAuthController : AuthControllerBase
{
    public CodeFirstAuthController(IServiceProvider services, ILogger<CodeFirstAuthController> logger)
        : base(services.GetRequiredKeyedService<IAuthService>(Approaches.CodeFirst), logger) { }
}

/// <summary>PART 3 - /api/dbfirst/auth (users in SchoolPortalDbFirstDb)</summary>
[Route("api/" + Approaches.DbFirst + "/auth")]
public class DbFirstAuthController : AuthControllerBase
{
    public DbFirstAuthController(IServiceProvider services, ILogger<DbFirstAuthController> logger)
        : base(services.GetRequiredKeyedService<IAuthService>(Approaches.DbFirst), logger) { }
}
