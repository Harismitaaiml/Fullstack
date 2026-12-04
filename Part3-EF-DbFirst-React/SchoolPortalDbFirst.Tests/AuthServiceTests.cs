using Moq;
using SchoolPortalDbFirst.Api.DataAccess;
using SchoolPortalDbFirst.Api.Models;
using SchoolPortalDbFirst.Api.Services;

namespace SchoolPortalDbFirst.Tests;

/// <summary>Unit tests for registration, login and password hashing (user DAL mocked).</summary>
public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _usersMock = new();
    private readonly Mock<ITokenService> _tokensMock = new();
    private readonly PasswordHasher _hasher = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _tokensMock.Setup(t => t.CreateToken(It.IsAny<User>()))
                   .Returns(("fake.jwt.token", DateTime.UtcNow.AddHours(1)));
        _service = new AuthService(_usersMock.Object, _hasher, _tokensMock.Object);
    }

    private static RegisterRequest ValidRegistration() => new()
    {
        Name = "Meera",
        DateOfBirth = new DateTime(2003, 5, 10),
        Designation = Roles.Student,
        Email = "Meera@School.com",
        Password = "Secret@1"
    };

    [Fact]
    public async Task Register_NewUser_SavesHashedPassword_NotPlainText()
    {
        _usersMock.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        User? saved = null;
        _usersMock.Setup(u => u.CreateAsync(It.IsAny<User>()))
                  .Callback<User>(u => saved = u)
                  .ReturnsAsync(5);

        var result = await _service.RegisterAsync(ValidRegistration());

        Assert.Equal(RegisterStatus.Success, result.Status);
        Assert.NotNull(saved);
        Assert.Equal("meera@school.com", saved!.Email);               // normalised
        Assert.NotEqual("Secret@1", saved.PasswordHash);               // not stored in plain text
        Assert.True(_hasher.Verify("Secret@1", saved.PasswordHash));   // but still verifiable
    }

    [Fact]
    public async Task Register_ExistingEmail_ReturnsEmailTaken()
    {
        _usersMock.Setup(u => u.GetByEmailAsync("meera@school.com"))
                  .ReturnsAsync(new User { UserId = 1, Email = "meera@school.com" });

        var result = await _service.RegisterAsync(ValidRegistration());

        Assert.Equal(RegisterStatus.EmailTaken, result.Status);
        _usersMock.Verify(u => u.CreateAsync(It.IsAny<User>()), Times.Never);
    }

    [Theory]
    [InlineData("Admin")]       // not an allowed designation
    [InlineData("")]
    public async Task Register_InvalidDesignation_ReturnsInvalidInput(string designation)
    {
        var request = ValidRegistration();
        request.Designation = designation;

        var result = await _service.RegisterAsync(request);

        Assert.Equal(RegisterStatus.InvalidInput, result.Status);
    }

    [Fact]
    public async Task Register_FutureDateOfBirth_ReturnsInvalidInput()
    {
        var request = ValidRegistration();
        request.DateOfBirth = DateTime.UtcNow.AddDays(10);

        var result = await _service.RegisterAsync(request);

        Assert.Equal(RegisterStatus.InvalidInput, result.Status);
    }

    [Fact]
    public async Task Login_CorrectPassword_ReturnsTokenAndRole()
    {
        _usersMock.Setup(u => u.GetByEmailAsync("teacher@school.com")).ReturnsAsync(new User
        {
            UserId = 1, Name = "Asha", Email = "teacher@school.com",
            Designation = Roles.Teacher, PasswordHash = _hasher.Hash("Teacher@123")
        });

        var response = await _service.LoginAsync(new LoginRequest { Email = "teacher@school.com", Password = "Teacher@123" });

        Assert.NotNull(response);
        Assert.Equal("fake.jwt.token", response!.Token);
        Assert.Equal(Roles.Teacher, response.Role);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        _usersMock.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync(new User
        {
            Email = "teacher@school.com", PasswordHash = _hasher.Hash("Teacher@123")
        });

        var response = await _service.LoginAsync(new LoginRequest { Email = "teacher@school.com", Password = "wrong" });

        Assert.Null(response);
        _tokensMock.Verify(t => t.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsNull()
    {
        _usersMock.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var response = await _service.LoginAsync(new LoginRequest { Email = "nobody@school.com", Password = "x" });

        Assert.Null(response);
    }

    [Fact]
    public async Task Login_WhenDatabaseFails_ExceptionBubblesUp()
    {
        _usersMock.Setup(u => u.GetByEmailAsync(It.IsAny<string>()))
                  .ThrowsAsync(new DataAccessException("SQL Server down"));

        await Assert.ThrowsAsync<DataAccessException>(() =>
            _service.LoginAsync(new LoginRequest { Email = "a@b.com", Password = "x" }));
    }

    [Fact]
    public void PasswordHasher_SamePasswordTwice_GivesDifferentHashes_BothVerify()
    {
        var h1 = _hasher.Hash("abc123");
        var h2 = _hasher.Hash("abc123");

        Assert.NotEqual(h1, h2);                    // random salt
        Assert.True(_hasher.Verify("abc123", h1));
        Assert.True(_hasher.Verify("abc123", h2));
        Assert.False(_hasher.Verify("ABC123", h1));
    }
}
