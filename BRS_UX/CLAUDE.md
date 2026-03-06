## Project context
Code Standards and Structure: @/.agents/rules/ux-standards.md
Testing Standards: @/.agents/rules/ux-testing.md

## Build & Run Commands
```bash
cd BRS_UX
npm install                       # Install dependencies
npm run dev                       # Dev server (http://localhost:5173)
npm run build                     # Production build → dist/
npm run lint                      # ESLint (exit 0 required before commit)
npm run format                    # Prettier
npm test                          # Vitest (all tests must pass)
```

## Tech Stack
- React 19 + TypeScript (strict mode)
- Vite 6 + `@tailwindcss/vite` — no `tailwind.config.ts`; config lives in `src/index.css` via `@theme inline`
- TailwindCSS 4, shadcn/ui (New York style, Slate theme, oklch)
- React Router 7
- Vitest + React Testing Library — tests colocated with components

## Project Structure
```
src/
├── auth/
│   ├── AuthContext.tsx        # AuthProvider + useAuth() hook
│   └── LoginForm.tsx          # Placeholder login page
├── shared/
│   └── components/
│       ├── AppShell.tsx       # Root layout wrapper
│       ├── SiteHeader.tsx     # Dark branded header bar
│       ├── SiteNav.tsx        # Role-based nav / unauthenticated banner
│       ├── SiteFooter.tsx     # Copyright footer
│       ├── buildNavItems.ts   # Pure function — role → NavItem[]
│       └── AppShell.test.tsx  # 20 colocated tests
├── index.css                  # @theme inline design tokens + body resets
├── main.tsx
└── App.tsx                    # BrowserRouter → AuthProvider → AppShell → Routes
```

## Design Tokens (src/index.css)
| Token | Value | Tailwind utility |
|---|---|---|
| `--color-brs-header` | `#373737` | `bg-brs-header` |
| `--color-brs-header-login` | `#6b6969` | `bg-brs-header-login` |
| `--color-brs-background` | `#ebebeb` | `bg-brs-background` |
| `--color-brs-heading` | `#b22222` | `text-brs-heading` |

## Auth
- `AuthContext.tsx` provides `useAuth()` — returns `{ isAuthenticated, roles, user, login, logout }`
- `user` shape: `{ firstName: string, canEditProfile: boolean }`
- Roles: `Admin`, `Production`, `Customer`, `Branch`, `User`
- Access token held in memory; refresh token in HTTP-only cookie (future: wired to BRS_API JWT)

## Known Gotchas
- `npm create vite` cancels on a non-empty directory — scaffold files manually if needed
- `vite.config.ts` requires `/// <reference types="vitest" />` at the top to type-check the `test:` block
- `AuthContext.tsx` triggers a react-refresh ESLint warning (exports both a component and a hook) — this is expected and lint still exits 0
- No `tailwind.config.ts` — all Tailwind config is in `src/index.css`

## Out of Scope (future plans)
- `ThemeContext` — logo, header message, copyright from server
- `ProtectedRoute` — route guards by role
- Edit Profile modal
- shadcn/ui init — deferred until a component needs a shadcn primitive
