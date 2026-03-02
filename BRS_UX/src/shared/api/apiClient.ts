const API_BASE = import.meta.env.VITE_API_BASE_URL ?? '/api';

let accessToken: string | null = null;

export function setAccessToken(token: string | null) {
    accessToken = token;
}

export function getAccessToken(): string | null {
    return accessToken;
}

async function refreshAccessToken(): Promise<boolean> {
    const refreshToken = localStorage.getItem('refreshToken');
    if (!refreshToken) return false;

    try {
        const res = await fetch(`${API_BASE}/auth/refresh`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ refreshToken }),
        });

        if (!res.ok) {
            localStorage.removeItem('refreshToken');
            setAccessToken(null);
            return false;
        }

        const data = await res.json();
        setAccessToken(data.accessToken);
        localStorage.setItem('refreshToken', data.refreshToken);
        return true;
    } catch {
        localStorage.removeItem('refreshToken');
        setAccessToken(null);
        return false;
    }
}

export async function apiFetch<T>(
    path: string,
    options: RequestInit = {},
): Promise<T> {
    const headers = new Headers(options.headers);
    if (accessToken) {
        headers.set('Authorization', `Bearer ${accessToken}`);
    }
    if (!headers.has('Content-Type') && options.body) {
        headers.set('Content-Type', 'application/json');
    }

    let res = await fetch(`${API_BASE}${path}`, { ...options, headers });

    // On 401, attempt silent refresh and retry once
    if (res.status === 401) {
        const refreshed = await refreshAccessToken();
        if (refreshed) {
            headers.set('Authorization', `Bearer ${accessToken}`);
            res = await fetch(`${API_BASE}${path}`, { ...options, headers });
        } else {
            // Clear state and redirect to login
            window.location.href = '/';
            throw new Error('Session expired');
        }
    }

    if (!res.ok) {
        const error = await res.json().catch(() => ({ message: res.statusText }));
        throw error;
    }

    // Handle 204 No Content
    if (res.status === 204) return undefined as T;

    return res.json();
}
