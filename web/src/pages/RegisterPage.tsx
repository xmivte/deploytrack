import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import { useAuth } from '../auth/useAuth'
import Field from '../components/Field'

export default function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [repeat, setRepeat] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({})
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError('')
    setFieldErrors({})

    // Checked here because the API only receives one password.
    if (password !== repeat) {
      setFieldErrors({ repeat: 'The passwords do not match.' })
      return
    }

    setSubmitting(true)
    try {
      await register(email, password)
      navigate('/projects', { replace: true })
    } catch (err) {
      if (err instanceof ApiError && err.status === 422) {
        // Show the first message the API gave for each field under that field.
        const messages: Record<string, string> = {}
        for (const [field, list] of Object.entries(err.fieldErrors)) {
          messages[field] = list[0]
        }
        setFieldErrors(messages)
      } else {
        setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
      }
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-box">
      <h1>Register</h1>
      <form className="form" onSubmit={handleSubmit}>
        <Field label="Email" htmlFor="email" error={fieldErrors.email}>
          <input id="email" type="email" required autoComplete="email"
            value={email} onChange={(e) => setEmail(e.target.value)} />
        </Field>
        <Field label="Password (at least 8 characters)" htmlFor="password" error={fieldErrors.password}>
          <input id="password" type="password" required minLength={8} autoComplete="new-password"
            value={password} onChange={(e) => setPassword(e.target.value)} />
        </Field>
        <Field label="Repeat password" htmlFor="repeat" error={fieldErrors.repeat}>
          <input id="repeat" type="password" required autoComplete="new-password"
            value={repeat} onChange={(e) => setRepeat(e.target.value)} />
        </Field>

        {error && <p className="form-error">{error}</p>}

        <button type="submit" className="button button-primary" disabled={submitting}>
          {submitting ? 'Creating account...' : 'Register'}
        </button>
      </form>
      <p className="switch">Already registered? <Link to="/login">Log in</Link></p>
    </div>
  )
}
