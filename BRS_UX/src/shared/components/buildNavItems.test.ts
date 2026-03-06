import { describe, it, expect } from 'vitest'
import { buildNavItems, ADMIN_NAV, PRODUCTION_NAV, CUSTOMER_NAV, USER_NAV, SIGN_OUT_NAV } from './buildNavItems'

describe('buildNavItems', () => {
  it('Admin role includes all admin nav links', () => {
    const labels = buildNavItems(['Admin'], false).map((i) => i.label)
    ADMIN_NAV.forEach(({ label }) => expect(labels).toContain(label))
  })

  it('Production role includes production nav links but not admin links', () => {
    const labels = buildNavItems(['Production'], false).map((i) => i.label)
    PRODUCTION_NAV.forEach(({ label }) => expect(labels).toContain(label))
    ADMIN_NAV.slice(1).forEach(({ label }) => expect(labels).not.toContain(label))
  })

  it('Customer role routes to customer nav', () => {
    const items = buildNavItems(['Customer'], false)
    CUSTOMER_NAV.forEach(({ to }) => expect(items.find((i) => i.to === to)).toBeTruthy())
  })

  it('Branch role routes to same nav as Customer', () => {
    const items = buildNavItems(['Branch'], false)
    CUSTOMER_NAV.forEach(({ to }) => expect(items.find((i) => i.to === to)).toBeTruthy())
  })

  it('User role routes to user nav', () => {
    const items = buildNavItems(['User'], false)
    USER_NAV.forEach(({ to }) => expect(items.find((i) => i.to === to)).toBeTruthy())
  })

  it('includes Edit Profile item when canEditProfile is true', () => {
    const items = buildNavItems(['User'], true)
    expect(items.find((i) => i.label === 'Edit Profile')).toBeTruthy()
  })

  it('excludes Edit Profile item when canEditProfile is false', () => {
    const items = buildNavItems(['User'], false)
    expect(items.find((i) => i.label === 'Edit Profile')).toBeFalsy()
  })

  it('always appends Sign Out as the last item', () => {
    const items = buildNavItems(['User'], false)
    expect(items[items.length - 1].label).toBe(SIGN_OUT_NAV.label)
  })
})
