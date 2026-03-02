import { Link, useLocation, Navigate } from 'react-router';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { CheckCircle } from 'lucide-react';

export default function ForgotPasswordSuccess() {
    const location = useLocation();
    const emailAddress = (location.state as { emailAddress?: string })?.emailAddress;

    if (!emailAddress) {
        return <Navigate to="/" replace />;
    }

    return (
        <div className="min-h-screen bg-gradient-to-b from-white to-slate-100 flex items-center justify-center p-4">
            <Card className="w-full max-w-md shadow-xl">
                <CardHeader className="bg-emerald-700 text-white rounded-t-xl px-6 py-5">
                    <CardTitle className="flex items-center gap-3 text-lg font-semibold">
                        <CheckCircle className="h-5 w-5" />
                        Password Help
                    </CardTitle>
                </CardHeader>

                <CardContent className="p-8 space-y-4 text-center">
                    <p className="text-slate-700">
                        Your login information was e-mailed to your e-mail account. Please check your
                        e-mail account:
                    </p>
                    <p className="font-semibold text-slate-900">{emailAddress}</p>
                    <p className="text-sm pt-2">
                        Return to{' '}
                        <Link
                            to="/"
                            className="text-slate-700 hover:text-slate-900 underline underline-offset-4"
                        >
                            Login Page
                        </Link>
                    </p>
                </CardContent>
            </Card>
        </div>
    );
}
