# Migrate Login to React SPA (BRS_UX)

This plan replaces the legacy `HomeController.Index` login page (`Views/Home/Index.cshtml`) and `HomeController.ForgotPassword` placeholder with a fully functional React login experience in `BRS_UX`. The legacy view used an MVC `LoginModel`, Bootstrap, jQuery, Font Awesome icons, and Toastr notifications. The new implementation uses the existing `LoginForm.tsx` stub (replacing it in-place), a new centralized API client (`shared/api/apiClient.ts`), a new `auth/auth.api.ts` module, and React Router for post-login redirection. The BRS_API auth endpoints (`POST /api/auth/login`, `GET /api/auth/me`, `POST /api/auth/refresh`, `POST /api/auth/logout`) established in the Infrastructure plan are the backend contract consumed here.

## User Review Required

> [!IMPORTANT]
> **BRS_API Auth Contract** — This plan assumes the `POST /api/auth/login` endpoint returns `{ accessToken: string, expiresAt: string }` and sets an HTTP-only `refreshToken` cookie, and that `GET /api/auth/me` returns `{ userId, email, displayName, legacyUserId, roles[] }`. If the login endpoint is extended to return roles and user info directly (eliminating the `/me` call), the `apiLogin()` function in `auth.api.ts` must be updated accordingly. Confirm the final contract with the API team before implementing.

> [!IMPORTANT]
> **VITE_API_BASE_URL** — All API calls are prefixed with `import.meta.env.VITE_API_BASE_URL`. This env var must be set in `.env.local` for development (`http://localhost:5263`) before running the dev server. Confirm the value and document it in the project README.

> [!NOTE]
> **Token Storage Strategy** — The access token is held in module-level memory inside `apiClient.ts` (not `localStorage`, not `sessionStorage`). This matches the auth strategy in `ux-standards.md`. On page refresh the token is lost and the user must re-authenticate via the refresh cookie (HTTP-only, managed by the browser). The `apiClient.ts` auto-refresh path (`POST /api/auth/refresh`) handles silent re-authentication for users with a valid cookie.

> [!NOTE]
> **ForgotPassword is a Placeholder** — `ForgotPasswordPage.tsx` will be a stub that renders a "coming soon" message and a back-to-login link. Full forgot-password and reset-password flows (`HomeController.ForgotPassword`, `HomeController.ResetPassword`) are a separate plan item.

> [!NOTE]
> **Private-Label Theming is Out of Scope** — The legacy login page reads a `PrivateLabelDomainTheme` session object to display a custom background image, company name, and logo. This is deferred until `ThemeContext` is implemented. The new login page uses the default BRS background color and a hardcoded "Release Program Login" banner.

---

## Legacy → Component Mapping

### Login Page (from `HomeController`, `Views/Home/Index.cshtml`)

| Legacy Element | New Element | Notes |
|---|---|---|
| `POST /` (`HomeController.Index`) | `auth/auth.api.ts` → `apiLogin()` | Posts to `POST /api/auth/login` |
| `LoginModel.UserName` | `username` state + `<input type="text">` | Min 3, max 255 chars |
| `LoginModel.Password` | `password` state + `<input type="password">` | Required |
| `LoginModel.RememberMe` | `rememberMe` state + `<input type="checkbox">` | Passed to API; API sets persistent refresh cookie |
| `LoginModel.ReturnUrl` | React Router `useNavigate()` + role-based redirect | No explicit ReturnUrl; redirect determined by role from `/api/auth/me` |
| Toastr error notifications | `sonner` toast | `toast.error(message)` |
| Font Awesome icons (`fa-user`, `fa-lock`) | `lucide-react` (`User`, `Lock`) | |
| Bootstrap `.form-control` / `.btn` | Tailwind utility classes | No Bootstrap dependency |
| `@Html.ActionLink("Forgot Password")` | `<Link to="/auth/forgot-password">` | React Router |
| Role-based redirect after login | `useNavigate()` inside `LoginForm` | Admin→`/admin`, Customer/Branch→`/customer`, Production→`/production`, User→`/user` |
| `WebSecurity.Login` SimpleMembership | `POST /api/auth/login` → JWT + refresh cookie | Handled entirely by BRS_API |
| Legacy migration path | Transparent — BRS_API handles | No UX change needed |
| Partner token auto-login (`?partnerToken=`) | Out of scope | BRS_API redirect after token validation |
| Admin-only login mode | Out of scope | Server redirects handle this |

