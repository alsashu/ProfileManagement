import { useCallback } from 'react'

export function useAuth() {
  const token = localStorage.getItem('token')
  const userStr = localStorage.getItem('user')
  const user = userStr ? JSON.parse(userStr) : null

  const logout = useCallback(() => {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    window.location.href = '/login'
  }, [])

  return { token, user, logout }
}
