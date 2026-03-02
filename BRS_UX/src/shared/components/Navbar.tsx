import { Link } from 'react-router';
import { useAuth } from '@/auth/AuthContext';
import { Button } from '@/components/ui/button';
import { Separator } from '@/components/ui/separator';
import {
    Home,
    Upload,
    Factory,
    BarChart3,
    Wrench,
    Printer,
    UserPen,
    LogOut,
} from 'lucide-react';

interface NavItem {
    label: string;
    to: string;
    icon: React.ReactNode;
}

function getNavItems(roles: string[]): NavItem[] {
    if (roles.includes('Admin')) {
        return [
            { label: 'Home', to: '/admin', icon: <Home className="h-4 w-4" /> },
            { label: 'Bulk Upload', to: '/orders/bulk-upload', icon: <Upload className="h-4 w-4" /> },
            { label: 'Production', to: '/production', icon: <Factory className="h-4 w-4" /> },
            { label: 'Reports', to: '/admin/reports', icon: <BarChart3 className="h-4 w-4" /> },
            { label: 'Maintenance', to: '/admin/maintenance', icon: <Wrench className="h-4 w-4" /> },
        ];
    }

    if (roles.includes('Production')) {
        return [
            { label: 'Home', to: '/production', icon: <Home className="h-4 w-4" /> },
            { label: 'Indigo Master', to: '/production/indigo-orders', icon: <Printer className="h-4 w-4" /> },
        ];
    }

    if (roles.includes('Customer') || roles.includes('Branch')) {
        return [{ label: 'Home', to: '/customer', icon: <Home className="h-4 w-4" /> }];
    }

    if (roles.includes('User')) {
        return [{ label: 'Home', to: '/user', icon: <Home className="h-4 w-4" /> }];
    }

    return [];
}

export default function Navbar() {
    const { user, logout } = useAuth();
    if (!user) return null;

    const navItems = getNavItems(user.roles);

    return (
        <nav className="bg-slate-800 text-white shadow-md">
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                <div className="flex items-center justify-between h-14">
                    {/* Left nav links */}
                    <div className="flex items-center gap-1">
                        {navItems.map((item) => (
                            <Link
                                key={item.to}
                                to={item.to}
                                className="flex items-center gap-2 px-3 py-2 rounded-md text-sm font-medium text-slate-200 hover:text-white hover:bg-slate-700 transition-colors"
                            >
                                {item.icon}
                                {item.label}
                            </Link>
                        ))}
                    </div>

                    {/* Right actions */}
                    <div className="flex items-center gap-2">
                        <span className="text-sm text-slate-300 mr-2">
                            Welcome, <span className="font-medium text-white">{user.userName}</span>
                        </span>

                        <Separator orientation="vertical" className="h-6 bg-slate-600" />

                        {user.canEditProfile && (
                            <Link
                                to="/edit-profile"
                                className="flex items-center gap-2 px-3 py-2 rounded-md text-sm font-medium text-slate-200 hover:text-white hover:bg-slate-700 transition-colors"
                            >
                                <UserPen className="h-4 w-4" />
                                Edit Profile
                            </Link>
                        )}

                        <Button
                            variant="ghost"
                            size="sm"
                            onClick={logout}
                            className="text-slate-200 hover:text-white hover:bg-slate-700 cursor-pointer"
                        >
                            <LogOut className="h-4 w-4 mr-2" />
                            Sign Out
                        </Button>
                    </div>
                </div>
            </div>
        </nav>
    );
}
