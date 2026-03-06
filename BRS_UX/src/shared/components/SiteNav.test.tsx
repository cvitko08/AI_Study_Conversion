import { describe, it, expect, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { SiteNav } from './SiteNav'
import { ADMIN_NAV, PRODUCTION_NAV, SIGN_OUT_NAV } from './buildNavItems'

vi.mock('@/auth/AuthContext', () => ({ useAuth: vi.fn() }))

import { useAuth } from '@/auth/AuthContext'
const mockUseAuth = useAuth as ReturnType<typeof vi.fn>

function renderNav(authOverrides = {}) {
  const defaults = {
    isAuthenticated: false,
    roles: [],
    user: null,
    login: vi.fn(),
    logout: vi.fn(),
  }
  mockUseAuth.mockReturnValue({ ...defaults, ...authOverrides })
  return render(
    <MemoryRouter>
      <SiteNav />
    </MemoryRouter>,
  )
}

describe('SiteNav — unauthenticated', () => {
  it('shows login banner instead of nav', () => {
    renderNav({ isAuthenticated: false })
    expect(screen.queryByRole('navigation')).not.toBeInTheDocument()
    expect(screen.getByRole('heading')).toBeInTheDocument()
  })

  it('shows default login message', () => {
    renderNav({ isAuthenticated: false })
    expect(screen.getByText(/welcome to the badge release store/i)).toBeInTheDocument()
  })

  it('shows custom loginMessage when prop is provided', () => {
    mockUseAuth.mockReturnValue({ isAuthenticated: false, roles: [], user: null })
    render(
      <MemoryRouter>
        <SiteNav loginMessage="Please log in to continue" />
      </MemoryRouter>,
    )
    expect(screen.getByText('Please log in to continue')).toBeInTheDocument()
  })
})

describe('SiteNav — authenticated', () => {
  it('shows nav element (not login banner)', () => {
    renderNav({ isAuthenticated: true, roles: ['User'], user: { firstName: 'Alice', canEditProfile: false } })
    expect(screen.getByRole('navigation')).toBeInTheDocument()
    expect(screen.queryByRole('heading')).not.toBeInTheDocument()
  })

  it('displays welcome greeting with firstName', () => {
    renderNav({ isAuthenticated: true, roles: ['User'], user: { firstName: 'Alice', canEditProfile: false } })
    expect(screen.getByText(/welcome, alice/i)).toBeInTheDocument()
  })

  it('shows Admin role links', () => {
    renderNav({ isAuthenticated: true, roles: ['Admin'], user: { firstName: 'Bob', canEditProfile: false } })
    ADMIN_NAV.forEach(({ label }) =>
      expect(screen.getByRole('link', { name: label })).toBeInTheDocument()
    )
  })

  it('shows Production role links and hides admin links', () => {
    renderNav({ isAuthenticated: true, roles: ['Production'], user: { firstName: 'Carol', canEditProfile: false } })
    PRODUCTION_NAV.forEach(({ label }) =>
      expect(screen.getByRole('link', { name: label })).toBeInTheDocument()
    )
    ADMIN_NAV.slice(1).forEach(({ label }) =>
      expect(screen.queryByRole('link', { name: label })).not.toBeInTheDocument()
    )
  })

  it('shows Edit Profile button when canEditProfile is true', () => {
    renderNav({ isAuthenticated: true, roles: ['User'], user: { firstName: 'Dave', canEditProfile: true } })
    expect(screen.getByRole('button', { name: 'Edit Profile' })).toBeInTheDocument()
  })

  it('hides Edit Profile button when canEditProfile is false', () => {
    renderNav({ isAuthenticated: true, roles: ['User'], user: { firstName: 'Eve', canEditProfile: false } })
    expect(screen.queryByRole('button', { name: 'Edit Profile' })).not.toBeInTheDocument()
  })

  it('always shows Sign Out link', () => {
    renderNav({ isAuthenticated: true, roles: ['Customer'], user: { firstName: 'Frank', canEditProfile: false } })
    expect(screen.getByRole('link', { name: SIGN_OUT_NAV.label })).toBeInTheDocument()
  })
})
