import { NavLink } from 'react-router-dom'
import { useAuth } from '@/auth/AuthContext'
import { buildNavItems, type NavItem } from './buildNavItems'

const DEFAULT_LOGIN_MESSAGE = 'Welcome to the Badge Release Store'

interface SiteNavProps {
  loginMessage?: string
}

export function SiteNav({ loginMessage = DEFAULT_LOGIN_MESSAGE }: SiteNavProps) {
  const { isAuthenticated, roles, user } = useAuth()

  if (!isAuthenticated) {
    return (
      <div className="bg-brs-header-login shadow-[0_3px_8px_black] min-h-[90px]">
        <div className="mx-auto flex items-center justify-center h-[90px]">
          <h2 className="text-white text-center">{loginMessage}</h2>
        </div>
      </div>
    )
  }

  const navItems = buildNavItems(roles, user?.canEditProfile ?? false)

  return (
    <nav className="bg-brs-header min-h-[25px]">
      <div className="mx-auto flex items-center">
        <ul className="flex gap-x-1">
          {navItems.map((item: NavItem) =>
            item.to ? (
              <li key={item.label}>
                <NavLink
                  to={item.to}
                  className={({ isActive }) =>
                    `px-2 py-1 text-sm text-white ${isActive ? 'underline bg-white/20' : 'hover:bg-white/10'}`
                  }
                >
                  {item.label}
                </NavLink>
              </li>
            ) : (
              <li key={item.label}>
                <button
                  onClick={item.onClick}
                  className="px-2 py-1 text-sm text-white hover:bg-white/10"
                >
                  {item.label}
                </button>
              </li>
            ),
          )}
        </ul>
        {user?.firstName && (
          <span className="ml-auto text-sm text-white mr-2.5">
            Welcome, {user.firstName}
          </span>
        )}
      </div>
    </nav>
  )
}
