---
name: plan-task
description: Research a legacy feature area and generate a migration implementation plan and task checklist. Use when starting a new migration task from IDS/CompanyBadgeStore to BRS_API + BRS_UX.
argument-hint: [feature-name] [description]
disable-model-invocation: true
allowed-tools: Read, Grep, Glob, Bash(ls *), Bash(find *)
---

# Plan & Task Generator for BRS Migration

You are creating a migration implementation plan and task checklist for the **$0** feature area.

Additional context from the user: $ARGUMENTS

## What You Will Produce

Two markdown files saved to the appropriate `docs/plans/` folder:

1. **`{Feature}_Implementation_Plan.md`** — A detailed implementation plan document
2. **`{Feature}_Task.md`** — A checkbox task list for tracking execution

Use the templates in [implementation-plan-template.md](implementation-plan-template.md) and [task-template.md](task-template.md) as your structural guide. Adapt sections as needed for the specific feature.

## Research Phase

Before writing anything, thoroughly research the legacy codebase and the current state of BRS_API / BRS_UX:

### 1. Legacy Code Research
- Search `IDS/CompanyBadgeStore/` for all controllers, views, models, and data access related to this feature
- Read the legacy `PAGE_MAP.md` at `IDS/CompanyBadgeStore/Ids.BadgeRelease.Site/PAGE_MAP.md` for route mappings
- Identify all AJAX endpoints, stored procedures, and database tables involved
- Note any business logic, validation rules, and authorization requirements

### 2. Existing BRS State
- Check what already exists in `BRS_API/` (controllers, services, DTOs, entities)
- Check what already exists in `BRS_UX/src/` (components, API modules, routes)
- Identify what can be reused vs. what needs to be created

### 3. Rules & Conventions
- Read `.agents/rules/api-rules.md` for API conventions
- Read `.agents/rules/ux-rules.md` for frontend conventions
- Read `.agents/rules/unit-test-react.md` for React testing conventions
- Review `CLAUDE.md` for project-wide architecture decisions
- Review existing implementation plans in `BRS_API/docs/plans/` for style reference

## Writing Phase

### Implementation Plan (`{Feature}_Implementation Plan.md`)

Write the plan following the template structure. Key sections:

1. **Title & Summary** — One-paragraph description of what is being migrated
2. **User Review Required** — Important callouts using GitHub-style admonitions (`> [!IMPORTANT]`, `> [!NOTE]`) for:
   - Configuration decisions the user needs to make
   - Architectural assumptions that need confirmation
   - Breaking changes or migration concerns
3. **Legacy to API Endpoint Mapping** — Table mapping every legacy action to a new REST endpoint with verb and description
4. **Proposed Changes** — For each new or modified file:
   - File path as a heading with `[NEW]`, `[MODIFIED]`, or `[EXISTING]` tag
   - Description of what the file does
   - Code snippets for DTOs, service interfaces, and controller route maps
5. **Verification Plan** — Test matrix (test class + coverage description) and manual verification steps

### Task List (`{Feature}_Task.md`)

Write the task list following the template structure. Three phases:

1. **Planning** — Research tasks (reading legacy code, rules, existing state)
2. **Execution** — Implementation tasks in dependency order (scaffold, infrastructure, controllers, services, DTOs, wiring, etc.)
3. **Verification** — Test writing, build verification, test pass confirmation

All items start unchecked (`- [ ]`).

## Output Location

- If the feature is primarily API work: save to `BRS_API/docs/plans/`
- If the feature is primarily UX work: save to `BRS_UX/docs/plans/`
- If both: save to `BRS_API/docs/plans/` (API is the primary deliverable)

Create the `docs/plans/` directory if it doesn't exist.

## Important Guidelines

- Be specific — reference actual file paths, table names, stored procedures, and controller actions from the legacy code
- Include code snippets for DTOs and service interfaces so the plan is actionable
- Map every legacy endpoint — don't skip obscure or rarely-used actions
- Note any legacy behavior that should NOT be carried forward (e.g., security anti-patterns)
- Keep the task list granular enough that each item is roughly one focused coding session
- Order execution tasks by dependency (infrastructure first, then services, then controllers, then wiring)
