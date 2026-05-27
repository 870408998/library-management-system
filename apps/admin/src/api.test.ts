import { describe, expect, it } from 'vitest'
import { statusType } from './api'

describe('statusType', () => {
  it('maps workflow status to Element Plus tag types', () => {
    expect(statusType('Returned')).toBe('success')
    expect(statusType('Borrowed')).toBe('warning')
    expect(statusType('Overdue')).toBe('danger')
    expect(statusType('Archived')).toBe('info')
  })
})
