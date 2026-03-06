---
trigger: model_decision
description: React / UX code styles,standards and file structure for BRS_UX
---

# Project
Greenfield React/Shadcn/TailwindCss SPA replacing the ../IDS/CompanyBadgeStore views(currently .NET Framework WebForms + jQuery)

## Tech Stack
- React 19.2.0 + TypeScript (strict mode)
- Vite 7.3.1 + `@tailwindcss/vite` (no tailwind.config.ts — config is in index.css via `@theme inline`)
- TailwindCSS 4.2.1, shadcn/ui (New York style, Slate theme, oklch color space)
- React Router 7.13.1
- Vitest + React Testing Library (colocated tests)
- lucide-react for icons
- sonner for toast notifications

## Code Style
- OAuth2 authentication with refresh token held in cookie
- Access token in memory, refresh token in HTTP-only cookie — SameSite=Strict protects against CSRF
- Use the shadcn component library
- There should be no page folder, all pages are just components, some are aggregate components and some aren't

## Patterns: Feature folders (auth/, shared/) with colocated components, API modules, and tests.

- Auth state: `AuthContext.tsx` provides `useAuth()` hook. Access token in memory only. Refresh token in HTTP-only cookie (managed by the browser, not accessible to JS). Auto-refresh scheduled before token expiry. Auth API calls use `credentials: 'include'` to send the cookie.
- API client: `shared/api/apiClient.ts` — centralized `apiFetch<T>()` with automatic JWT injection, 401 handling, and silent token refresh.
- Routing: `App.tsx` defines all routes. `ProtectedRoute` component guards by role. Roles: Admin, Production, Customer, Branch, User.
- UI components: shadcn/ui library (New York style, slate theme). Components live in `src/components/ui/`.
- Path alias: `@/` maps to `./src/` in imports.


## Linting & Formatting

- **ESLint**: `eslint.config.js` — enforces React, TypeScript, and import rules
- **Prettier**: formats all `.ts`/`.tsx`/`.css` files; integrated with ESLint via `eslint-config-prettier`
- Run lint: `npm run lint`
- Run format: `npm run format`
- Fix lint errors before committing; do not suppress rules with `eslint-disable` comments unless absolutely necessary and always include a reason comment
- Key rules enforced:
  - `react-hooks/rules-of-hooks` — hooks only at top level, only in React functions
  - `react-hooks/exhaustive-deps` — all effect dependencies must be declared
  - `@typescript-eslint/no-explicit-any` — no `any`; use `unknown` or a typed alternative
  - `@typescript-eslint/no-unused-vars` — no dead variables or imports
  - `import/order` — group imports: external → internal (`@/`) → relative

## Structure
```
BadgeReleaseStore_UI/                    (React + Tailwind)
└── src/
    ├── customers/
    │   ├── CustomerList.tsx
    │   ├── CustomerDetail.tsx
    │   ├── CustomerForm.tsx
    │   └── customers.api.ts
    ├── badges/
    │   ├── BadgeList.tsx
    │   ├── BadgeDetail.tsx
    │   └── badges.api.ts
    ├── orders/
    │   ├── OrderList.tsx
    │   ├── OrderForm.tsx
    │   └── orders.api.ts
    ├── auth/
    │   ├── LoginForm.tsx
    │   └── auth.api.ts
    └── shared/
        ├── components/
        │   ├── Button.tsx
        │   ├── Input.tsx
        │   └── ErrorMessage.tsx
        └── api/
            └── apiClient.ts
```