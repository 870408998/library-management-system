import { describe, expect, it } from 'vitest'
import { availabilityText } from './api'

describe('availabilityText', () => {
  it('shows clear borrowing availability for readers', () => {
    expect(availabilityText({ availableCopies: 3 })).toBe('可借 3 本')
    expect(availabilityText({ availableCopies: 0 })).toBe('当前需预约')
  })
})
