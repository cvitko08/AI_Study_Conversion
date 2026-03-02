# Implementation Plan Template

This is the structural template for migration implementation plans. Adapt sections as needed.

---

```markdown
# Migrate {Feature} to .NET 9 MVC API (BRS_API) / React SPA (BRS_UX)

{One paragraph summary: what legacy controllers/views are being replaced, what the new architecture looks like, and how the React SPA will consume it.}

## User Review Required

> [!IMPORTANT]
> **{Config/Decision Title}** — {Description of something the user must decide or provide before implementation can proceed.}

> [!NOTE]
> **{Architectural Note Title}** — {Description of an architectural assumption or decision that the user should be aware of. Include rationale.}

{Add as many admonitions as needed. Common topics: database changes, auth requirements, third-party integrations, breaking changes, deployment concerns.}

---

## Legacy → API Endpoint Mapping

### {Category Name} (from {LegacyController})

| Legacy Action | New API Endpoint | Verb | Description |
|---|---|---|---|
| `{Controller}/{Action}` | `{VERB} /api/{resource}/{path}` | {VERB} | {What it does} |

{Repeat table sections for each logical grouping of endpoints.}

---

## Proposed Changes

### {Section Name} (e.g., "EF Core Entities", "JWT Infrastructure", "DTOs")

#### [{NEW|MODIFIED|EXISTING}] [{FileName}]({relative-file-path})

{Description of what this file does and why it's needed.}

```csharp
// Include code snippets for:
// - DTO record definitions with data annotations
// - Service interface method signatures
// - Controller route maps (pseudo-code showing route → service method)
// - Entity class definitions
// - DbContext configuration
```

{Repeat for each file in this section.}

---

{Repeat ### sections for each logical grouping:
- Solution & Project Scaffolding
- Database / EF Core
- Authentication Infrastructure
- Request / Response DTOs
- Service Interfaces & Implementations
- API Controllers
- React Components (if UX work included)
- Program Configuration / DI
- Migration Scripts
}

---

## Verification Plan

### Automated Tests

**{Test framework}** per {rules file reference}.

| Test Class | Coverage |
|---|---|
| `{ServiceTests}` | {List of scenarios covered} |
| `{ControllerTests}` | {List of HTTP status code scenarios} |

```powershell
{Command to run tests}
```

### Manual Verification

{Steps for manual testing — e.g., Swagger UI, browser testing, database verification.}
```