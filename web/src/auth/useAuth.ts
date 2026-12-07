import { createContext, useContext } from 'react'
import type { User } from '../api/types'

export interface AuthState {
  user: User | null
  // True while a page reload is restoring the session from the stored refresh token.
  restoring: boolean
  login: (email: string, password: string) => Promise<void>
  register: (email: string, password: string) => Promise<void>
  logout: () => Promise<void>
}

export const AuthContext = createContext<AuthState | null>(null)

// Gives any component the logged in user and the login and logout functions.
export function useAuth(): AuthState {
  const auth = useContext(AuthContext)
  if (auth == null) {
    throw new Error('useAuth must be used inside AuthProvider.')
  }
  return auth
}
