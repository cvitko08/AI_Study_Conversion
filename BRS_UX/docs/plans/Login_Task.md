# Migrate Login to React SPA (BRS_UX)

## Planning
- [x] Research legacy `HomeController.Index` (login flow, `LoginModel`, role-based redirect, active-flag check)
- [x] Research legacy `HomeController.ForgotPassword` (email form, reset token, email send)
- [x] Research legacy `Views/Home/Index.cshtml` (form elements, Bootstrap layout, Toastr, Font Awesome)
- [x] Research legacy `Models/LoginModel.cs` (UserName, Password, RememberMe, ReturnUrl, validation attributes)
- [x] Read `ux-standards.md` and `ux-testing.md` for conventions
- [x] Verify BRS_UX current state (`LoginForm.tsx` stub, `AuthContext.tsx`, `App.tsx`, no `apiClient.ts` yet)
- [x] Confirm BRS_API auth endpoint contract (Infrastructure plan: `/api/auth/login`, `/api/auth/me`, `/api/auth/refresh`, `/api/auth/logout`)
- [x] Write implementation plan
- [ ] Get user approval on plan

## Execution

### API Client Infrastructure
- [ ] Create `src/shared/api/apiClient.ts` — module-level token store, `setToken()`, `apiFetch<T>()` with `Authorization` header injection, silent 401→refresh retry, `credentials: 'include'`

### Auth API Module
- [ ] Create `src/auth/auth.api.ts` — `apiLogin(request)` (POST login + GET me + setToken), `apiLogout()` (POST logout + setToken(null)), `apiRefresh()` (POST refresh, called by apiClient)

### Auth Context
- [ ] Modify `src/auth/AuthContext.tsx` — wire `logout()` to call `apiLogout()` before clearing state (no change to public hook API)

### Login Form
- [ ] Implement `src/auth/LoginForm.tsx` — controlled form (username, password, rememberMe state), inline validation (min 3 / max 255 username, required password), submit handler calling `apiLogin()` + `login()` + `navigate()`, role-based redirect (`getRedirectPath()`), sonner toast on API error, lucide-react icons, Tailwind layout matching legacy card structure

### Forgot Password Placeholder
- [ ] Create `src/auth/ForgotPasswordPage.tsx` — static card with "Password Help" heading, distributor help text, `<Link to="/">` back link

### Router
- [ ] Update `src/App.tsx` — add `<Route path="/auth/forgot-password" element={<ForgotPasswordPage />} />`

## Verification
- [ ] Write Vitest tests — `src/auth/LoginForm.test.tsx` — 12 tests (3 validation errors, 1 apiLogin not called on invalid, 1 apiLogin called on valid, 1 context login called, 5 role-based navigate, 1 API error toast)
- [ ] Verify all 12 new tests pass: `npm test`
- [ ] Verify all 20 existing `AppShell.test.tsx` tests still pass
- [ ] Verify lint exits 0: `npm run lint`
- [ ] Verify production build is clean: `npm run build`
- [ ] Manual: login card renders at `/` with all fields and forgot-password link
- [ ] Manual: tab order correct (username → password → remember-me → login button → forgot-password link)
- [ ] Manual: field errors appear on empty/short submit
- [ ] Manual: valid credentials redirect to correct role landing page
- [ ] Manual: invalid credentials show sonner toast
- [ ] Manual: forgot-password link navigates to `/auth/forgot-password`; back link returns to `/`
