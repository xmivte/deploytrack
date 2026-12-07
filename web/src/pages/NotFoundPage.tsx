import { Link } from 'react-router-dom'

export default function NotFoundPage() {
  return (
    <>
      <h1>Page not found</h1>
      <p className="muted">
        The address does not exist. <Link to="/">Go to the start page</Link>.
      </p>
    </>
  )
}
