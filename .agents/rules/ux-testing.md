---
trigger: model_decision
description: creating or editing a unit test for the React or Typescript files
---

# Testing
- Testing will use Vitest + React Testing Library for frontend
- Unit test should only test the rendering features that change with different prop values or side effects.
- Do not test the simple rendering of HTML that will never change.
- Colocate test files with the component they test (e.g. `SiteNav.test.tsx` next to `SiteNav.tsx`)
- Never write tests for a component in a parent component's test file
- Do not test trivial rendering that always occurs — only test conditional behavior, branching logic, and prop-driven output
- When a module exports named consts for labels, routes, or other string values, import and use them in tests instead of duplicating the literals as magic strings
- Do not test module internals (e.g. `new Date().getFullYear()`); use `vi.mock` to replace imported utility functions with fixed values so tests are deterministic and decoupled from implementation details
- Do not duplicate the same input and rendering tests