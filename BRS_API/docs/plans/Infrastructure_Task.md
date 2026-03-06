# BRS_API Infrastructure — .NET 10 Web API Foundation

## Planning
- [ ] Read `BRS_API/docs/infrastructure.md` for full scaffolding spec
- [ ] Read `.agents/rules/api-standards.md` for code conventions
- [ ] Read `.agents/rules/api-testing.md` for test conventions
- [ ] Read existing `BRS_API/Program.cs` to confirm current bare-scaffold state
- [ ] Verify `BRS_API.Tests` project exists and has correct package references
- [ ] Confirm SQL Server instance name and BadgeRelease database accessibility
- [ ] Confirm `Jwt:SecretKey` storage strategy (user-secrets for dev, env var for prod)
- [ ] Confirm Identity table prefix / schema to avoid `webpages_*` collisions
- [ ] Review implementation plan and get user approval

## Execution

### Project Setup
- [ ] Update `BRS_API.csproj` `<TargetFramework>` to `net10.0`
- [ ] Add NuGet packages to `BRS_API`: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.AspNetCore.Authentication.JwtBearer`
- [ ] Add NuGet packages to `BRS_API.Tests`: `Moq`, `Moq.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.InMemory`
- [ ] Initialize `dotnet user-secrets` for `BRS_API` and set `Jwt:SecretKey`

### Common Infrastructure
- [ ] Create `Common/Result.cs` — `Result<T>` class + `ResultErrorType` enum

### Middleware
- [ ] Create `Middleware/GlobalExceptionHandler.cs` — `IExceptionHandler` implementation with logging + RFC 7807 response

### Models & Entities
- [ ] Create `Models/ApplicationUser.cs` — extends `IdentityUser` with `LegacyUserId`, `DisplayName`, `Department`
- [ ] Create `Models/RefreshToken.cs` — entity with `Id`, `Token`, `UserId`, `ExpiresAt`, `CreatedAt`, `IsRevoked`, nav to `ApplicationUser`

### Database / EF Core
- [ ] Create `Data/BrsIdentityDbContext.cs` — extends `IdentityDbContext<ApplicationUser>`, adds `DbSet<RefreshToken>`
- [ ] Update `appsettings.json` — add `ConnectionStrings:DefaultConnection` and `Jwt` section
- [ ] Run `dotnet ef migrations add InitialIdentitySchema --project BRS_API`
- [ ] Review generated migration — confirm no `webpages_*` table operations
- [ ] Run `dotnet ef database update --project BRS_API`

### Auth Feature — DTOs
- [ ] Create `Features/Auth/Dtos/LoginRequestDto.cs` — `record LoginRequestDto(string Username, string Password)` with `[Required]`
- [ ] Create `Features/Auth/Dtos/AuthTokenDto.cs` — `record AuthTokenDto(string AccessToken, DateTime ExpiresAt)`
- [ ] Create `Features/Auth/Dtos/UserInfoDto.cs` — `record UserInfoDto(string UserId, string Email, string DisplayName, int? LegacyUserId, IEnumerable<string> Roles)`

### Auth Feature — Services
- [ ] Create `Features/Auth/TokenService.cs` — `ITokenService` interface + implementation (HS256 JWT with `sub`, `email`, `name`, `legacy_user_id`, `roles[]` claims; random refresh token)
- [ ] Create `Features/Auth/AuthService.cs` — `IAuthService` interface + implementation (`LoginAsync`, `RefreshAsync`, `LogoutAsync` using `UserManager`, `SignInManager`, `ITokenService`, `BrsIdentityDbContext`)

### Auth Feature — Controller
- [ ] Create `Features/Auth/AuthController.cs` — `[ApiController][Route("api/auth")]`, 4 endpoints (`POST login`, `POST refresh`, `POST logout`, `GET me [Authorize]`), refresh cookie with `HttpOnly/Secure/SameSite=Strict/Path=/api/auth`, `Result<T>` → HTTP status mapping

### Program.cs Wiring
- [ ] Rewrite `Program.cs` — register `AddControllers`, `AddDbContext`, `AddIdentity`, `AddAuthentication().AddJwtBearer`, `AddAuthorization`, `AddCors("SpaPolicy")`, `AddExceptionHandler<GlobalExceptionHandler>`, `AddProblemDetails`, `ITokenService`, `IAuthService`
- [ ] Set middleware pipeline order: `UseExceptionHandler` → `UseHttpsRedirection` → `UseCors` → `UseAuthentication` → `UseAuthorization` → `MapControllers`

## Verification

- [ ] Write xUnit tests — `TokenServiceTests` (3 tests: claims content, roles included, refresh token format)
- [ ] Write xUnit tests — `AuthServiceTests` (8 tests: valid login, wrong password, locked account, unknown user, valid refresh, expired refresh, revoked refresh, logout revokes)
- [ ] Write xUnit tests — `AuthControllerTests` (8 tests: 200 login, 401 login, 400 bad model, 200 refresh, 401 refresh missing cookie, 204 logout, 200 me, 401 me unauthenticated)
- [ ] Verify project builds with 0 errors and 0 warnings: `dotnet build BRS_API`
- [ ] Verify all 19 tests pass: `dotnet test BRS_API.Tests`
- [ ] Manual: `POST /api/auth/login` returns 200 with access token + `Set-Cookie` refresh token (HttpOnly, Secure)
- [ ] Manual: `GET /api/auth/me` with Bearer token returns 200 with user claims
- [ ] Manual: `GET /api/auth/me` without token returns 401
- [ ] Manual: verify `AspNetUsers`, `AspNetRoles`, `RefreshTokens` tables created in BadgeRelease DB
- [ ] Manual: verify `webpages_Membership` and other legacy tables are untouched
- [ ] Manual: force unhandled exception — confirm 500 ProblemDetails response with no stack trace
