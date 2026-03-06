import { describe, it, expect, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { SiteFooter } from './SiteFooter'

vi.mock('@/shared/utils/date', () => ({
  getCurrentYear: () => 2025,
}))

describe('SiteFooter', () => {
  it('renders copyrightMessage when provided', () => {
    render(<SiteFooter copyrightMessage="Acme Corp. All rights reserved." />)
    expect(screen.getByText(/Acme Corp/)).toBeInTheDocument()
  })

  it('omits copyrightMessage text when prop is not provided', () => {
    render(<SiteFooter />)
    expect(screen.queryByText(/Acme Corp/)).not.toBeInTheDocument()
  })
})
