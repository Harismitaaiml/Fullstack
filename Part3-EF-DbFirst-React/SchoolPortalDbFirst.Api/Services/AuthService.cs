using SchoolPortalDbFirst.Api.DataAccess;
using SchoolPortalDbFirst.Api.Models;

namespace SchoolPortalDbFirst.Api.Services;

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);   // null = wrong email or password
}

/// <summary>Business logic for account creation and login.</summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;

    public AuthService(IUserRepository users, IPasswordHasher hasher, ITokenService tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        if (request == null)
            return new RegisterResult(RegisterStatus.InvalidInput, "Request body is required.");
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email))
            return new RegisterResult(RegisterStatus.InvalidInput, "Name and email are required.");
        if (!Roles.IsValid(request.Designation))
            return new RegisterResult(RegisterStatus.InvalidInput, "Designation must be 'Student' or 'Teacher'.");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            return new RegisterResult(RegisterStatus.InvalidInput, "Password must be at least 6 characters.");
        if (request.DateOfBirth.Date >= DateTime.UtcNow.Date)
            return new RegisterResult(RegisterStatus.InvalidInput, "Date of birth must be in the past.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _users.GetByEmailAsync(email) != null)
            return new RegisterResult(RegisterStatus.EmailTaken, "An account with this email already exists.");

        await _users.CreateAsync(new User
        {
            Name = request.Name.Trim(),
            DateOfBirth = DateOnly.FromDateTime(request.DateOfBirth),   // SQL 'date' scaffolds to DateOnly
            Designation = request.Designation,
            Email = email,
            PasswordHash = _hasher.Hash(request.Password)
        });

        return new RegisterResult(RegisterStatus.Success);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            return null;

        var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
        if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
            return null;

        var (token, expiresAt) = _tokens.CreateToken(user);
        return new AuthResponse
        {
            Token = token,
            Name = user.Name,
            Email = user.Email,
            Role = user.Designation,
            ExpiresAt = expiresAt
        };
    }
}
