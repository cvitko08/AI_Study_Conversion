import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router';
import { forgotPasswordApi } from './auth.api';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Button } from '@/components/ui/button';
import { Mail } from 'lucide-react';

export default function ForgotPasswordForm() {
    const navigate = useNavigate();
    const [emailAddress, setEmailAddress] = useState('');
    const [error, setError] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);

    async function handleSubmit(e: FormEvent) {
        e.preventDefault();
        setError('');
        if (!emailAddress.trim()) {
            setError('Email address is required.');
            return;
        }

        setIsSubmitting(true);
        try {
            await forgotPasswordApi({ emailAddress });
            navigate('/forgot-password/success', { state: { emailAddress } });
        } catch (err: unknown) {
            const apiError = err as { message?: string };
            setError(apiError?.message ?? 'Could not find account.');
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="min-h-screen bg-gradient-to-b from-white to-slate-100 flex items-center justify-center p-4">
            <Card className="w-full max-w-md shadow-xl">
                <CardHeader className="bg-slate-700 text-white rounded-t-xl px-6 py-5">
                    <CardTitle className="flex items-center gap-3 text-lg font-semibold">
                        <Mail className="h-5 w-5" />
                        Forgot Username / Password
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
                            <Label htmlFor="emailAddress">Email Address</Label>
                            <Input
                                id="emailAddress"
                                type="email"
                                required
                                placeholder="Email Address"
                                value={emailAddress}
                                onChange={(e) => setEmailAddress(e.target.value)}
                                autoComplete="email"
                            />
                        </div>

                        <p className="text-sm text-slate-500">
                            * If you need assistance, please call your distributor.
                        </p>

                        <Button
                            type="submit"
                            size="lg"
                            className="w-full bg-slate-700 hover:bg-slate-800 transition-colors cursor-pointer"
                            disabled={isSubmitting}
                        >
                            {isSubmitting ? 'Submitting…' : 'Submit'}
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