### Forgot Password (from `HomeController.ForgotPassword`, `Views/Home/ForgotPassword.aspx`)

| Legacy Element | New Element | Notes |
|---|---|---|
| `GET/POST /Home/ForgotPassword` | `auth/ForgotPasswordPage.tsx` | Placeholder only — full flow is a separate plan |
| Email input form | "Coming soon" stub | Deferred |

---

## Proposed Changes

### API Client Infrastructure

#### [NEW] [shared/api/apiClient.ts](../../src/shared/api/apiClient.ts)

Centralized `apiFetch<T>()` wrapper. Holds the access token in module-level memory. Injects `Authorization: Bearer` on every request. On a 401 response, silently calls `POST /api/auth/refresh` (with `credentials: 'include'`) to get a new token, then retries the original request once. If the refresh also fails, clears the token and the caller receives the 401.

```ts
let accessToken: string | null = null

export function setToken(token: string | null): void {
  accessToken = token
}

export async function apiFetch<T>(
  path: string,
  init?: RequestInit,
): Promise<T> {
  // build headers with Bearer token
  // on 401, attempt silent refresh via POST /api/auth/refresh
  // retry once; throw on second 401
}
```

---

### Auth API Module

#### [NEW] [auth/auth.api.ts](../../src/auth/auth.api.ts)

All auth-related API calls. Imports `apiFetch` and `setToken` from `apiClient.ts`.

```ts
export interface LoginRequest {
  username: string
  password: string
  rememberMe: boolean
}

export interface UserInfo {
  userId: string
  email: string
  displayName: string
  legacyUserId: number | null
  roles: string[]
}

// POST /api/auth/login
// Stores access token via setToken(); calls GET /api/auth/me to retrieve user info.
// Returns UserInfo on success; throws with server error message on failure.
export async function apiLogin(request: LoginRequest): Promise<UserInfo>

// POST /api/auth/logout
// Clears in-memory token via setToken(null); server revokes refresh cookie.
export async function apiLogout(): Promise<void>

// POST /api/auth/refresh  (called internally by apiClient on 401)
// Returns new access token string.
export async function apiRefresh(): Promise<string>
```

---

### Auth Context

#### [MODIFIED] [auth/AuthContext.tsx](../../src/auth/AuthContext.tsx)

Wire `logout()` to call `apiLogout()` before clearing local state so the server-side refresh token is revoked. No change to the public hook API (`useAuth()` shape stays identical — `{ isAuthenticated, roles, user, login, logout }`). No token storage inside context — that is `apiClient.ts`'s responsibility.

```ts
// current:
const logout = () => setAuth({ isAuthenticated: false, roles: [], user: null })

// updated:
const logout = async () => {
  await apiLogout()
  setAuth({ isAuthenticated: false, roles: [], user: null })
}
```

The `login(state: AuthState)` signature is unchanged — `LoginForm` calls it after `apiLogin()` resolves.

---

### Login Form

#### [MODIFIED] [auth/LoginForm.tsx](../../src/auth/LoginForm.tsx)

Replaces the stub with a full controlled form. No sub-components.

**State:**
```ts
const [username, setUsername] = useState('')
const [password, setPassword] = useState('')
const [rememberMe, setRememberMe] = useState(false)
const [isSubmitting, setIsSubmitting] = useState(false)
const [errors, setErrors] = useState<{ username?: string; password?: string }>({})
```

**Validation (inline, no library):**
- `username`: required, minimum 3 characters, maximum 255 characters
- `password`: required

**Submit handler:**
```ts
async function handleSubmit(e: FormEvent) {
  // 1. Validate; set field errors and show toast on failure → return early
  // 2. setIsSubmitting(true)
  // 3. try { userInfo = await apiLogin({ username, password, rememberMe }) }
  // 4. call login({ isAuthenticated: true, roles: userInfo.roles, user: { firstName: userInfo.displayName, canEditProfile: false } })
  // 5. navigate based on role (Admin→/admin, Customer/Branch→/customer, Production→/production, User→/user)
  // 6. catch: toast.error(e.message || 'Invalid username or password')
  // 7. finally: setIsSubmitting(false)
}
```

**Role-based navigation:**
```ts
function getRedirectPath(roles: string[]): string {
  if (roles.includes('Admin'))      return '/admin'
  if (roles.includes('Production')) return '/production'
  if (roles.includes('Customer') || roles.includes('Branch')) return '/customer'
  if (roles.includes('User'))       return '/user'
  return '/'
}
```

