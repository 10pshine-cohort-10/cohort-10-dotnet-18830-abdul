import { Link } from 'react-router-dom'
import { useAuth } from '../context/useAuth'

function greeting() {
  const hour = new Date().getHours()
  if (hour < 12) return 'Good morning'
  if (hour < 17) return 'Good afternoon'
  return 'Good evening'
}

/** Dashboard: task counts Branch 2 (feature/frontend-tasks) mein yahan aayenge. */
export default function DashboardPage() {
  const { user } = useAuth()
  const firstName = user?.fullName?.split(' ')[0] ?? ''

  return (
    <section>
      <p className="page-date">
        {new Date().toLocaleDateString(undefined, { weekday: 'long', day: 'numeric', month: 'long' })}
      </p>
      <h1 className="page-title">
        {greeting()}, {firstName}
      </h1>
      <p className="muted">Here is where your pending, in-progress and completed task counts will live.</p>

      <div className="empty-state">
        <p>Your task overview is on its way.</p>
        <Link className="btn btn-primary" to="/tasks">
          Go to tasks
        </Link>
      </div>
    </section>
  )
}
