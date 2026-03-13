import { describe, it, expect, vi, beforeEach } from 'vitest'
import api from './api'
import { authService } from './authService'

// Note: api is mocked in each test file - tests use vi.mocked(api)

vi.mock('./api', () => ({
  default: {
    post: vi.fn(),
    get: vi.fn(),
  },
}))

describe('authService', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  describe('login', () => {
    it('calls api.post with correct endpoint and credentials', async () => {
      const mockResponse = { data: { token: 'jwt', user: { id: 1, username: 'admin', email: 'a@b.com', userType: 'Admin' } } }
      vi.mocked(api.post).mockResolvedValue(mockResponse)

      await authService.login({ username: 'admin', password: 'pass123' })

      expect(api.post).toHaveBeenCalledWith('/auth/login', { username: 'admin', password: 'pass123' })
    })

    it('returns login response on success', async () => {
      const data = { token: 'jwt-token', user: { id: 1, username: 'admin', email: 'a@b.com', userType: 'Admin' } }
      vi.mocked(api.post).mockResolvedValue({ data })

      const result = await authService.login({ username: 'admin', password: 'pass' })

      expect(result.data).toEqual(data)
    })

    it('propagates error on invalid credentials', async () => {
      vi.mocked(api.post).mockRejectedValue(new Error('Unauthorized'))

      await expect(authService.login({ username: 'x', password: 'y' })).rejects.toThrow()
    })
  })

  describe('register', () => {
    it('calls api.post with register data', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: {} })

      await authService.register({
        username: 'newuser',
        email: 'u@test.com',
        userIdentifier: 'U1',
        password: 'Pass@1',
        userType: 'User',
      })

      expect(api.post).toHaveBeenCalledWith('/auth/register', expect.objectContaining({
        username: 'newuser',
        email: 'u@test.com',
        userIdentifier: 'U1',
        password: 'Pass@1',
        userType: 'User',
      }))
    })
  })

  describe('forgotPassword', () => {
    it('calls api.post with email', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: { success: true } })

      await authService.forgotPassword('user@example.com')

      expect(api.post).toHaveBeenCalledWith('/auth/forgot-password', { email: 'user@example.com' })
    })
  })

  describe('resetPassword', () => {
    it('calls api.post with token and newPassword', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: { success: true } })

      await authService.resetPassword('reset-token', 'NewPass@1')

      expect(api.post).toHaveBeenCalledWith('/auth/reset-password', { token: 'reset-token', newPassword: 'NewPass@1' })
    })
  })
})
