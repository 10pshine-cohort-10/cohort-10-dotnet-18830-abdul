import { Link } from 'react-router-dom'
import { getDashboardSummary, getTasks } from '../api/tasksApi'
import Icon from '../components/Icon'
import { PriorityTag, StatusMark } from '../components/TaskBadges'
import { useAuth } from '../context/useAuth'
import { useApiData } from '../hooks/useApiData'
import { dateOnly, formatDueDate, isDueToday, isOverdue } from '../utils/taskMeta'

function greeting() {
  const hour = new Date().getHours()
  if (hour < 12) return 'Good morning'
  if (hour < 17) return 'Good afternoon'
  return 'Good evening'
}

const STATUS_PARTS = [
  { key: 'pendingCount', status: 'Pending', label: 'Pending', tone: 'pending' },
  { key: 'inProgressCount', status: 'InProgress', label: 'In progress', tone: 'progress' },
  { key: 'completedCount', status: 'Completed', label: 'Completed', tone: 'done' },
]

/** Jo kaam baqi hain, un mein se sab se pehle due hone wale (bina due date wale aakhir mein). */
function nextUp(tasks) {
  return tasks
    .filter((t) => t.status !== 'Completed')
    .sort((a, b) => {
      const da = dateOnly(a.dueDate) || '9999-12-31'
      const db = dateOnly(b.dueDate) || '9999-12-31'
      return da.localeCompare(db)
    })
    .slice(0, 5)
}

/** Dashboard: Pending / In progress / Completed ki ginti (Admin ko sab ki), aur agle kaam. */
export default function DashboardPage() {
  const { user, isAdmin } = useAuth()
  const firstName = user?.fullName?.split(' ')[0] ?? ''
  const summary = useApiData(getDashboardSummary, `summary:${user?.id}`)
  const tasks = useApiData(() => getTasks({}), `dash-tasks:${user?.id}`)

  const s = summary.data
  const total = s?.totalTasks ?? 0
  const upcoming = tasks.data ? nextUp(tasks.data) : []

  return (
    <section className="dashboard">
      <header className="page-header">
        <div>
          <p className="page-date">
            {new Date().toLocaleDateString(undefined, { weekday: 'long', day: 'numeric', month: 'long' })}
          </p>
          <h1 className="page-title">
            {greeting()}, {firstName}
          </h1>
          <p className="muted">
            {isAdmin ? 'Here is where every task across the team stands.' : 'Here is where your tasks stand.'}
          </p>
        </div>
        <Link to="/tasks/new" className="btn btn-primary">
          New task
        </Link>
      </header>

      {summary.error && (
        <div className="alert alert-error" role="alert">
          {summary.error}
        </div>
      )}

      {summary.loading && !s && <p className="muted">Loading your overview…</p>}

      {s && (
        <div className="overview">
          <div className="overview-head">
            <h2>{isAdmin ? 'All tasks' : 'My tasks'}</h2>
            <span className="overview-total">
              {s.completedCount} of {total} completed
            </span>
          </div>

          <div className="status-bar" role="img" aria-label={`${s.pendingCount} pending, ${s.inProgressCount} in progress, ${s.completedCount} completed`}>
            {total === 0 ? (
              <span className="status-bar-empty" />
            ) : (
              STATUS_PARTS.map((part) =>
                s[part.key] > 0 ? (
                  <span
                    key={part.key}
                    className={`status-bar-${part.tone}`}
                    style={{ flexGrow: s[part.key] }}
                  />
                ) : null,
              )
            )}
          </div>

          <div className="status-counts">
            {STATUS_PARTS.map((part) => (
              <Link key={part.key} to={`/tasks?status=${part.status}`} className={`status-count tone-${part.tone}`}>
                <span className="status-count-label">
                  <span className={`legend-dot dot-${part.tone}`} />
                  {part.label}
                </span>
                <span className="status-count-value">{s[part.key]}</span>
              </Link>
            ))}
            <Link
              to="/tasks"
              className={`status-count tone-overdue ${s.overdueCount > 0 ? 'has-overdue' : ''}`}
            >
              <span className="status-count-label">Overdue</span>
              <span className="status-count-value">{s.overdueCount}</span>
            </Link>
          </div>
        </div>
      )}

      <div className="next-up">
        <div className="section-head">
          <h2>Next up</h2>
          <Link to="/tasks">View all tasks</Link>
        </div>

        {tasks.error && <p className="field-error">{tasks.error}</p>}
        {tasks.loading && !tasks.data && <p className="muted">Loading tasks…</p>}

        {tasks.data && upcoming.length === 0 && (
          <div className="empty-state">
            <p>{tasks.data.length === 0 ? 'No tasks yet.' : 'Everything is done. Nice work.'}</p>
            <Link className="btn btn-primary" to="/tasks/new">
              Add a task
            </Link>
          </div>
        )}

        {upcoming.length > 0 && (
          <ul className="next-list">
            {upcoming.map((task) => (
              <li key={task.id}>
                <Link to={`/tasks/${task.id}`} className="next-item">
                  <StatusMark status={task.status} />
                  <span className="next-title">{task.title}</span>
                  <PriorityTag priority={task.priority} />
                  <span
                    className={`due ${isOverdue(task) ? 'due-overdue' : ''} ${isDueToday(task) ? 'due-today' : ''}`}
                  >
                    {task.dueDate ? (
                      <>
                        <Icon name="calendar" size={14} />
                        {isDueToday(task) ? 'Today' : formatDueDate(task.dueDate)}
                      </>
                    ) : (
                      'No due date'
                    )}
                  </span>
                </Link>
              </li>
            ))}
          </ul>
        )}
      </div>
    </section>
  )
}
