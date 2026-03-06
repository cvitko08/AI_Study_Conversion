# Implement App Shell — Header, Navigation & Footer (BRS_UX)

Migrates the global page chrome from the legacy `_Layout.cshtml` MVC master page into a React component tree. The legacy layout provides a dark branded header bar, a role-based horizontal navigation bar, a full-width content area, and a copyright footer — all driven by server-side Razor logic and jQuery UI. This plan replaces that with four composable React components (`AppShell`, `SiteHeader`, `SiteNav`, `SiteFooter`) styled with TailwindCSS v4 design tokens derived from the legacy `SiteStyle.css` palette. The BRS_API does not need any new endpoints for this feature; auth state (roles, user name, `canEditProfile`) is delivered through the existing JWT and surfaced via `AuthContext`.

---

## User Review Required

> [!IMPORTANT]
> **`AuthContext` must exist before `SiteNav` can be implemented.** `SiteNav` calls `useAuth()` to read `isAuthenticated`, `roles`, `user.firstName`, and `user.canEditProfile`. If `AuthContext` is not yet wired up, stub it with a mock context that returns static values during development.

> [!IMPORTANT]
> **Vite project must be scaffolded first.** `BRS_UX/` currently contains only `CLAUDE.md`. Before any component work can begin, run the scaffold step (Step 1 of Execution) to initialise `package.json`, Vite, React, TypeScript, Tailwind, and shadcn/ui. Get user confirmation before running `npm create`.

> [!NOTE]
> **TailwindCSS v4 `@theme` inline config — no `tailwind.config.ts`.** Per `ux-standards.md`, Tailwind configuration lives in `index.css` via `@theme inline`. The BRS design tokens (header colour, background, etc.) are declared there as CSS custom properties and are consumed as Tailwind utility classes (`bg-brs-header`, `bg-brs-background`, etc.).

> [!NOTE]
> **Private-label theming is out of scope.** The legacy layout reads `Session["PrivateLabelDomainTheme"]` to supply a custom logo URL, header message, and copyright text. For now, `SiteHeader` and `SiteFooter` accept these as optional props with sensible defaults. A future `ThemeContext` plan will wire them to real data.

> [!NOTE]
> **Edit Profile modal is out of scope.** The legacy nav calls `br.EditProfile()` (a jQuery dialog). The Edit Profile link will be rendered as a placeholder nav item that does nothing until the Profile feature plan is implemented.

---

## Legacy → Component Mapping

This feature is pure UX — no new API endpoints. The table below maps each piece of legacy markup/behaviour to its React replacement.

### Page Chrome (from `Views/Shared/_Layout.cshtml` + `Styles/SiteStyle.css`)

| Legacy element | React component | Notes |
|---|---|---|
| `.headerlogocontainer` / `.headerlogo` | `SiteHeader` | Dark `#373737` bar with logo image |
| `ViewBag.Logo` | `SiteHeader` prop `logoUrl?: string` | Future: from `ThemeContext` |
| `ViewBag.Message` | `SiteHeader` prop `message?: string` | Future: from `ThemeContext` |
| `#Navigation` / `#menu` (authenticated) | `SiteNav` (authenticated state) | Horizontal nav, role-based items |
| `.loginheader2` (unauthenticated) | `SiteNav` (unauthenticated state) | Grey banner with login message |
| `User.IsInRole("Admin")` nav items | `buildNavItems(roles)` → Admin branch | 5 links |
| `User.IsInRole("Production")` nav items | `buildNavItems(roles)` → Production branch | 2 links |
| `User.IsInRole("Customer")\|\|"Branch"` | `buildNavItems(roles)` → Customer branch | 1 link |
| `User.IsInRole("User")` nav items | `buildNavItems(roles)` → User branch | 1 link |
| `ViewBag.User.CanEditProfile` conditional | `buildNavItems(roles, canEditProfile)` | Adds Edit Profile item |
| `/Account/LogOff` | Sign Out link → `/auth/logout` | Always shown when authenticated |
| `#mnuProfile` "Welcome" greeting | Right-aligned span in `SiteNav` | Shows `Welcome, {firstName}` |
| `@RenderBody()` | `<main>` in `AppShell` | Flex-grow, max-w-[980px] |
| `.copyright` / `privateLabelDomainTheme.CopyRightMessage` | `SiteFooter` prop `copyrightMessage?: string` | Future: from `ThemeContext` |
| `br.initModule()` (jQuery UI nav init) | Removed — not needed | TailwindCSS handles styling |
| `.wrapper { width: 980px }` | `max-w-[980px] mx-auto` | Applied in `AppShell` and `SiteNav` |

