# Migrate Login & User Views to .NET 9 MVC API

Replacing the server-rendered Login (HomeController), User (UserController), and Account (AccountController) flows from the legacy **Ids.BadgeRelease.Site** (.NET Framework MVC + WebForms/jQuery) with a new **BRS_API** .NET 9 Web API project. The React SPA (BRS_UX) will consume these endpoints using JWT Bearer auth.

## User Review Required

> [!IMPORTANT]
> **JWT Secret & Token Configuration** — Uses `JwtSettings` in `appsettings.json`. You will need to provide values for `SecretKey`, `Issuer`, `Audience`, and `ExpirationMinutes` before deployment.

> [!NOTE]
> **Single Database Confirmed** — All three legacy data contexts (`BrDataDataContext`, `UsersContext`, `BadgeReleaseDataContext`) point to the same `BadgeRelease` database via the `BRSqlServer` connection string. The new API will use **a single EF Core `DbContext`** targeting this same database.

> [!NOTE]
> **ASP.NET Core Identity Migration** — Per your direction, we assume all users have been migrated off the legacy plaintext password system to SimpleMembership. The new API will use **ASP.NET Core Identity** to replace SimpleMembership (`webpages_Membership`, `webpages_UsersInRoles`, `webpages_Roles` tables). A one-time data migration script will map existing SimpleMembership records into ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`).

> [!NOTE]
> **`/me` Route Convention** — The `/api/users/me` routes are a standard REST convention for "the currently authenticated user" (used by GitHub, Microsoft Graph, Spotify, etc.). The API resolves the user ID from the JWT claims, so the client never needs to know or send its own numeric ID. This is **not** from the existing API — it's a best practice for the new contract.

---

## Legacy → API Endpoint Mapping

### Authentication (from HomeController + AccountController)

| Legacy Action | New API Endpoint | Verb | Description |
|---|---|---|---|
| `Home/Index` POST | `POST /api/auth/login` | POST | Authenticate via ASP.NET Core Identity, return JWT + roles |
| `Account/LogOff` | `POST /api/auth/logout` | POST | Client clears JWT (no server-side session) |
| `Home/ForgotPassword` POST | `POST /api/auth/forgot-password` | POST | Send password reset email |
| `Home/ResetPassword` POST | `POST /api/auth/reset-password` | POST | Reset password via token |
| `Home/IsUserNameAvailable` | `GET /api/auth/username-available?userName=` | GET | Check username availability |
| `Home/Index` GET (partner) | `POST /api/auth/partner-login` | POST | Partner token login → JWT |

### User Profile (from AccountController + HomeController)

| Legacy Action | New API Endpoint | Verb | Description |
|---|---|---|---|
| `Account/CurrentUserName` | `GET /api/users/me` | GET | Current user profile from JWT |
| `Account/SaveProfile` | `PUT /api/users/me` | PUT | Update profile (name, email, password) |
| `Home/ChangeUserName` | `PUT /api/users/me/username` | PUT | Change username |

### User Dashboard (from UserController)

| Legacy Action | New API Endpoint | Verb | Description |
|---|---|---|---|
| `User/Index` | `GET /api/users/me/dashboard` | GET | Dashboard (permissions flags) |
| `User/ProgramList` | `GET /api/users/me/programs` | GET | User's program list |
| `User/OrdersForGrid` | `GET /api/users/me/orders` | GET | Orders (query: startDate, endDate, statusFilter) |
| `User/RangeNameList` | `GET /api/users/me/orders/names` | GET | Name list for date range |
| `User/DownloadRangeNameList` | `GET /api/users/me/orders/names/export` | GET | Excel download |
| `User/EmailAvailable` | `GET /api/users/availability/email` | GET | Check email availability |
| `User/UserNameAvailable` | `GET /api/users/availability/username` | GET | Check username availability |
| `User/EmailAndUserNameAvailable` | `GET /api/users/availability` | GET | Check both at once |
| `User/SavePreference` | `PUT /api/users/me/preferences` | PUT | Save user preferences |
| `User/GenerateAutoLoginToken` | `POST /api/users/{id}/auto-login-token` | POST | Generate partner token (Admin/Customer only) |

---

## Proposed Changes

### Solution & Project Scaffolding

#### [NEW] [BadgeReleaseStore.sln](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BadgeReleaseStore.sln)

Containing solution file with `BRS_API`, `BRS_API.Tests`, and references to existing framework projects.

#### [NEW] [BRS_API.csproj](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/BRS_API.csproj)

.NET 9 Web API project with:
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (ASP.NET Core Identity)
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Swashbuckle.AspNetCore` (OpenAPI/Swagger)
- References to `IDS.BadgeRelease.Core` and `IDS.BadgeRelease.DataAccess`

---

### ASP.NET Core Identity + EF Core

#### [NEW] [BrsIdentityDbContext.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Data/BrsIdentityDbContext.cs)

