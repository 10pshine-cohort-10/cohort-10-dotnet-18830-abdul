import { Link } from 'react-router-dom'

/** Ghalat address par ye page. */
export default function NotFoundPage() {
  return (
    <div className="not-found">
      <p className="not-found-code">404</p>
      <h1>This page doesn't exist</h1>
      <p className="muted">Check the address, or head back to your dashboard.</p>
      <Link className="btn btn-primary" to="/dashboard">
        Back to dashboard
      </Link>
    </div>
  )
}