---

## Proposed Changes

### Project Scaffold

#### [NEW] `vite.config.ts`

Initialises Vite with the React and TailwindCSS plugins and the `@/` path alias required by `ux-standards.md`.

```ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: { alias: { '@': '/src' } },
})
```

---

### Design Tokens

#### [MODIFIED] `src/index.css`

Declares the BRS legacy colour palette as Tailwind v4 `@theme` tokens. This is the single source of truth for brand colours — no hex values in component files.

```css
@import "tailwindcss";

@theme inline {
  --color-brs-header: #373737;
  --color-brs-header-login: #6b6969;
  --color-brs-background: #ebebeb;
  --color-brs-heading: #b22222;  /* firebrick */
}

/* Base resets matching legacy SiteStyle.css */
body {
  background-color: var(--color-brs-background);
  font-family: Arial, Helvetica, sans-serif;
  font-size: 13px;
  min-width: 980px;
}

h1, h3 { color: var(--color-brs-heading); }
```

Available Tailwind utilities after this change:
- `bg-brs-header` — `#373737`
- `bg-brs-header-login` — `#6b6969`
- `bg-brs-background` — `#ebebeb`
- `text-brs-heading` — `#b22222`

---

### Shared Components

#### [NEW] `src/shared/components/SiteHeader.tsx`

Renders the dark branded top bar. Logo falls back to a same-size empty div when `logoUrl` is omitted (preserves layout height). `message` is displayed to the right of the logo.

```tsx
interface SiteHeaderProps {
  logoUrl?: string
  message?: string
}

// Layout: <header bg-brs-header min-h-[72px]>
//   <div max-w-[980px] mx-auto flex items-center px-4 h-[72px]>
//     logo (img or placeholder div w-[100px] h-[70px])
//     message span (text-white text-lg ml-2.5)
//   </div>
// </header>
```

#### [NEW] `src/shared/components/SiteNav.tsx`

Role-based navigation bar. Delegates item construction to a colocated pure function `buildNavItems` so it is independently testable.

```tsx
// Authenticated state renders:
// <nav bg-brs-header min-h-[25px]>
//   <div max-w-[980px] mx-auto flex items-center>
//     <ul flex gap-x-1>
//       {navItems.map(item => <NavLink | button>)}
//     </ul>
//     <span ml-auto text-sm text-white mr-2.5>Welcome, {firstName}</span>
//   </div>
// </nav>

// Unauthenticated state renders:
// <div bg-brs-header-login shadow-[0_3px_8px_black] min-h-[90px]>
//   <div max-w-[980px] mx-auto flex items-center justify-center h-[90px]>
//     <h2 text-white text-center>{loginMessage}</h2>
//   </div>
// </div>

interface NavItem {
  label: string
  to?: string        // undefined for action-only items (Edit Profile)
  onClick?: () => void
}

function buildNavItems(
  roles: string[],
  canEditProfile: boolean
): NavItem[]
// Returns role-specific items + optional Edit Profile + Sign Out
```

**Nav item sets:**

| Role | Items |
|---|---|
| Admin | Home (`/admin`), Bulk Upload (`/order/bulk-upload`), Production (`/production`), Reports (`/admin/reports`), Maintenance (`/admin/maintenance`) |
| Production | Home (`/production`), Indigo Master (`/production/indigo-orders`) |
| Customer or Branch | Home (`/customer`) |
| User | Home (`/user`) |
| All authenticated | Edit Profile (if `canEditProfile`), Sign Out (`/auth/logout`) |

#### [NEW] `src/shared/components/SiteFooter.tsx`

Simple copyright footer. Year is computed at render time (`new Date().getFullYear()`).

