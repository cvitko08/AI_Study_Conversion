# BRS_API Infrastructure — .NET 10 Web API Foundation

This plan scaffolds the BRS_API project from its current bare `dotnet new webapi` state into a fully configured .NET 10 Web API with ASP.NET Core Identity, JWT authentication, EF Core targeting the existing BadgeRelease SQL Server database, and the foundational patterns (Result, GlobalExceptionHandler, CORS) that all future feature work will depend on. There is no direct legacy controller being migrated here; this establishes the auth and infrastructure layer that replaces the legacy SimpleMembership/FormsAuthentication system used by the IDS/CompanyBadgeStore WebForms app.

## User Review Required

> [!IMPORTANT]
> **JWT Secret Key** — The `Jwt:SecretKey` must be configured via `dotnet user-secrets` before running in development and via environment variable or Azure Key Vault in production. It must never be committed to source. Confirm the key storage mechanism for your deployment environment before implementation.

> [!IMPORTANT]
> **SQL Server Connection String** — The `DefaultConnection` targets `Server=.;Database=BadgeRelease`. Confirm the local SQL Server instance name and that the BadgeRelease database is accessible. If the instance is named (e.g., `.\SQLEXPRESS`), the connection string must be updated accordingly.

> [!NOTE]
> **Legacy Table Coexistence** — `BrsIdentityDbContext` will create new ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, etc.) alongside the existing legacy `webpages_Membership`, `webpages_Roles`, and `webpages_UsersInRoles` tables. EF migrations must NOT modify or drop any `webpages_*` tables. Confirm which schema/table prefix the Identity tables should use to avoid collisions.

> [!NOTE]
> **Target Framework** — `api-standards.md` specifies .NET Core 10 as the target runtime. The current `BRS_API` project was scaffolded with the default template. The `.csproj` `<TargetFramework>` must be updated to `net10.0` before adding packages.

> [!NOTE]
> **Refresh Token Storage** — Refresh tokens are stored server-side (database). This plan includes a `RefreshToken` entity and EF table. Confirm whether token rotation (invalidate-on-use) is required at this phase.

---

## Legacy → API Endpoint Mapping

### Authentication (replaces IDS FormsAuthentication / SimpleMembership)

| Legacy Action | New API Endpoint | Verb | Description |
|---|---|---|---|
| `Account/Login` (FormsAuth POST) | `/api/auth/login` | POST | Username + password; returns access token JWT + sets HTTP-only refresh cookie |
| `Account/LogOff` | `/api/auth/logout` | POST | Revokes server-side refresh token, clears cookie |
| *(none — cookie auto-refresh)* | `/api/auth/refresh` | POST | Uses refresh cookie to issue new access token |
| *(none — server-side session)* | `/api/auth/me` | GET | Returns current user claims from JWT (requires `[Authorize]`) |

---

## Proposed Changes

### Solution & Project Scaffolding

#### [MODIFIED] [BRS_API.csproj](../../BRS_API.csproj)

Update `<TargetFramework>` to `net10.0` and add all required NuGet packages.

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.*" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.*" />
    <PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="10.*" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.*" />
  </ItemGroup>
</Project>
```

#### [EXISTING] [BRS_API.Tests.csproj](../../../BRS_API.Tests/BRS_API.Tests.csproj)

Add test NuGet packages: `Moq`, `Moq.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.InMemory`.

---

### Database / EF Core

#### [NEW] [Data/BrsIdentityDbContext.cs](../../Data/BrsIdentityDbContext.cs)

Extends `IdentityDbContext<ApplicationUser>`. Targets the existing BadgeRelease database. Includes `RefreshToken` DbSet. Legacy `webpages_*` tables are mapped read-only (no migrations touching them) via `modelBuilder.Entity<T>().ToTable(...).HasNoKey()` or simply left unmapped — they are not needed in this context.

```csharp
public class BrsIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public BrsIdentityDbContext(DbContextOptions<BrsIdentityDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // All Identity tables use default AspNet* names
        // Legacy webpages_* tables are not mapped here
    }
}
```

---

### Models / Entities

#### [NEW] [Models/ApplicationUser.cs](../../Models/ApplicationUser.cs)

Extends `IdentityUser` with legacy bridge fields. `LegacyUserId` maps to the `webpages_Membership` user identifier for cross-referencing during migration.

```csharp
public class ApplicationUser : IdentityUser
{
    public int? LegacyUserId { get; set; }
    public string? DisplayName { get; set; }
    public string? Department { get; set; }
}
```

#### [NEW] [Models/RefreshToken.cs](../../Models/RefreshToken.cs)

Server-side refresh token store. One-to-many with `ApplicationUser`.

```csharp
public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRevoked { get; set; }
    public ApplicationUser User { get; set; } = null!;
}
```

---

### Common Infrastructure

#### [NEW] [Common/Result.cs](../../Common/Result.cs)

Result pattern used by all services. Controllers map `ErrorType` to HTTP status codes.

```csharp
public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Value { get; private set; }
    public string? Error { get; private set; }
    public ResultErrorType ErrorType { get; private set; }

    public static Result<T> Ok(T value) =>
        new() { IsSuccess = true, Value = value, ErrorType = ResultErrorType.None };

    public static Result<T> Fail(string error, ResultErrorType type) =>
        new() { IsSuccess = false, Error = error, ErrorType = type };
}

