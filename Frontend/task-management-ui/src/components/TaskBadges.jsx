import { priorityLabel, statusLabel } from '../utils/taskMeta'

const STATUS_TONE = { Pending: 'pending', InProgress: 'progress', Completed: 'done' }

/** Status ka chhota nishaan (dabba) jo task slips jaisa dikhta hai. */
export function StatusMark({ status }) {
  return <span className={`status-mark status-mark-${STATUS_TONE[status] ?? 'pending'}`} aria-hidden="true" />
}

export function StatusBadge({ status }) {
  return (
    <span className={`status-badge status-${STATUS_TONE[status] ?? 'pending'}`}>
      <StatusMark status={status} />
      {statusLabel(status)}
    </span>
  )
}

/** Priority: teen chhoti bars, jitni zyada priority utni bhari hui. */
export function PriorityTag({ priority }) {
  const level = { Low: 1, Medium: 2, High: 3 }[priority] ?? 1
  return (
    <span className={`priority-tag priority-${String(priority).toLowerCase()}`}>
      <span className="priority-bars" aria-hidden="true">
        {[1, 2, 3].map((n) => (
          <span key={n} className={n <= level ? 'on' : undefined} />
        ))}
      </span>
      {priorityLabel(priority)}
    </span>
  )
}
