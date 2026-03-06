import { describe, it, expect, vi, afterEach } from 'vitest'
import { getCurrentYear } from './date'

describe('getCurrentYear', () => {
  afterEach(() => {
    vi.useRealTimers()
  })

  it('returns the mocked year when date is faked', () => {
    vi.useFakeTimers()
    vi.setSystemTime(new Date('2030-06-15'))
    expect(getCurrentYear()).toBe(2030)
  })
})
