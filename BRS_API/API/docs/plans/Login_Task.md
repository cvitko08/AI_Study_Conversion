# Migrate Login & User Views to .NET 9 MVC API (BRS_API)

## Planning
- [x] Research legacy HomeController (login, forgot/reset password, change username, partner token)
- [x] Research legacy UserController (dashboard, orders, programs, preferences)
- [x] Research legacy AccountController (current user, log off, save profile)
- [x] Research models (LoginModel, AccountModels, ChangeUserNameModel, ResetPasswordModel, UserAccountModel)
- [x] Research data access (UserRepository, BaseUserCreationController)
- [x] Read api-rules.md and ux-rules.md for conventions
- [x] Verify BRS_API / BRS_UX state (both empty greenfield)
- [x] Write implementation plan
- [x] Get user approval on plan

## Execution
- [x] Scaffold BRS_API .NET 9 Web API project
- [x] Create JWT authentication infrastructure (JwtSettings, IJwtTokenService, JwtTokenService)
- [x] Create Auth API controller (login, logout, forgot-password, reset-password, partner-login, username-available)
- [x] Create User API controller (profile, preferences, availability, dashboard, orders, programs, auto-login-token)
- [x] Account controller actions merged into Auth + Users controllers per implementation plan
- [x] Create request/response DTOs (AuthDtos, UserDtos)
- [x] Create service interfaces and implementations (IAuthService/AuthService, IUserService/UserService)
- [x] Create Result pattern infrastructure (Common/Result.cs)
- [x] Configure CORS, global exception handler (Program.cs, GlobalExceptionHandler.cs)
- [x] Add EF Core entities (ProgramEntity, ProgramUserEntity, UserAccountPreferenceEntity, OrderGridRow)
- [x] Wire GetPrograms to ProgramUser/Program tables via EF Core
- [x] Wire GetOrders to User_OrderGrid stored procedure via EF Core
- [x] Wire SavePreference to UserAccountPreferences table via EF Core
- [x] Implement email sending for ForgotPassword (IEmailService/EmailService — stub logs, replace with SMTP/SendGrid)
- [x] Fix ResetPassword to accept UserName in request instead of iterating all users
- [x] Create identity migration script (migrate-identity.sql)

## Verification
- [x] Scaffold BRS_API.Tests xUnit project with Moq
- [x] Write xUnit tests for Auth endpoints (login success/fail/inactive, forgot-password, reset-password, partner-login, username-available) — 12 tests
- [x] Write xUnit tests for User endpoints (profile CRUD, availability checks, dashboard, preferences, programs, auto-login-token) — 17 tests
- [x] Write xUnit tests for JwtTokenService (token generation, claims, expiration) — 3 tests
- [x] Verify project builds (0 warnings, 0 errors)
- [x] Verify all 32 tests pass
