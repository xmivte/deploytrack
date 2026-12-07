import { useAuth } from '../auth/useAuth'

// Placeholder until stage 4 of lab 3.
export default function ProjectsPage() {
  const { user } = useAuth()

  return (
    <>
      <h1>Projects</h1>
      <p className="muted">Logged in as {user?.email} ({user?.role}).</p>
    </>
  )
}
