export interface NavItem {
  label: string
  to?: string
  onClick?: () => void
}

export const ADMIN_NAV: NavItem[] = [
  { label: 'Home', to: '/admin' },
  { label: 'Bulk Upload', to: '/order/bulk-upload' },
  { label: 'Production', to: '/production' },
  { label: 'Reports', to: '/admin/reports' },
  { label: 'Maintenance', to: '/admin/maintenance' },
]

export const PRODUCTION_NAV: NavItem[] = [
  { label: 'Home', to: '/production' },
  { label: 'Indigo Master', to: '/production/indigo-orders' },
]

export const CUSTOMER_NAV: NavItem[] = [{ label: 'Home', to: '/customer' }]
export const USER_NAV: NavItem[] = [{ label: 'Home', to: '/user' }]
export const SIGN_OUT_NAV: NavItem = { label: 'Sign Out', to: '/auth/logout' }

export function buildNavItems(roles: string[], canEditProfile: boolean): NavItem[] {
  const items: NavItem[] = []

  if (roles.includes('Admin')) {
    items.push(...ADMIN_NAV)
  } else if (roles.includes('Production')) {
    items.push(...PRODUCTION_NAV)
  } else if (roles.includes('Customer') || roles.includes('Branch')) {
    items.push(...CUSTOMER_NAV)
  } else if (roles.includes('User')) {
    items.push(...USER_NAV)
  }

  if (canEditProfile) {
    items.push({ label: 'Edit Profile', onClick: () => {} })
  }

  items.push(SIGN_OUT_NAV)

  return items
}
