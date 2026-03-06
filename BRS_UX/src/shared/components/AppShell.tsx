import type { ReactNode } from 'react'
import { SiteHeader } from './SiteHeader'
import { SiteNav } from './SiteNav'
import { SiteFooter } from './SiteFooter'

interface AppShellProps {
  children: ReactNode
}

export function AppShell({ children }: AppShellProps) {
  return (
    <div className="min-h-screen flex flex-col bg-brs-background font-sans text-sm">
      <SiteHeader logoUrl="/images/login-logo.png" />
      <SiteNav />
      <main className="mx-auto w-full flex-1 py-4">{children}</main>
      <SiteFooter />
    </div>
  )
}