```tsx
interface SiteFooterProps {
  copyrightMessage?: string
}

// Renders: <footer><div max-w-[980px] mx-auto px-4 py-2>
//   <p text-sm>© {year} {copyrightMessage}</p>
// </div></footer>
```

#### [NEW] `src/shared/components/AppShell.tsx`

Composes the three shell components. Passes no props for now; logo, message, and copyright will come from `ThemeContext` in a future plan.

```tsx
// <div min-h-screen flex flex-col bg-brs-background font-sans text-sm>
//   <SiteHeader />
//   <SiteNav />
//   <main max-w-[980px] mx-auto w-full flex-1 py-4>
//     {children}
//   </main>
//   <SiteFooter />
// </div>
```

---

### App Entry Point

#### [MODIFIED] `src/App.tsx`

Wraps all routes in `<AppShell>` so every page inherits the shell. `<BrowserRouter>` wraps everything so `SiteNav` can use React Router's `NavLink`.

```tsx
// <BrowserRouter>
//   <AuthProvider>
//     <AppShell>
//       <Routes>
//         <Route path="/" element={<LoginForm />} />
//         {/* future protected routes go here */}
//       </Routes>
//     </AppShell>
//   </AuthProvider>
// </BrowserRouter>
```

---

### Tests

#### [NEW] `src/shared/components/AppShell.test.tsx`

Per `ux-testing.md`: only test behaviour that changes with props or auth state. Do not test static HTML.

```tsx
// Tests:
// 1. SiteHeader renders — logo img appears when logoUrl prop is passed
// 2. SiteHeader renders — no img when logoUrl is omitted
// 3. SiteNav — login banner renders when useAuth() returns isAuthenticated=false
// 4. SiteNav — nav element renders when useAuth() returns isAuthenticated=true
// 5. SiteNav — Admin links present for Admin role
// 6. SiteNav — Production links present for Production role
// 7. SiteNav — Customer link present for Customer role
// 8. SiteNav — User link present for User role
// 9. SiteNav — Edit Profile link present when canEditProfile=true
// 10. SiteNav — Edit Profile link absent when canEditProfile=false
// 11. SiteFooter — copyrightMessage appears in rendered output
// 12. SiteFooter — current year appears in rendered output

// buildNavItems pure-function unit tests (no DOM needed):
// 13. Returns Admin items for Admin role
// 14. Returns Production items for Production role
// 15. Returns Customer item for Customer role
// 16. Returns Customer item for Branch role
// 17. Returns User item for User role
// 18. Includes Edit Profile when canEditProfile=true
// 19. Excludes Edit Profile when canEditProfile=false
// 20. Always includes Sign Out
```

---

## Verification Plan

### Automated Tests

**Vitest + React Testing Library** per `ux-testing.md`. Tests colocated with components.

| Test file | Coverage |
|---|---|
| `AppShell.test.tsx` | SiteHeader (logo/no-logo), SiteNav (auth states, all 5 roles, canEditProfile), SiteFooter (message, year) |
| `buildNavItems` (unit, no DOM) | All role branches, canEditProfile flag, Sign Out always present |

```bash
cd BRS_UX
npm test
```

### Manual Verification

1. `npm run dev` → open `http://localhost:5173`
2. With a mocked unauthenticated auth context: confirm grey login banner renders, no nav links visible
3. With a mocked Admin auth context: confirm all 5 Admin nav links render; active link is highlighted on click
4. With a mocked User auth context: confirm only the "Home" → `/user` link renders
5. Resize browser to below `980px` — confirm `min-width: 980px` body rule prevents layout collapse (matches legacy behaviour)
6. `npm run lint` — must exit 0
7. Inspect rendered HTML in DevTools: verify `bg-brs-header` resolves to `#373737` in the computed styles

---

## Out of Scope

| Item | Future plan |
|---|---|
| `ThemeContext` for logo/message/copyright | Theme feature plan |
| `AuthContext` / `ProtectedRoute` | Auth feature plan |
| Edit Profile modal | Profile feature plan |
| Order-page layout variant (`_LayoutOrderPage.cshtml`) | Order shell plan |
| NexaLight / NexaBold font faces | Can be added to `index.css` when fonts are available |
