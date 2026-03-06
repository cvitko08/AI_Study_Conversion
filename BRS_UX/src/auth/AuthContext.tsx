import { createContext, useContext, useState, type ReactNode } from 'react'

interface AuthUser {
  firstName: string
  canEditProfile: boolean
}

interface AuthState {
  isAuthenticated: boolean
  roles: string[]
  user: AuthUser | null
}

interface AuthContextValue extends AuthState {
  login: (state: AuthState) => void
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [auth, setAuth] = useState<AuthState>({
    isAuthenticated: false,
    roles: [],
    user: null,
  })

  const login = (state: AuthState) => setAuth(state)
  const logout = () => setAuth({ isAuthenticated: false, roles: [], user: null })

  return (
    <AuthContext.Provider value={{ ...auth, login, logout }}>{children}</AuthContext.Provider>
  )
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
