using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolPortalDbFirst.Api.DataAccess;
using SchoolPortalDbFirst.Api.Models;
using SchoolPortalDbFirst.Api.Services;

namespace SchoolPortalDbFirst.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService auth, ILogger<AuthController> logger)
    {
        _auth = auth;
        _logger = logger;
    }

    // POST api/auth/register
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

    // POST api/auth/login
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