Extends `IdentityDbContext<BrsUser, IdentityRole, string>`. Configures ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, etc.) alongside application entities needed for auth/user flows (`UserAccounts`, `UserAccountPreferences`, `ConfigItems`, `ProgramUsers`). Single `DbContext` targeting the `BadgeRelease` database.

#### [NEW] [BrsUser.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Data/BrsUser.cs)

Extends `IdentityUser`. Adds application-specific properties mapped from the legacy `UserAccount` table: `FirstName`, `LastName`, `CustomerId`, `Active`, `PartnerToken`, `SkinId`, permission flags (`CanEditProfile`, `CanSubmitOrders`, etc.).

---

### JWT Infrastructure

#### [NEW] [JwtSettings.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Configuration/JwtSettings.cs)

POCO bound to `appsettings.json:Jwt`: `SecretKey`, `Issuer`, `Audience`, `ExpirationMinutes`.

> [!NOTE]
> This is standard for .NET Core JWT auth — ASP.NET Core Identity handles user/password management, while JWT handles stateless token-based auth for the SPA. Identity provides `UserManager<T>` and `SignInManager<T>`; the JWT layer generates tokens after Identity validates credentials.

#### [NEW] [IJwtTokenService.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Services/IJwtTokenService.cs) / [JwtTokenService.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Services/JwtTokenService.cs)

Generates `JwtSecurityToken` with claims (`userId`, `userName`, `roles`), signs with HMAC-SHA256.

---

### Result Pattern

#### [NEW] [Result.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Common/Result.cs)

`Result<T>` / `Result` with `Success()`, `Failure(error, ErrorType)`. `ErrorType` enum: `Validation`, `NotFound`, `Unauthorized`, `Conflict`, `InternalError`. Extension `ToActionResult()` maps errors → HTTP status codes.

---

### Request / Response DTOs (with Data Annotations Validation)

All request DTOs use `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Compare]`, etc. The `[ApiController]` attribute **automatically returns 400 Bad Request** with a `ValidationProblemDetails` body when model state is invalid — no manual `ModelState.IsValid` checks needed.

#### [NEW] [AuthDtos.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Dtos/AuthDtos.cs)

```csharp
public record LoginRequest {
    [Required, StringLength(255, MinimumLength = 3)] public string UserName { get; init; }
    [Required] public string Password { get; init; }
    public bool RememberMe { get; init; }
}

public record LoginResponse(string Token, string UserName, string[] Roles, string RedirectHint);
public record ForgotPasswordRequest { [Required, EmailAddress] public string EmailAddress { get; init; } }

public record ResetPasswordRequest {
    [Required] public string Token { get; init; }
    [Required, StringLength(100, MinimumLength = 5)] public string NewPassword { get; init; }
    [Required, Compare(nameof(NewPassword))] public string ConfirmNewPassword { get; init; }
}

public record PartnerLoginRequest {
    [Required] public int UserId { get; init; }
    [Required] public string PartnerToken { get; init; }
}

public record UsernameAvailableResponse(bool IsAvailable, string? Suggestion);
```

#### [NEW] [UserDtos.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Dtos/UserDtos.cs)

```csharp
public record UserProfileResponse(int Id, string UserName, string FirstName, string LastName,
    string Email, string[] Roles, UserPermissions Permissions);

public record UserPermissions(bool CanEditAddresses, bool CanEditProfile, bool CanGenerateReports,
    bool CanReorderInventory, bool CanSubmitOrders, bool CanViewInventoryActivity, bool CanViewOrderSummary);

public record UpdateProfileRequest {
    [Required, StringLength(255, MinimumLength = 3)] public string UserName { get; init; }
    [EmailAddress, StringLength(255)] public string? Email { get; init; }
    [Required, StringLength(25, MinimumLength = 3)] public string FirstName { get; init; }
    [Required, StringLength(25, MinimumLength = 3)] public string LastName { get; init; }
    [StringLength(100, MinimumLength = 5)] public string? Password { get; init; }
}

public record ChangeUsernameRequest {
    [Required, StringLength(25, MinimumLength = 3)]
    [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed.")]
    public string NewUserName { get; init; }
}

public record SavePreferenceRequest { public string ProgramSort { get; init; } }
public record DashboardResponse(UserPermissions Permissions);
```

---

### Service Interfaces & Implementations

#### [NEW] [IAuthService.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Services/IAuthService.cs) / [AuthService.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Services/AuthService.cs)

Uses `UserManager<BrsUser>` and `SignInManager<BrsUser>` from ASP.NET Core Identity for credential validation. No legacy SimpleMembership fallback. Generates JWT on successful login.

```csharp
Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request);
Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
Task<Result<LoginResponse>> PartnerLoginAsync(PartnerLoginRequest request);
Task<Result<UsernameAvailableResponse>> CheckUsernameAsync(string userName);
```

