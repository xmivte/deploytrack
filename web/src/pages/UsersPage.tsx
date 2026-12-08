import { useEffect, useState } from 'react'
import { api, ApiError } from '../api/client'
import type { User, UserRole } from '../api/types'
import { useAuth } from '../auth/useAuth'

const roles: UserRole[] = ['Developer', 'ReleaseManager', 'Admin']

// Admin only: lists every user and lets the admin change their role.
export default function UsersPage() {
  const { user: currentUser } = useAuth()
  const [users, setUsers] = useState<User[]>([])
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')

  useEffect(() => {
    api<User[]>('/api/users')
      .then(setUsers)
      .catch((err) => setError(err instanceof ApiError ? err.message : 'Could not reach the server.'))
  }, [])

  async function changeRole(target: User, role: UserRole) {
    setError('')
    setMessage('')
    try {
      const updated = await api<User>(`/api/users/${target.id}/role`, 'PUT', { role })
      setUsers(users.map((u) => (u.id === updated.id ? updated : u)))
      setMessage(`${updated.email} is now ${updated.role}. The change applies at their next login or token refresh.`)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
    }
  }

  return (
    <>
      <div className="page-header">
        <h1>Users</h1>
      </div>

      {error && <p className="form-error">{error}</p>}
      {message && <p className="form-success">{message}</p>}

      <div className="table-wrap">
        <table className="table table-compact">
          <thead>
            <tr>
              <th>Email</th>
              <th className="hide-on-mobile">Registered</th>
              <th>Role</th>
            </tr>
          </thead>
          <tbody>
            {users.map((u) => (
              <tr key={u.id}>
                <td>{u.email}</td>
                <td className="muted hide-on-mobile">{new Date(u.createdAt).toLocaleDateString()}</td>
                <td>
                  {/* An admin cannot change their own role; the API refuses it too. */}
                  <select aria-label={`Role of ${u.email}`} className="role-select" value={u.role}
                    disabled={u.id === currentUser?.id}
                    onChange={(e) => changeRole(u, e.target.value as UserRole)}>
                    {roles.map((r) => <option key={r} value={r}>{r}</option>)}
                  </select>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  )
}
