import { Outlet } from 'react-router';
import { useAuth } from '@/auth/AuthContext';
import Navbar from './Navbar';

export default function AppShell() {
    const { isAuthenticated } = useAuth();

    return (
        <div className="min-h-screen flex flex-col bg-slate-50">
            {/* Header */}
            <header className="bg-white shadow-sm border-b border-slate-200">
                <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-3 flex items-center">
                    <div className="h-12 w-24 bg-contain bg-no-repeat bg-center" style={{ backgroundImage: "url('/logo.png')" }} />
                    <span className="ml-4 text-slate-600 text-sm font-medium">Badge Release</span>
                </div>
            </header>

            {/* Navigation */}
            {isAuthenticated && <Navbar />}

            {/* Main content */}
            <main className="flex-1">
                <Outlet />
            </main>

            {/* Footer */}
            <footer className="bg-white border-t border-slate-200 py-4">
                <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 text-center text-sm text-slate-500">
                    © {new Date().getFullYear()} IDS — Badge Release Store
                </div>
            </footer>
        </div>
    );
}