public enum ResultErrorType { None, Validation, NotFound, Unauthorized, Conflict }
```

---

### Middleware

#### [NEW] [Middleware/GlobalExceptionHandler.cs](../../Middleware/GlobalExceptionHandler.cs)

Implements `IExceptionHandler`. Logs the exception, returns RFC 7807 `ProblemDetails` with status 500. Prevents stack trace leakage in all environments.

```csharp
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        logger.LogError(exception, "Unhandled exception");
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = 500,
            Title  = "An unexpected error occurred."
        }, ct);
        return true;
    }
}
```

---

### Auth Feature

#### [NEW] [Features/Auth/TokenService.cs](../../Features/Auth/TokenService.cs)

Generates the HS256 JWT access token and cryptographically random refresh token. Reads config from `IConfiguration` (`Jwt` section).

```csharp
public interface ITokenService
{
    string GenerateAccessToken(ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
}
```

Access token claims: `sub` (userId), `email`, `name`, `legacy_user_id`, `roles[]`.
Signed with `SymmetricSecurityKey` + `HmacSha256`. `ClockSkew = TimeSpan.Zero`.

#### [NEW] [Features/Auth/AuthService.cs](../../Features/Auth/AuthService.cs)

Orchestrates login, refresh, and logout. Uses `UserManager<ApplicationUser>`, `SignInManager<ApplicationUser>`, `ITokenService`, and `BrsIdentityDbContext` for refresh token CRUD.

```csharp
public interface IAuthService
{
    Task<Result<AuthTokenDto>> LoginAsync(LoginRequestDto request);
    Task<Result<AuthTokenDto>> RefreshAsync(string refreshToken);
    Task<Result<bool>> LogoutAsync(string refreshToken);
}
```

#### [NEW] [Features/Auth/AuthController.cs](../../Features/Auth/AuthController.cs)

Four endpoints. All anonymous except `GET /api/auth/me`.

```csharp
[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]     // → authService.LoginAsync(dto)    → 200 + sets cookie
    [HttpPost("refresh")]   // → authService.RefreshAsync(cookie) → 200
    [HttpPost("logout")]    // → authService.LogoutAsync(cookie)  → 204
    [HttpGet("me")]         // → User.Claims → 200 UserInfoDto    [Authorize]
}
```

Refresh cookie options: `HttpOnly=true`, `Secure=true`, `SameSite=Strict`, `Path=/api/auth`, expires in 7 days.

Controller error mapping:

```csharp
return result.ErrorType switch
{
    ResultErrorType.NotFound     => NotFound(result.Error),
    ResultErrorType.Validation   => BadRequest(result.Error),
    ResultErrorType.Unauthorized => Unauthorized(result.Error),
    ResultErrorType.Conflict     => Conflict(result.Error),
    _                            => StatusCode(500)
};
```

---

### Request / Response DTOs

#### [NEW] [Features/Auth/Dtos/LoginRequestDto.cs](../../Features/Auth/Dtos/LoginRequestDto.cs)

```csharp
public record LoginRequestDto(
    [Required] string Username,
    [Required] string Password
);
```

#### [NEW] [Features/Auth/Dtos/AuthTokenDto.cs](../../Features/Auth/Dtos/AuthTokenDto.cs)

```csharp
public record AuthTokenDto(string AccessToken, DateTime ExpiresAt);
```

#### [NEW] [Features/Auth/Dtos/UserInfoDto.cs](../../Features/Auth/Dtos/UserInfoDto.cs)

```csharp
public record UserInfoDto(
    string UserId,
    string Email,
    string DisplayName,
    int? LegacyUserId,
    IEnumerable<string> Roles
);
```

---

### Configuration / DI Wiring

#### [MODIFIED] [Program.cs](../../Program.cs)

Replace the weather forecast template. Register all services in dependency order, then configure the middleware pipeline.

```csharp
// --- Services ---
builder.Services.AddControllers();
builder.Services.AddDbContext<BrsIdentityDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opts =>
{
    opts.Password.RequiredLength = 8;
    opts.Password.RequireNonAlphanumeric = false;
    opts.Lockout.MaxFailedAccessAttempts = 5;
    opts.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    opts.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<BrsIdentityDbContext>()
.AddDefaultTokenProviders();

var jwtSettings = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(opts =>
{
    opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opts.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opts =>
{
    opts.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = jwtSettings["Issuer"],
        ValidAudience            = jwtSettings["Audience"],
        IssuerSigningKey         = new SymmetricSecurityKey(
                                       Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)),
        ClockSkew                = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

builder.Services.AddCors(opts =>
    opts.AddPolicy("SpaPolicy", p =>
        p.WithOrigins("http://localhost:5173", "https://<prod-domain>")
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// --- Pipeline (order matters) ---
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("SpaPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

#### [MODIFIED] [appsettings.json](../../appsettings.json)

Add `ConnectionStrings` and `Jwt` sections. `SecretKey` left as placeholder — set via user-secrets.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=BadgeRelease;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Issuer": "BRS_API",
    "Audience": "BRS_UX",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7,
    "SecretKey": "<set-via-user-secrets-in-dev>"
  }
}
```

---

### EF Migration

#### [NEW] [Data/Migrations/](../../Data/Migrations/)

Run after all entities and context are wired:

```bash
dotnet ef migrations add InitialIdentitySchema --project BRS_API
dotnet ef database update --project BRS_API
```

Review the generated migration to confirm NO `webpages_*` table operations are included before running `database update`.

---

## Verification Plan

### Automated Tests

**xUnit + Moq + Moq.EntityFrameworkCore** per `api-testing.md`.

| Test Class | Coverage |
|---|---|
| `TokenServiceTests` | `GenerateAccessToken_ValidUser_ContainsExpectedClaims`, `GenerateAccessToken_IncludesRoles`, `GenerateRefreshToken_IsBase64UrlSafe` |
| `AuthServiceTests` | `LoginAsync_ValidCredentials_ReturnsTokenDto`, `LoginAsync_WrongPassword_ReturnsUnauthorized`, `LoginAsync_LockedAccount_ReturnsUnauthorized`, `LoginAsync_UnknownUser_ReturnsUnauthorized`, `RefreshAsync_ValidToken_ReturnsNewAccessToken`, `RefreshAsync_ExpiredToken_ReturnsUnauthorized`, `RefreshAsync_RevokedToken_ReturnsUnauthorized`, `LogoutAsync_ValidToken_RevokesAndReturnsTrue` |
| `AuthControllerTests` | `Login_ValidRequest_Returns200WithToken`, `Login_InvalidCredentials_Returns401`, `Login_BadModel_Returns400`, `Refresh_ValidCookie_Returns200`, `Refresh_MissingCookie_Returns401`, `Logout_ValidToken_Returns204`, `Me_Authenticated_Returns200WithClaims`, `Me_Unauthenticated_Returns401` |

```bash
dotnet test BRS_API.Tests
```

### Manual Verification

1. Run `dotnet run --project BRS_API` — confirm startup with no errors.
2. Open Swagger UI at `https://localhost:7006/swagger` — confirm `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout`, `GET /api/auth/me` are listed.
3. `POST /api/auth/login` with valid credentials — confirm 200 response with `accessToken`, `Set-Cookie: refreshToken` header present, `HttpOnly` and `Secure` flags visible.
4. `GET /api/auth/me` with `Authorization: Bearer <token>` — confirm 200 with user claims.
5. `GET /api/auth/me` without token — confirm 401.
6. `POST /api/auth/logout` — confirm 204, `Set-Cookie` clears the refresh cookie.
7. Verify SQL Server `BadgeRelease` database: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `RefreshTokens` tables created; `webpages_Membership` table untouched.
8. Force an unhandled exception — confirm response is `{"status":500,"title":"An unexpected error occurred."}` with no stack trace.