#### [NEW] [IUserService.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Services/IUserService.cs) / [UserService.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Services/UserService.cs)

Wraps `UserManager<BrsUser>`, EF Core queries, and legacy `UserRepository` methods with Result pattern.

```csharp
Task<Result<UserProfileResponse>> GetProfileAsync(int userId);
Task<Result> UpdateProfileAsync(int userId, UpdateProfileRequest request);
Task<Result> ChangeUsernameAsync(int userId, ChangeUsernameRequest request);
Task<Result<DashboardResponse>> GetDashboardAsync(int userId);
Task<Result<List<ProgramListItem>>> GetProgramsAsync(int userId);
Task<Result<object>> GetOrdersAsync(int userId, DateTime start, DateTime end, int statusFilter);
Task<Result> SavePreferenceAsync(int userId, SavePreferenceRequest request);
Task<Result<bool>> CheckEmailAvailableAsync(int? userId, string email);
Task<Result<bool>> CheckUsernameAvailableAsync(int? userId, string userName);
Task<Result<string>> GenerateAutoLoginTokenAsync(int userId);
```

---

### API Controllers

#### [NEW] [AuthController.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Controllers/AuthController.cs)

```
[ApiController, Route("api/auth")]
POST /login              → IAuthService.LoginAsync
POST /logout             → 200 OK (client clears JWT)
POST /forgot-password    → IAuthService.ForgotPasswordAsync
POST /reset-password     → IAuthService.ResetPasswordAsync
POST /partner-login      → IAuthService.PartnerLoginAsync
GET  /username-available → IAuthService.CheckUsernameAsync
```

#### [NEW] [UsersController.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Controllers/UsersController.cs)

```
[ApiController, Route("api/users"), Authorize]
GET  /me                    → GetProfile (userId from JWT claims)
PUT  /me                    → UpdateProfile
PUT  /me/username           → ChangeUsername
GET  /me/dashboard          → GetDashboard
GET  /me/programs           → GetPrograms
GET  /me/orders             → GetOrders (query params)
GET  /me/orders/names       → GetRangeNameList
GET  /me/orders/names/export → DownloadRangeNameList (FileResult)
PUT  /me/preferences        → SavePreference
GET  /availability/email    → CheckEmailAvailable
GET  /availability/username → CheckUsernameAvailable
GET  /availability          → CheckBothAvailable
POST /{id}/auto-login-token → GenerateAutoLoginToken [Authorize(Roles="Admin,Customer")]
```

---

### Program Configuration

#### [NEW] [Program.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Program.cs)

.NET 9 minimal hosting:
- ASP.NET Core Identity with `BrsIdentityDbContext`
- JWT Bearer authentication via `JwtSettings`
- CORS policy for the React SPA origin
- DI: `IAuthService`, `IUserService`, `IJwtTokenService`
- Global exception handler middleware → `ProblemDetails` JSON
- Swagger/OpenAPI

#### [NEW] [GlobalExceptionHandler.cs](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Middleware/GlobalExceptionHandler.cs)

Catches unhandled exceptions, returns standardized `ProblemDetails`.

---

### Identity Migration Script

#### [NEW] [migrate-identity.sql](file:///c:/Users/Chris%20Vitko/Projects/AIStudy/IDS_Temp_PR2/BRS_API/Migrations/migrate-identity.sql)

One-time SQL migration to:
1. Create ASP.NET Core Identity tables if not present
2. Copy `UserAccounts` → `AspNetUsers` (mapping `Id`, `UserName`, `Email`, `FirstName`, `LastName`, etc.)
3. Copy `webpages_Roles` → `AspNetRoles`
4. Copy `webpages_UsersInRoles` → `AspNetUserRoles`
5. Migrate password hashes from `webpages_Membership` to ASP.NET Core Identity's hashed format (may require a custom `IPasswordHasher<BrsUser>` if legacy hashes can't be converted directly)

---

## Verification Plan

### Automated Tests

**xUnit + Moq** per api-rules.md. New project: `BRS_API.Tests`.

| Test Class | Coverage |
|---|---|
| `AuthServiceTests` | Login (success, bad creds, inactive, admin-only lockout), ForgotPassword, ResetPassword, PartnerLogin, CheckUsername |
| `UserServiceTests` | GetProfile, UpdateProfile (valid + duplicate username/email), ChangeUsername, GetDashboard, GetPrograms, GetOrders, SavePreference |
| `JwtTokenServiceTests` | Token generation, claims, expiration |
| `AuthControllerTests` | HTTP 200/400/401 per endpoint, validation rejection (400) |
| `UsersControllerTests` | HTTP 200/400/401/404 per endpoint |

```powershell
dotnet test BRS_API.Tests --verbosity normal
```

### Manual Verification

Swagger UI: run `dotnet run` in `BRS_API`, open `/swagger`, test login → copy JWT → authorize → exercise user endpoints.
