---
trigger: model_decision
description: API code styles and standards
---

# Project: BRS_Razor
Greenfield .NET 9 Razor page application replacing the ../IDS/CompanyBadgeStore (currently .NET Framework WebForms + jQuery)

## Code Style
- All API code should be put in the BRS_API folder
- .NET Core 10 is the target runtime
- Entity Framework Core is used for data access.
- The API is RESTful (not GraphQL)
- Re-use as much code from the ../IDS/CompanyBadgeStore/ folder as possible.
- JWT tokens secure the API — sent via Authorization: Bearer header with CORS enabled.  Follow the OAuth2 specification with refresh token sent as a cookie.
- Reuse as much laegacy code as possible, and keep naming convention where possible.  If the files need to be updated keep them in the same project structure and just up date the files. Legacy code can be moved over to the new folder
- Use EF migrations to change database structure

## Pattern: Controllers → Services → EF Core DbContext → SQL Server
- Result pattern (`Common/Result.cs`): Services return `Result<T>` instead of throwing exceptions for expected errors. Error types: Validation, NotFound, Unauthorized, Conflict. Controllers map these to HTTP status codes.
- JWT authentication: Access tokens include claims for roles, legacy user ID, and profile info. Sent via `Authorization: Bearer` header. Refresh tokens are issued in an HTTP-only, Secure, SameSite=Strict cookie scoped to `/api/auth`. Configured in `appsettings.json` under `Jwt` section.
- Global exception handler (`Middleware/GlobalExceptionHandler.cs`): Catches unexpected failures.
- Database: Single `BrsIdentityDbContext` extending `IdentityDbContext`. Maps to existing BadgeRelease database. Legacy SimpleMembership tables coexist with new ASP.NET Core Identity tables.