**JSX structure (Tailwind classes):**
```tsx
<div className="min-h-[calc(100vh-theme(spacing.36))] flex items-center justify-center">
  <div className="bg-white rounded shadow-md w-80">
    {/* Banner */}
    <div className="bg-brs-header text-white px-4 py-2 rounded-t flex items-center gap-2 text-sm font-semibold">
      <User size={14} /> Release Program Login
    </div>
    <form onSubmit={handleSubmit} className="p-4 flex flex-col gap-3" noValidate>
      {/* Username input row with User icon */}
      {/* Password input row with Lock icon */}
      {/* Remember Me checkbox + Forgot Password link (flex row) */}
      {/* Submit button */}
    </form>
  </div>
</div>
```

---

#### [NEW] [auth/LoginForm.test.tsx](../../src/auth/LoginForm.test.tsx)

Tests cover only behavior that changes with different inputs or side effects, per `ux-testing.md`.

| # | Test | What changes |
|---|---|---|
| 1 | Shows username field error when submitting with username empty | Error state → field error text rendered |
| 2 | Shows password field error when submitting with password empty | Error state → field error text rendered |
| 3 | Shows username field error when username is fewer than 3 characters | Error state → validation message rendered |
| 4 | Does not call apiLogin when validation fails | Side effect — `apiLogin` mock not called |
| 5 | Calls apiLogin with correct payload on valid submit | Side effect — `apiLogin` called with `{ username, password, rememberMe }` |
| 6 | Calls `login()` on auth context after successful apiLogin | Side effect — context `login` mock called with `isAuthenticated: true` |
| 7 | Navigates to `/admin` for Admin role | Navigation side effect |
| 8 | Navigates to `/customer` for Customer role | Navigation side effect |
| 9 | Navigates to `/customer` for Branch role | Navigation side effect |
| 10 | Navigates to `/production` for Production role | Navigation side effect |
| 11 | Navigates to `/user` for User role | Navigation side effect |
| 12 | Shows toast error when apiLogin throws | Side effect — `toast.error` called |

**Total: 12 tests**

---

### Forgot Password Placeholder

#### [NEW] [auth/ForgotPasswordPage.tsx](../../src/auth/ForgotPasswordPage.tsx)

Minimal placeholder. Renders a card with "Password Help" heading, helper text, and a back-to-login link. No form, no API call. Matches the legacy page title and basic copy.

```tsx
export function ForgotPasswordPage() {
  return (
    <div className="min-h-[calc(100vh-theme(spacing.36))] flex items-center justify-center">
      <div className="bg-white rounded shadow-md w-80 p-6 flex flex-col gap-4">
        <h2 className="text-brs-heading font-semibold">Password Help</h2>
        <p className="text-sm text-gray-600">
          If you need assistance, please call your distributor.
        </p>
        <Link to="/" className="text-sm text-blue-600 hover:underline">
          Back to Login
        </Link>
      </div>
    </div>
  )
}
```

---

### Router

#### [MODIFIED] [App.tsx](../../src/App.tsx)

Add the `/auth/forgot-password` route.

```tsx
<Routes>
  <Route path="/" element={<LoginForm />} />
  <Route path="/auth/forgot-password" element={<ForgotPasswordPage />} />
</Routes>
```

---

## Verification Plan

### Automated Tests

**Vitest + React Testing Library** per `ux-testing.md`.

| Test File | Coverage |
|---|---|
| `auth/LoginForm.test.tsx` | Validation errors (3), apiLogin not called on invalid (1), apiLogin called on valid (1), context login called (1), role-based navigation (5), API error toast (1) |

```bash
cd BRS_UX
npm test
```

All 20 existing `AppShell.test.tsx` tests must continue to pass.

```bash
npm run lint    # exit 0
npm run build   # clean production build, 0 errors
```

### Manual Verification

1. Run `npm run dev` — confirm `/` loads the login card with username field, password field, remember-me checkbox, login button, and forgot password link.
2. Tab through all interactive elements in order: username → password → remember-me → login button → forgot-password link.
3. Submit with both fields empty — field error text appears below the empty fields.
4. Submit with username `ab` (2 chars) — username field error "Username must be at least 3 characters" appears.
5. Submit valid credentials (mock or live BRS_API) — redirects to the correct role landing page.
6. Submit invalid credentials — `sonner` toast appears with "Invalid username or password".
7. Click "Forgot Password" link — navigates to `/auth/forgot-password` and renders the placeholder card.
8. On `/auth/forgot-password`, click "Back to Login" — returns to `/`.
