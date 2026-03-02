# Task List Template

This is the structural template for migration task checklists. Adapt sections as needed.

---

```markdown
# Migrate {Feature} to .NET 9 MVC API (BRS_API) / React SPA (BRS_UX)

## Planning
- [ ] Research legacy {Controller1} ({list of actions/features})
- [ ] Research legacy {Controller2} ({list of actions/features})
- [ ] Research models ({list of model classes})
- [ ] Research data access ({repositories, stored procedures, data contexts})
- [ ] Read api-rules.md and ux-rules.md for conventions
- [ ] Verify BRS_API / BRS_UX current state (what already exists)
- [ ] Write implementation plan
- [ ] Get user approval on plan

## Execution
- [ ] {Infrastructure tasks first — scaffolding, shared utilities, base classes}
- [ ] {Authentication/authorization infrastructure if needed}
- [ ] {EF Core entities and DbContext configuration}
- [ ] {Service interfaces and implementations}
- [ ] {Request/Response DTOs}
- [ ] {API Controllers}
- [ ] {React components if UX work included}
- [ ] {Wiring tasks — DI registration, Program.cs config, CORS, etc.}
- [ ] {Database migration scripts if needed}
- [ ] {Integration points — stored procedures, email, external services}

## Verification
- [ ] Scaffold test project (if not already present)
- [ ] Write xUnit tests for {Service1} — {N} tests
- [ ] Write xUnit tests for {Service2} — {N} tests
- [ ] Write xUnit tests for {TokenService/Infrastructure} — {N} tests
- [ ] Write React component tests (if UX work included)
- [ ] Verify project builds (0 warnings, 0 errors)
- [ ] Verify all {N} tests pass
```

## Guidelines for Task Granularity

- Each task should be a single focused unit of work
- Planning tasks = one per legacy controller/area being researched
- Execution tasks = one per file or tightly-coupled group of files
- Order execution tasks by dependency (what must exist before the next task can start)
- Verification tasks = one per test class + final build/test confirmation
- Use descriptive names that make it clear what "done" looks like
- Include counts where possible (e.g., "12 tests", "3 endpoints")
