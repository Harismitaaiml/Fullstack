using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SchoolPortal.Api.DataAccess;
using SchoolPortal.Api.Services;
using AdoNet = SchoolPortal.Api.DataAccess.AdoNet;
using CodeFirst = SchoolPortal.Api.DataAccess.CodeFirst;
using DbFirst = SchoolPortal.Api.DataAccess.DbFirst;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddControllers();

// =============================================================================
//  ONE API, THREE DATA-ACCESS APPROACHES (each with its own database)
//  Every repository is registered as a "keyed service". The key ("ado",
//  "codefirst", "dbfirst") is also the URL segment: /api/{key}/courses.
// =============================================================================

// ---- Part 1: ADO.NET + stored procedures -> SchoolPortalDb ----------------------
builder.Services.AddKeyedScoped<ICourseRepository, AdoNet.CourseRepository>(Approaches.AdoNet);
builder.Services.AddKeyedScoped<IUserRepository, AdoNet.UserRepository>(Approaches.AdoNet);

// ---- Part 2: EF Core Code First (migrations) -> SchoolPortalEfDb -----------------
builder.Services.AddDbContext<CodeFirst.AppDbContext>(options =>
    options.UseSqlServer(config.GetConnectionString("CodeFirst")));
builder.Services.AddKeyedScoped<ICourseRepository, CodeFirst.CourseRepository>(Approaches.CodeFirst);
builder.Services.AddKeyedScoped<IUserRepository, CodeFirst.UserRepository>(Approaches.CodeFirst);

// ---- Part 3: EF Core Database First (Scaffold-DbContext) -> SchoolPortalDbFirstDb -
builder.Services.AddDbContext<DbFirst.SchoolPortalContext>(options =>
    options.UseSqlServer(config.GetConnectionString("DbFirst")));
builder.Services.AddKeyedScoped<ICourseRepository, DbFirst.CourseRepository>(Approaches.DbFirst);
builder.Services.AddKeyedScoped<IUserRepository, DbFirst.UserRepository>(Approaches.DbFirst);

// ---- Shared services (same for all three) ----------------------------------------
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
foreach (var approach in Approaches.All)
{
    // One AuthService per approach, each reading users from its own database.
    builder.Services.AddKeyedScoped<IAuthService>(approach, (sp, key) => new AuthService(
        sp.GetRequiredKeyedService<IUserRepository>(key),
        sp.GetRequiredService<IPasswordHasher>(),
        sp.GetRequiredService<ITokenService>()));
}

// ---- JWT authentication (one token format for the whole API) --------------------
var jwtKey = config["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing from appsettings.json.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = config["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

// ---- Swagger (with an "Authorize" button for the JWT) ------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SchoolPortal API",
        Version = "v1",
        Description = "One API for all three parts: /api/ado (ADO.NET), /api/codefirst (EF Code First), /api/dbfirst (EF Database First)."
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the token returned by /api/{approach}/auth/login"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ---- HTTP pipeline ------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();   // "/" -> landing page, "/part1/" "/part2/" "/part3/" -> each frontend
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Makes Program visible to the integration tests (WebApplicationFactory<Program>).
public partial class Program { }
