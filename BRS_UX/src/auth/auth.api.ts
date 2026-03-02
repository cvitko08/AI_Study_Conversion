import { apiFetch, setAccessToken } from '@/shared/api/apiClient';

export interface UserInfo {
    id: number;
    userName: string;
    roles: string[];
    canEditProfile: boolean;
}

export interface AuthResponse {
    accessToken: string;
    refreshToken: string;
    expiresIn: number;
    user: UserInfo;
}

export interface LoginRequest {
    userName: string;
    password: string;
    rememberMe: boolean;
}

export interface ForgotPasswordRequest {
    emailAddress: string;
}

export interface ResetPasswordRequest {
    token: string;
    newPassword: string;
    confirmNewPassword: string;
}

export async function loginApi(request: LoginRequest): Promise<AuthResponse> {
    return apiFetch<AuthResponse>('/auth/login', {
        method: 'POST',
        body: JSON.stringify(request),
    });
}

export async function refreshTokenApi(refreshToken: string): Promise<{ accessToken: string; refreshToken: string; expiresIn: number }> {
    return apiFetch('/auth/refresh', {
        method: 'POST',
        body: JSON.stringify({ refreshToken }),
    });
}

export async function logoutApi(refreshToken: string): Promise<void> {
    return apiFetch('/auth/logout', {
        method: 'POST',
        body: JSON.stringify({ refreshToken }),
    });
}

export async function forgotPasswordApi(request: ForgotPasswordRequest): Promise<{ success: boolean }> {
    return apiFetch('/auth/forgot-password', {
        method: 'POST',
        body: JSON.stringify(request),
    });
}

export async function resetPasswordApi(request: ResetPasswordRequest): Promise<{ success: boolean }> {
    return apiFetch('/auth/reset-password', {
        method: 'POST',
        body: JSON.stringify(request),
    });
}

// Re-export for convenience
export { setAccessToken };
