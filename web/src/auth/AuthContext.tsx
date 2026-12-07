import { useEffect, useState, type ReactNode } from 'react'
import { api, clearTokens, getRefreshToken, refreshTokens, saveTokens, setSessionExpiredHandler } from '../api/client'
import type { AuthResponse, User } from '../api/types'
import { AuthContext } from './useAuth'

// Keeps the logged in user for the whole app. Any component can read it with useAuth().
export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [restoring, setRestoring] = useState(getRefreshToken() != null)

  useEffect(() => {
    setSessionExpiredHandler(() => setUser(null))

    // After a reload only the refresh token is left, so exchange it for a new access token.
    if (getRefreshToken() != null) {
      refreshTokens()
        .then((tokens) => setUser(tokens.user))
        .catch(() => setUser(null))
        .finally(() => setRestoring(false))
    }
  }, [])

  async function login(email: string, password: string) {
    const tokens = await api<AuthResponse>('/api/auth/login', 'POST', { email, password })
    saveTokens(tokens)
    setUser(tokens.user)
  }

  // Registration does not return tokens, so the new user is logged in right after.
  async function register(email: string, password: string) {
    await api<User>('/api/auth/register', 'POST', { email, password })
    await login(email, password)
  }

  async function logout() {
    try {
      await api<void>('/api/auth/logout', 'POST', { refreshToken: getRefreshToken() })
    } catch {
      // The server could not revoke the tokens, for example because it is offline. The
      // browser still forgets them below, so the user is logged out on this device.
    }
    clearTokens()
    setUser(null)
  }

  return (
    <AuthContext.Provider value={{ user, restoring, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  )
}
