import { useEffect, useRef, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { getErrorMessage } from '../api/errors'
import { deleteTask, getTask, updateTaskStatus } from '../api/tasksApi'
import Icon from '../components/Icon'
import { PriorityTag, StatusBadge } from '../components/TaskBadges'
import { useAuth } from '../context/useAuth'
import { useApiData } from '../hooks/useApiData'
import { useSessionVersion } from '../hooks/useSessionVersion'
import { STATUSES, formatDateTime, formatDueDate, isOverdue } from '../utils/taskMeta'

/** Task Detail: poori maloomat, status jaldi badalna, Edit aur Delete. */
export default function TaskDetailPage() {
  const { id } = useParams()
  const { user, isAdmin } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const sessionVersion = useSessionVersion()
  const taskData = useApiData(() => getTask(id), `task:${id}`)
  // Status badalne ke baad server ka naya jawab. Sirf isi session + isi task ke liye maana jata hai.
  const scope = `${sessionVersion}:${id}`
  const [override, setOverride] = useState(null)
  const scopeRef = useRef(scope)
  useEffect(() => {
    scopeRef.current = scope
  })
  const [actionError, setActionError] = useState('')
  const [busy, setBusy] = useState(false)
  const [confirmingDelete, setConfirmingDelete] = useState(false)

  const task = override?.scope === scope ? override.task : taskData.data
  const flash = location.state?.flash

  if (taskData.error) {
    return (
      <section>
        <Link to="/tasks" className="back-link">
          ← All tasks
        </Link>
        <div className="alert alert-error" role="alert">
          {taskData.error}
        </div>
      </section>
    )
  }
  if (!task) return <p className="muted">Loading task…</p>

  const canDelete = isAdmin || task.createdByUserId === user?.id

  const changeStatus = async (status) => {
    if (status === task.status || busy) return
    const scopeAtStart = scope
    setBusy(true)
    setActionError('')
    try {
      // PATCH sirf status badalta hai: title, assignee, due date server par jaisi hain waisi rehti hain
      const updated = await updateTaskStatus(task.id, status)
      if (scopeRef.current === scopeAtStart) setOverride({ scope: scopeAtStart, task: updated })
    } catch (err) {
      if (scopeRef.current === scopeAtStart) setActionError(getErrorMessage(err, 'Could not update the status.'))
    } finally {
      setBusy(false)
    }
  }

  const handleDelete = async () => {
    setBusy(true)
    setActionError('')
    try {
      await deleteTask(task.id)
      navigate('/tasks', { replace: true, state: { flash: `Task "${task.title}" deleted.` } })
    } catch (err) {
      setActionError(getErrorMessage(err, 'Could not delete the task.'))
      setBusy(false)
      setConfirmingDelete(false)
    }
  }

  const overdue = isOverdue(task)

  return (
    <section className="task-detail">
      <Link to="/tasks" className="back-link">
        ← All tasks
      </Link>

      {flash && (
        <div className="alert alert-success" role="status">
          {flash}
        </div>
      )}
      {actionError && (
        <div className="alert alert-error" role="alert">
          {actionError}
        </div>
      )}

      <article className="detail-card">
        <header className="detail-header">
          <div className="detail-tags">
            <StatusBadge status={task.status} />
            <PriorityTag priority={task.priority} />
            {task.categoryName && <span className="category-chip">{task.categoryName}</span>}
            {overdue && <span className="overdue-chip">Overdue</span>}
          </div>
          <h1 className={task.status === 'Completed' ? 'is-done' : undefined}>{task.title}</h1>
        </header>

        <div className="detail-body">
          <div className="detail-description">
            <h2>Description</h2>
            {task.description ? <p>{task.description}</p> : <p className="muted">No description.</p>}
          </div>

          <dl className="detail-meta">
            <div>
              <dt>Due date</dt>
              <dd className={overdue ? 'due-overdue' : undefined}>
                {task.dueDate ? formatDueDate(task.dueDate) : 'No due date'}
              </dd>
            </div>
            <div>
              <dt>Assigned to</dt>
              <dd>{task.assignedToUserName ?? 'Unassigned'}</dd>
            </div>
            <div>
              <dt>Created by</dt>
              <dd>{task.createdByUserName ?? '—'}</dd>
            </div>
            <div>
              <dt>Created</dt>
              <dd>{formatDateTime(task.createdAt)}</dd>
            </div>
            {task.updatedAt && (
              <div>
                <dt>Last updated</dt>
                <dd>{formatDateTime(task.updatedAt)}</dd>
              </div>
            )}
          </dl>
        </div>

        <div className="detail-status">
          <span className="detail-status-label" id="status-switch-label">
            Move to
          </span>
          <div className="segmented" role="group" aria-labelledby="status-switch-label">
            {STATUSES.map((s) => (
              <button
                key={s.value}
                type="button"
                className={task.status === s.value ? 'active' : undefined}
                aria-pressed={task.status === s.value}
                disabled={busy}
                onClick={() => changeStatus(s.value)}
              >
                {s.label}
              </button>
            ))}
          </div>
        </div>

        <footer className="detail-actions">
          <Link to={`/tasks/${task.id}/edit`} className="btn btn-primary">
            Edit task
          </Link>
          {canDelete &&
            (confirmingDelete ? (
              <span className="confirm-delete">
                <span>Delete this task for good?</span>
                <button type="button" className="btn btn-danger" disabled={busy} onClick={handleDelete}>
                  {busy && <span className="spinner" aria-hidden="true" />}
                  Yes, delete
                </button>
                <button type="button" className="btn btn-ghost" disabled={busy} onClick={() => setConfirmingDelete(false)}>
                  Keep it
                </button>
              </span>
            ) : (
              <button type="button" className="btn btn-outline-danger" onClick={() => setConfirmingDelete(true)}>
                <Icon name="trash" size={16} /> Delete
              </button>
            ))}
        </footer>
      </article>
    </section>
  )
}
