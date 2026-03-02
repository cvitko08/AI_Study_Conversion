import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router';
import { useAuth } from './AuthContext';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Button } from '@/components/ui/button';
import { Checkbox } from '@/components/ui/checkbox';
import { User, Lock } from 'lucide-react';

function getDashboardPath(roles: string[]): string {
    if (roles.includes('Admin')) return '/admin';
    if (roles.includes('Customer') || roles.includes('Branch')) return '/customer';
    if (roles.includes('User')) return '/user';
    if (roles.includes('Production')) return '/production';
    return '/';
}

export default function LoginForm() {
    const { login, isAuthenticated, user } = useAuth();
    const navigate = useNavigate();

    const [userName, setUserName] = useState('');
    const [password, setPassword] = useState('');
    const [rememberMe, setRememberMe] = useState(false);
    const [error, setError] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});

    // Redirect if already authenticated
    if (isAuthenticated && user) {
        const dest = getDashboardPath(user.roles);
        navigate(dest, { replace: true });
        return null;
    }

    function validate(): boolean {
        const errors: Record<string, string> = {};
        if (!userName.trim()) {
            errors.userName = 'Username is required.';
        } else if (userName.length < 3 || userName.length > 255) {
            errors.userName = 'Username must be between 3 and 255 characters.';
        }
        if (!password) {
            errors.password = 'Password is required.';
        }
        setValidationErrors(errors);
        return Object.keys(errors).length === 0;
    }

    async function handleSubmit(e: FormEvent) {
        e.preventDefault();
        setError('');
        if (!validate()) return;

        setIsSubmitting(true);
        try {
            await login(userName, password, rememberMe);
        } catch (err: unknown) {
            const apiError = err as { message?: string };
            setError(apiError?.message ?? 'The user name or password provided is incorrect.');
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="min-h-screen bg-gradient-to-b from-white to-slate-100 flex items-center justify-center p-4 md:p-8">
            <div className="w-full max-w-5xl flex flex-col md:flex-row gap-0 md:gap-0 items-stretch">
                {/* Brand image */}
                <div
                    className="hidden md:block md:w-1/2 rounded-l-xl bg-cover bg-center bg-no-repeat min-h-[420px]"
                    style={{ backgroundImage: "url('/BrGLG.jpg')" }}
                />

                {/* Login card */}
                <Card className="w-full md:w-1/2 rounded-none md:rounded-r-xl md:rounded-l-none shadow-2xl border-0">
                    <CardHeader className="bg-slate-700 text-white rounded-t-xl md:rounded-tl-none md:rounded-tr-xl px-6 py-5">
                        <CardTitle className="flex items-center gap-3 text-lg font-semibold">
                            <User className="h-5 w-5" />
                            Release Program Login
                        </CardTitle>
                    </CardHeader>

                    <CardContent className="p-8">
                        <form onSubmit={handleSubmit} className="space-y-5" noValidate>
                            {error && (
                                <div className="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
                                    {error}
                                </div>
                            )}

                            {/* Username */}
                            <div className="space-y-2">
                                <Label htmlFor="username" className="sr-only">
                                    Username
                                </Label>
                                <div className="relative">
                                    <User className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-slate-400" />
                                    <Input
                                        id="username"
                                        type="text"
                                        placeholder="Username"
                                        value={userName}
                                        onChange={(e) => setUserName(e.target.value)}
                                        className="pl-10"
                                        autoComplete="username"
                                    />
                                </div>
                                {validationErrors.userName && (
                                    <p className="text-sm text-red-600">{validationErrors.userName}</p>
                                )}
                            </div>

                            {/* Password */}
                            <div className="space-y-2">
                                <Label htmlFor="password" className="sr-only">
                                    Password
                                </Label>
                                <div className="relative">
                                    <Lock className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-slate-400" />
                                    <Input
                                        id="password"
                                        type="password"
                                        placeholder="Password"
                                        value={password}
                                        onChange={(e) => setPassword(e.target.value)}
                                        className="pl-10"
                                        autoComplete="current-password"
                                    />
                                </div>
                                {validationErrors.password && (
                                    <p className="text-sm text-red-600">{validationErrors.password}</p>
                                )}
                            </div>

                            {/* Remember me + Forgot */}
                            <div className="flex items-center justify-between">
                                <div className="flex items-center gap-2">
                                    <Checkbox
                                        id="rememberMe"
                                        checked={rememberMe}
                                        onCheckedChange={(v) => setRememberMe(v === true)}
                                    />
                                    <Label htmlFor="rememberMe" className="text-sm cursor-pointer">
                                        Remember me
                                    </Label>
                                </div>
                                <Link
                                    to="/forgot-password"
                                    className="text-sm text-slate-600 hover:text-slate-900 transition-colors underline-offset-4 hover:underline"
                                >
                                    Forgot Password
                                </Link>
                            </div>

                            {/* Submit */}
                            <Button
                                type="submit"
                                size="lg"
                                className="w-full bg-slate-700 hover:bg-slate-800 transition-colors cursor-pointer"
                                disabled={isSubmitting}
                            >
                                {isSubmitting ? 'Signing in…' : 'Login'}
                            </Button>
                        </form>
                    </CardContent>
                </Card>
            </div>
        </div>
    );
}
