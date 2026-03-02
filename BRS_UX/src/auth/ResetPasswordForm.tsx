import { useState, type FormEvent } from 'react';
import { Link, useSearchParams, useNavigate } from 'react-router';
import { resetPasswordApi } from './auth.api';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Button } from '@/components/ui/button';
import { KeyRound } from 'lucide-react';

export default function ResetPasswordForm() {
    const [searchParams] = useSearchParams();
    const token = searchParams.get('token') ?? '';
    const navigate = useNavigate();

    const [newPassword, setNewPassword] = useState('');
    const [confirmNewPassword, setConfirmNewPassword] = useState('');
    const [error, setError] = useState('');
    const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});
    const [isSubmitting, setIsSubmitting] = useState(false);

    function validate(): boolean {
        const errors: Record<string, string> = {};
        if (!newPassword) {
            errors.newPassword = 'New password is required.';
        } else if (newPassword.length < 5) {
            errors.newPassword = 'Password must be at least 5 characters long.';
        }
        if (!confirmNewPassword) {
            errors.confirmNewPassword = 'Please confirm your new password.';
        } else if (newPassword !== confirmNewPassword) {
            errors.confirmNewPassword = 'Must match New Password field.';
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
            await resetPasswordApi({ token, newPassword, confirmNewPassword });
            navigate('/', { state: { passwordReset: true } });
        } catch (err: unknown) {
            const apiError = err as { message?: string };
            setError(apiError?.message ?? 'There was a problem resetting your password.');
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="min-h-screen bg-gradient-to-b from-white to-slate-100 flex items-center justify-center p-4">
            <Card className="w-full max-w-md shadow-xl">
                <CardHeader className="bg-slate-700 text-white rounded-t-xl px-6 py-5">
                    <CardTitle className="flex items-center gap-3 text-lg font-semibold">
                        <KeyRound className="h-5 w-5" />
                        Reset Password
                    </CardTitle>
                </CardHeader>

                <CardContent className="p-8">
                    <form onSubmit={handleSubmit} className="space-y-5" noValidate>
                        {error && (
                            <div className="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
                                {error}
                            </div>
                        )}

                        <div className="space-y-2">
                            <Label htmlFor="newPassword">New Password</Label>
                            <Input
                                id="newPassword"
                                type="password"
                                value={newPassword}
                                onChange={(e) => setNewPassword(e.target.value)}
                                autoComplete="new-password"
                            />
                            {validationErrors.newPassword && (
                                <p className="text-sm text-red-600">{validationErrors.newPassword}</p>
                            )}
                        </div>

                        <div className="space-y-2">
                            <Label htmlFor="confirmNewPassword">Confirm New Password</Label>
                            <Input
                                id="confirmNewPassword"
                                type="password"
                                value={confirmNewPassword}
                                onChange={(e) => setConfirmNewPassword(e.target.value)}
                                autoComplete="new-password"
                            />
                            {validationErrors.confirmNewPassword && (
                                <p className="text-sm text-red-600">{validationErrors.confirmNewPassword}</p>
                            )}
                        </div>

                        <Button
                            type="submit"
                            size="lg"
                            className="w-full bg-slate-700 hover:bg-slate-800 transition-colors cursor-pointer"
                            disabled={isSubmitting}
                        >
                            {isSubmitting ? 'Resetting…' : 'Reset Password'}
                        </Button>

                        <p className="text-center text-sm">
                            Return to{' '}
                            <Link
                                to="/"
                                className="text-slate-700 hover:text-slate-900 underline underline-offset-4"
                            >
                                Login Page
                            </Link>
                        </p>
                    </form>
                </CardContent>
            </Card>
        </div>
    );
}
