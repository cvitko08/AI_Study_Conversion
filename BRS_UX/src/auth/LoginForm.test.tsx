import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import LoginForm from './LoginForm';

// Mock the auth context
const mockLogin = vi.fn();
const mockAuth = {
    user: null,
    isAuthenticated: false,
    isLoading: false,
    login: mockLogin,
    logout: vi.fn(),
    isInRole: vi.fn(() => false),
};

vi.mock('./AuthContext', () => ({
    useAuth: () => mockAuth,
}));

function renderLoginForm() {
    return render(
        <MemoryRouter>
            <LoginForm />
        </MemoryRouter>,
    );
}

describe('LoginForm', () => {
    beforeEach(() => {
        vi.clearAllMocks();
        mockAuth.isAuthenticated = false;
        mockAuth.user = null;
    });

    it('shows validation errors when submitting empty form', async () => {
        const user = userEvent.setup();
        renderLoginForm();

        await user.click(screen.getByRole('button', { name: /login/i }));

        expect(screen.getByText('Username is required.')).toBeInTheDocument();
        expect(screen.getByText('Password is required.')).toBeInTheDocument();
        expect(mockLogin).not.toHaveBeenCalled();
    });

    it('calls login() from AuthContext on valid submission', async () => {
        const user = userEvent.setup();
        mockLogin.mockResolvedValueOnce(undefined);
        renderLoginForm();

        await user.type(screen.getByPlaceholderText('Username'), 'testuser');
        await user.type(screen.getByPlaceholderText('Password'), 'secret123');
        await user.click(screen.getByRole('button', { name: /login/i }));

        expect(mockLogin).toHaveBeenCalledWith('testuser', 'secret123', false);
    });

    it('displays API error message on failed login', async () => {
        const user = userEvent.setup();
        mockLogin.mockRejectedValueOnce({ message: 'Invalid credentials' });
        renderLoginForm();

        await user.type(screen.getByPlaceholderText('Username'), 'testuser');
        await user.type(screen.getByPlaceholderText('Password'), 'wrong');
        await user.click(screen.getByRole('button', { name: /login/i }));

        expect(await screen.findByText('Invalid credentials')).toBeInTheDocument();
    });

    it('navigates to /forgot-password when "Forgot Password" is clicked', async () => {
        renderLoginForm();

        const link = screen.getByText('Forgot Password');
        expect(link).toBeInTheDocument();
        expect(link.closest('a')).toHaveAttribute('href', '/forgot-password');
    });
});
