import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import Navbar from './Navbar';

const mockLogout = vi.fn();
let mockUser: {
    id: number;
    userName: string;
    roles: string[];
    canEditProfile: boolean;
} | null = null;

vi.mock('@/auth/AuthContext', () => ({
    useAuth: () => ({
        user: mockUser,
        isAuthenticated: !!mockUser,
        isLoading: false,
        login: vi.fn(),
        logout: mockLogout,
        isInRole: (role: string) => mockUser?.roles.includes(role) ?? false,
    }),
}));

function renderNavbar() {
    return render(
        <MemoryRouter>
            <Navbar />
        </MemoryRouter>,
    );
}

describe('Navbar', () => {
    beforeEach(() => {
        vi.clearAllMocks();
        mockUser = null;
    });

    it('shows Admin nav items when user has Admin role', () => {
        mockUser = { id: 1, userName: 'admin', roles: ['Admin'], canEditProfile: false };
        renderNavbar();

        expect(screen.getByText('Home')).toBeInTheDocument();
        expect(screen.getByText('Bulk Upload')).toBeInTheDocument();
        expect(screen.getByText('Production')).toBeInTheDocument();
        expect(screen.getByText('Reports')).toBeInTheDocument();
        expect(screen.getByText('Maintenance')).toBeInTheDocument();
    });

    it('shows Production nav items when user has Production role', () => {
        mockUser = { id: 2, userName: 'prod', roles: ['Production'], canEditProfile: false };
        renderNavbar();

        expect(screen.getByText('Home')).toBeInTheDocument();
        expect(screen.getByText('Indigo Master')).toBeInTheDocument();
        expect(screen.queryByText('Bulk Upload')).not.toBeInTheDocument();
    });

    it('shows Customer nav items when user has Customer role', () => {
        mockUser = { id: 3, userName: 'cust', roles: ['Customer'], canEditProfile: false };
        renderNavbar();

        expect(screen.getByText('Home')).toBeInTheDocument();
        expect(screen.queryByText('Bulk Upload')).not.toBeInTheDocument();
        expect(screen.queryByText('Indigo Master')).not.toBeInTheDocument();
    });

    it('shows User nav items when user has User role', () => {
        mockUser = { id: 4, userName: 'enduser', roles: ['User'], canEditProfile: false };
        renderNavbar();

        expect(screen.getByText('Home')).toBeInTheDocument();
        expect(screen.queryByText('Bulk Upload')).not.toBeInTheDocument();
    });

    it('calls logout() when Sign Out is clicked', async () => {
        const user = userEvent.setup();
        mockUser = { id: 1, userName: 'admin', roles: ['Admin'], canEditProfile: false };
        renderNavbar();

        await user.click(screen.getByText('Sign Out'));
        expect(mockLogout).toHaveBeenCalledOnce();
    });

    it('hides Edit Profile when canEditProfile is false', () => {
        mockUser = { id: 1, userName: 'admin', roles: ['Admin'], canEditProfile: false };
        renderNavbar();

        expect(screen.queryByText('Edit Profile')).not.toBeInTheDocument();
    });

    it('shows Edit Profile when canEditProfile is true', () => {
        mockUser = { id: 1, userName: 'admin', roles: ['Admin'], canEditProfile: true };
        renderNavbar();

        expect(screen.getByText('Edit Profile')).toBeInTheDocument();
    });
});
