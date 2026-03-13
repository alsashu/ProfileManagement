import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest'
import { renderHook } from '@testing-library/react'
import { useAuth } from './useAuth'

describe('useAuth', () => {
  const originalLocalStorage = window.localStorage

  beforeEach(() => {
    Object.defineProperty(window, 'localStorage', {
      value: {
        getItem: vi.fn(),
        setItem: vi.fn(),
        removeItem: vi.fn(),
      },
      writable: true,
    })
    vi.mocked(window.localStorage.getItem).mockReturnValue(null)
  })

  afterEach(() => {
    Object.defineProperty(window, 'localStorage', { value: originalLocalStorage })
  })

  it('returns null user when no token in localStorage', () => {
    vi.mocked(window.localStorage.getItem).mockImplementation((key) =>
      key === 'token' ? null : null
    )

    const { result } = renderHook(() => useAuth())

    expect(result.current.user).toBeNull()
    expect(result.current.token).toBeNull()
  })

  it('returns user when token and user are in localStorage', () => {
    const user = { id: 1, username: 'admin', email: 'a@b.com', userType: 'Admin' }
    vi.mocked(window.localStorage.getItem).mockImplementation((key) => {
      if (key === 'token') return 'jwt-token'
      if (key === 'user') return JSON.stringify(user)
      return null
    })

    const { result } = renderHook(() => useAuth())

    expect(result.current.token).toBe('jwt-token')
    expect(result.current.user).toEqual(user)
  })

  it('logout removes token and user from localStorage', () => {
    const removeItem = vi.mocked(window.localStorage.removeItem)
    const mockLocation = { href: '', assign: vi.fn(), replace: vi.fn() }
    Object.defineProperty(window, 'location', { value: mockLocation, writable: true })

    const { result } = renderHook(() => useAuth())
    result.current.logout()

    expect(removeItem).toHaveBeenCalledWith('token')
    expect(removeItem).toHaveBeenCalledWith('user')
    expect(mockLocation.href).toBe('/login')
  })
})
