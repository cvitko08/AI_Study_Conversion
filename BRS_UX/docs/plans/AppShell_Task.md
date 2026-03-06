# App Shell — Header, Navigation & Footer

Task list for implementing `AppShell`, `SiteHeader`, `SiteNav`, and `SiteFooter` per `AppShell_Implementation Plan.md`.

---

## Planning

- [x] Read legacy `Views/Shared/_Layout.cshtml` — identify all chrome elements (header, nav, footer, body wrapper)
- [x] Read legacy `Styles/SiteStyle.css` — extract colour tokens, spacing, and typography values
- [x] Read legacy `Scripts/br/br.js` → `br.initModule()` — understand nav init logic to confirm nothing needs porting
- [x] Read `PAGE_MAP.md` — confirm all nav link routes match legacy route table
- [x] Read `.agents/rules/ux-standards.md` — confirm tech stack, folder structure, and Tailwind v4 `@theme` convention
- [x] Read `.agents/rules/ux-testing.md` — confirm Vitest + RTL rules and test colocation requirement
- [x] Verify `BRS_UX/src/` current state — confirm project is not yet scaffolded
- [x] Get user approval on `AppShell_Implementation Plan.md` before beginning execution

---

## Execution

> Tasks are ordered by dependency. Complete each before starting the next.

### 1 — Project Scaffold
- [x] Scaffold Vite + React + TypeScript project in `BRS_UX/` (created manually; `npm create vite` cancels on existing directory)
- [x] Install Tailwind and Vite plugin (`npm install -D tailwindcss @tailwindcss/vite`)
- [x] Install runtime dependencies (`npm install react-router-dom lucide-react sonner`)
- [x] Configure `vite.config.ts` — add `tailwindcss()` plugin and `@/` path alias
- [ ] Install shadcn/ui CLI and init with New York style, Slate theme (`npx shadcn@latest init`) — deferred; AppShell components do not use shadcn primitives

### 2 — Design Tokens
- [x] Add BRS colour tokens to `src/index.css` using `@theme inline` block (`--color-brs-header`, `--color-brs-header-login`, `--color-brs-background`, `--color-brs-heading`)
- [x] Add base body/heading resets to `index.css` matching legacy `SiteStyle.css` (background, font-family, font-size, min-width)

### 3 — `SiteHeader` component
- [x] Create `src/shared/components/SiteHeader.tsx` — props: `logoUrl?: string`, `message?: string`
- [x] Implement logo img / placeholder div fallback (`w-[100px] h-[70px]`)
- [x] Apply `bg-brs-header min-h-[72px]` header bar with `max-w-[980px] mx-auto` inner wrapper

### 4 — `buildNavItems` pure function
- [x] Create `src/shared/components/buildNavItems.ts` — accepts `roles: string[]` and `canEditProfile: boolean`, returns `NavItem[]`
- [x] Implement Admin branch (5 items: Home, Bulk Upload, Production, Reports, Maintenance)
- [x] Implement Production branch (2 items: Home, Indigo Master)
- [x] Implement Customer / Branch branch (1 item: Home → `/customer`)
- [x] Implement User branch (1 item: Home → `/user`)
- [x] Add conditional Edit Profile item (when `canEditProfile = true`)
- [x] Add always-present Sign Out item (`/auth/logout`)

### 5 — `SiteNav` component
- [x] Create `src/shared/components/SiteNav.tsx` — reads from `useAuth()` (stub if `AuthContext` not yet available)
- [x] Implement authenticated state: horizontal `<nav>` with `NavLink` items from `buildNavItems`, "Welcome, {firstName}" greeting on the right
- [x] Implement unauthenticated state: grey login banner (`bg-brs-header-login shadow-[0_3px_8px_black] min-h-[90px]`)
- [x] Apply active `NavLink` style (underline + lighter background, no jQuery UI classes)

### 6 — `SiteFooter` component
- [x] Create `src/shared/components/SiteFooter.tsx` — prop: `copyrightMessage?: string`
- [x] Render `© {new Date().getFullYear()} {copyrightMessage}` with `text-sm`

### 7 — `AppShell` wrapper
- [x] Create `src/shared/components/AppShell.tsx` — composes `SiteHeader`, `SiteNav`, `<main>`, `SiteFooter`
- [x] Apply outer shell: `min-h-screen flex flex-col bg-brs-background font-sans text-sm`
- [x] Apply content area: `max-w-[980px] mx-auto w-full flex-1 py-4`

### 8 — App entry point wiring
- [x] Update `src/App.tsx` — wrap routes in `<BrowserRouter>` → `<AuthProvider>` → `<AppShell>`
- [x] Add placeholder `/` route rendering a stub `<LoginForm />` component so the shell is visible in dev

---

## Verification

- [x] Write `src/shared/components/AppShell.test.tsx` — 20 tests covering SiteHeader, SiteNav, SiteFooter, and `buildNavItems` (see plan § Tests for full list)
- [x] Confirm `buildNavItems` pure function tests pass without DOM (12 unit tests, no RTL needed for those)
- [x] Run `npm run lint` — must exit 0, no suppressed rules ✓ (exit 0; 1 warning on AuthContext fast-refresh — expected for context files)
- [x] Run `npm test` — all 20 tests pass ✓
- [ ] Run `npm run dev` — manually verify:
  - [ ] Unauthenticated: grey login banner visible, no nav links
  - [ ] Admin mock: 5 nav links visible, active link highlighted on click
  - [ ] User mock: only "Home" link visible
  - [ ] Footer shows current year and copyright text
  - [ ] DevTools confirms `bg-brs-header` resolves to `#373737`
- [x] Run `npm run build` — production build completes with 0 errors and 0 warnings ✓
