import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import { SiteHeader } from './SiteHeader'

describe('SiteHeader', () => {
  it('renders logo img when logoUrl is provided', () => {
    render(<SiteHeader logoUrl="/logo.png" />)
    expect(screen.getByRole('img', { name: /logo/i })).toBeInTheDocument()
  })

  it('renders no img when logoUrl is omitted', () => {
    render(<SiteHeader />)
    expect(screen.queryByRole('img')).not.toBeInTheDocument()
  })

  it('renders message text when message prop is provided', () => {
    render(<SiteHeader message="Badge Release Store" />)
    expect(screen.getByText('Badge Release Store')).toBeInTheDocument()
  })

  it('renders no message text when message prop is omitted', () => {
    render(<SiteHeader />)
    expect(screen.queryByText('Badge Release Store')).not.toBeInTheDocument()
  })
})
