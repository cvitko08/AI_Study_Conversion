import { BrowserRouter, Routes, Route } from 'react-router';
import { AuthProvider } from '@/auth/AuthContext';
import AppShell from '@/shared/components/AppShell';
import ProtectedRoute from '@/shared/components/ProtectedRoute';
import LoginForm from '@/auth/LoginForm';
import ForgotPasswordForm from '@/auth/ForgotPasswordForm';
import ForgotPasswordSuccess from '@/auth/ForgotPasswordSuccess';
import ResetPasswordForm from '@/auth/ResetPasswordForm';

/* Placeholder dashboard components — will be replaced with real implementations */
function DashboardPlaceholder({ title }: { title: string }) {
  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 className="text-2xl font-bold text-slate-900">{title}</h1>
      <p className="mt-2 text-slate-500">This page is under construction.</p>
    </div>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route element={<AppShell />}>
            {/* Public routes */}
            <Route path="/" element={<LoginForm />} />
            <Route path="/forgot-password" element={<ForgotPasswordForm />} />
            <Route path="/forgot-password/success" element={<ForgotPasswordSuccess />} />
            <Route path="/reset-password" element={<ResetPasswordForm />} />

            {/* Protected routes — Admin */}
            <Route
              path="/admin"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <DashboardPlaceholder title="Admin Dashboard" />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/reports"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <DashboardPlaceholder title="Reports" />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/maintenance"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <DashboardPlaceholder title="Maintenance" />
                </ProtectedRoute>
              }
            />

            {/* Protected routes — Production */}
            <Route
              path="/production"
              element={
                <ProtectedRoute allowedRoles={['Admin', 'Production']}>
                  <DashboardPlaceholder title="Production Dashboard" />
                </ProtectedRoute>
              }
            />
            <Route
              path="/production/indigo-orders"
              element={
                <ProtectedRoute allowedRoles={['Admin', 'Production']}>
                  <DashboardPlaceholder title="Indigo Orders" />
                </ProtectedRoute>
              }
            />

            {/* Protected routes — Customer/Branch */}
            <Route
              path="/customer"
              element={
                <ProtectedRoute allowedRoles={['Admin', 'Customer', 'Branch']}>
                  <DashboardPlaceholder title="Customer Dashboard" />
                </ProtectedRoute>
              }
            />

            {/* Protected routes — User */}
            <Route
              path="/user"
              element={
                <ProtectedRoute allowedRoles={['Admin', 'User']}>
                  <DashboardPlaceholder title="User Dashboard" />
                </ProtectedRoute>
              }
            />

            {/* Protected routes — Orders */}
            <Route
              path="/orders/bulk-upload"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <DashboardPlaceholder title="Bulk Upload" />
                </ProtectedRoute>
              }
            />
          </Route>
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}
