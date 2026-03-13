import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import Login from './Login'
import { authService } from '../services/authService'

vi.mock('../services/authService', () => ({
  authService: {
    login: vi.fn(),
  },
}))

const renderLogin = () =>
  render(
    <MemoryRouter>
      <Login />
    </MemoryRouter>
  )

describe('Login', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders login form with username and password fields', () => {
    renderLogin()
    const inputs = document.querySelectorAll('input')
    expect(inputs.length).toBeGreaterThanOrEqual(2)
    expect(screen.getByRole('button', { name: /sign in/i })).toBeInTheDocument()
  })

  it('shows error on invalid credentials', async () => {
    vi.mocked(authService.login).mockRejectedValue({ response: { status: 401 } })
    const user = userEvent.setup()
    renderLogin()
    const [usernameInput, passwordInput] = document.querySelectorAll<HTMLInputElement>('input')

    await user.type(usernameInput, 'wrong')
    await user.type(passwordInput, 'wrong')
    await user.click(screen.getByRole('button', { name: /sign in/i }))

    await waitFor(() => {
      expect(screen.getByText(/invalid username or password/i)).toBeInTheDocument()
    })
  })

  it('shows access denied message on 403', async () => {
    vi.mocked(authService.login).mockRejectedValue({
      response: { status: 403, data: { error: 'Access denied. UMS is restricted to Admin and Super Admin users.' } },
    })
    const user = userEvent.setup()
    renderLogin()
    const [usernameInput, passwordInput] = document.querySelectorAll<HTMLInputElement>('input')

    await user.type(usernameInput, 'user')
    await user.type(passwordInput, 'pass')
    await user.click(screen.getByRole('button', { name: /sign in/i }))

    await waitFor(() => {
      expect(screen.getByText(/access denied/i)).toBeInTheDocument()
    })
  })

  it('disables button while loading', async () => {
    vi.mocked(authService.login).mockImplementation(() => new Promise(() => {}))
    const user = userEvent.setup()
    renderLogin()
    const [usernameInput, passwordInput] = document.querySelectorAll<HTMLInputElement>('input')

    await user.type(usernameInput, 'admin')
    await user.type(passwordInput, 'pass')
    await user.click(screen.getByRole('button', { name: /sign in/i }))

    expect(screen.getByRole('button', { name: /signing in/i })).toBeDisabled()
  })
})
