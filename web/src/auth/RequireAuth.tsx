import type { ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from './useAuth'

// Wraps pages that need a logged in user. Others are sent to the login page, which
// remembers where they wanted to go.
export default function RequireAuth({ children }: { children: ReactNode }) {
  const { user, restoring } = useAuth()
  const location = useLocation()

  if (restoring) {
    return <p className="muted">Loading...</p>
  }

  if (user == null) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  return children
}
