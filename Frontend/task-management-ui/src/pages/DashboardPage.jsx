import { useAuth } from '../context/useAuth'

/** Dashboard: task counts yahan Branch 2 (feature/frontend-tasks) mein aayenge. */
export default function DashboardPage() {
  const { user } = useAuth()

  return (
    <section>
      <h1>Dashboard</h1>
      <p className="muted">Welcome, {user?.fullName}! Task counts will appear here (coming in the next branch).</p>
    </section>
  )
}
