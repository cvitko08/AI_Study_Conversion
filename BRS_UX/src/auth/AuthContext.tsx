import {
    createContext,
    useContext,
    useState,
    useCallback,
    useEffect,
    type ReactNode,
} from 'react';
import {
    loginApi,
    logoutApi,
    refreshTokenApi,
    setAccessToken,
    type UserInfo,
} from './auth.api';

interface AuthState {
    user: UserInfo | null;
    isAuthenticated: boolean;
    isLoading: boolean;
}

interface AuthContextValue extends AuthState {
    login: (userName: string, password: string, rememberMe: boolean) => Promise<void>;
    logout: () => Promise<void>;
    isInRole: (role: string) => boolean;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

let refreshTimer: ReturnType<typeof setTimeout> | null = null;

function scheduleRefresh(expiresIn: number) {
    if (refreshTimer) clearTimeout(refreshTimer);
    // Refresh 60 seconds before expiry, minimum 5 seconds
    const delay = Math.max((expiresIn - 60) * 1000, 5000);
    refreshTimer = setTimeout(async () => {
        const rt = localStorage.getItem('refreshToken');
        if (!rt) return;
        try {
            const data = await refreshTokenApi(rt);
            setAccessToken(data.accessToken);
            localStorage.setItem('refreshToken', data.refreshToken);
            scheduleRefresh(data.expiresIn);
        } catch {
            // Refresh failed — user will be redirected on next API call
        }
    }, delay);
}

export function AuthProvider({ children }: { children: ReactNode }) {
    const [state, setState] = useState<AuthState>({
        user: null,
        isAuthenticated: false,
        isLoading: true,
    });

    // Attempt silent refresh on mount
    useEffect(() => {
        const storedUser = localStorage.getItem('user');
        const rt = localStorage.getItem('refreshToken');

        if (rt && storedUser) {
            refreshTokenApi(rt)
                .then((data) => {
                    setAccessToken(data.accessToken);
                    localStorage.setItem('refreshToken', data.refreshToken);
                    scheduleRefresh(data.expiresIn);
                    setState({
                        user: JSON.parse(storedUser),
                        isAuthenticated: true,
                        isLoading: false,
                    });
                })
                .catch(() => {
                    localStorage.removeItem('refreshToken');
                    localStorage.removeItem('user');
                    setAccessToken(null);
                    setState({ user: null, isAuthenticated: false, isLoading: false });
                });
        } else {
            setState({ user: null, isAuthenticated: false, isLoading: false });
        }

        return () => {
            if (refreshTimer) clearTimeout(refreshTimer);
        };
    }, []);

    const login = useCallback(
        async (userName: string, password: string, rememberMe: boolean) => {
            const response = await loginApi({ userName, password, rememberMe });
            setAccessToken(response.accessToken);
            localStorage.setItem('refreshToken', response.refreshToken);
            localStorage.setItem('user', JSON.stringify(response.user));
            scheduleRefresh(response.expiresIn);
            setState({
                user: response.user,
                isAuthenticated: true,
                isLoading: false,
            });
        },
        [],
    );

    const logout = useCallback(async () => {
        const rt = localStorage.getItem('refreshToken');
        try {
            if (rt) await logoutApi(rt);
        } catch {
            // Best-effort revocation
        }
        if (refreshTimer) clearTimeout(refreshTimer);
        setAccessToken(null);
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('user');
        setState({ user: null, isAuthenticated: false, isLoading: false });
    }, []);

    const isInRole = useCallback(
        (role: string) => state.user?.roles.includes(role) ?? false,
        [state.user],
    );

    return (
        <AuthContext.Provider value={{ ...state, login, logout, isInRole }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth(): AuthContextValue {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error('useAuth must be used within an AuthProvider');
    return ctx;
}
