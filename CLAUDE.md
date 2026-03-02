# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Badge Release Store (BRS) — a greenfield modernization of the legacy IDS/CompanyBadgeStore system. Replaces .NET Framework MVC + jQuery with a .NET 9 API + React 19 SPA architecture. Both new projects share a single "BadgeRelease" SQL Server database with legacy tables.

## Repository Layout

- **BRS_API/** — .NET 9 Web API (RESTful, JWT auth, EF Core 9, ASP.NET Core Identity)
- **BRS_UX/** — React 19 + TypeScript SPA (Vite, TailwindCSS, shadcn/ui, React Router 7)
- **IDS/** — Legacy codebase (.NET Framework MVC, jQuery, jqGrid, stored procedures). Reference for migration — reuse code where possible.
- **.agents/rules/** — AI development guidelines (api-rules.md, ux-rules.md, unit-test-react.md)
- **BadgeReleaseStore.slnx** — Solution file (currently only includes BRS_API)

## Build & Run Commands

### BRS_API (.NET 9)
```bash
dotnet build BRS_API              # Build
dotnet run --project BRS_API      # Run (http://localhost:5263, https://localhost:7006)
dotnet test BRS_API.Tests         # Unit tests (xUnit + Moq)
```

### BRS_UX (React + Vite)
```bash
cd BRS_UX
npm install                       # Install dependencies
npm run dev                       # Dev server (http://localhost:5173)
npm run build                     # Production build → dist/
npm run lint                      # ESLint
npm test                          # Vitest
```

Both projects run simultaneously during development. CORS is configured on BRS_API to allow the BRS_UX dev server origin.

## Architecture

### API (BRS_API)

**Pattern**: Controllers → Services → EF Core DbContext → SQL Server

- **Result pattern** (`Common/Result.cs`): Services return `Result<T>` instead of throwing exceptions for expected errors. Error types: Validation, NotFound, Unauthorized, Conflict. Controllers map these to HTTP status codes.
- **JWT authentication**: Tokens include claims for roles, legacy user ID, and profile info. Sent via `Authorization: Bearer` header (not cookies). Configured in `appsettings.json` under `Jwt` section.
- **Global exception handler** (`Middleware/GlobalExceptionHandler.cs`): Catches unexpected failures.
- **Database**: Single `BrsIdentityDbContext` extending `IdentityDbContext`. Maps to existing BadgeRelease database. Legacy SimpleMembership tables coexist with new ASP.NET Core Identity tables.

### Frontend (BRS_UX)

**Pattern**: Feature folders (auth/, shared/) with colocated components, API modules, and tests.

- **Auth state**: `AuthContext.tsx` provides `useAuth()` hook. Access token in memory, refresh token in localStorage. Auto-refresh scheduled before token expiry.
- **API client**: `shared/api/apiClient.ts` — centralized `apiFetch<T>()` with automatic JWT injection, 401 handling, and silent token refresh.
- **Routing**: `App.tsx` defines all routes. `ProtectedRoute` component guards by role. Roles: Admin, Production, Customer, Branch, User.
- **UI components**: shadcn/ui library (New York style, slate theme). Components live in `src/components/ui/`.
- **Path alias**: `@/` maps to `./src/` in imports.

## Development Rules (from .agents/rules/)

### API Rules
- All API code goes in the BRS_API folder
- Reuse as much code from IDS/CompanyBadgeStore as possible
- Controllers own request→entity and entity→response mapping
- Use the Result pattern for expected errors (see `Common/Result.cs`)
- xUnit + Moq + Moq.EntityFrameworkCore for unit tests

### UX Rules
- JWT stored in localStorage, sent via headers — CSRF is not a threat surface
- Use shadcn component library with TailwindCSS
- No "pages" folder — all pages are just components (some aggregate, some not)
- Tests sit next to their components in the same folder
- Vitest + React Testing Library for testing

### React Testing
- Only test rendering features that change with different prop values or side effects
- Do not test simple rendering of static HTML that never changes

## Legacy Reference (IDS/CompanyBadgeStore)

The legacy app uses MVC controllers with AJAX JSON endpoints, jQuery + jqGrid, and stored procedures. See `IDS/CompanyBadgeStore/Ids.BadgeRelease.Site/PAGE_MAP.md` for a complete route/controller map. Key controllers: Home, Admin, User, Customer, Order, Program, Production, Report.

Database migrations for the legacy system use the BadgeStoreDbVersion WPF tool with ScriptList.xml.
