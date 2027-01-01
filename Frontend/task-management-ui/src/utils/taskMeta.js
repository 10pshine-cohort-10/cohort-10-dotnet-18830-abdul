/** Task ke status/priority ke labels aur tareekh ke chhote helpers. */

export const STATUSES = [
  { value: 'Pending', label: 'Pending' },
  { value: 'InProgress', label: 'In progress' },
  { value: 'Completed', label: 'Completed' },
]

export const PRIORITIES = [
  { value: 'High', label: 'High' },
  { value: 'Medium', label: 'Medium' },
  { value: 'Low', label: 'Low' },
]

export function statusLabel(value) {
  return STATUSES.find((s) => s.value === value)?.label ?? value
}

export function priorityLabel(value) {
  return PRIORITIES.find((p) => p.value === value)?.label ?? value
}

function pad(n) {
  return String(n).padStart(2, '0')
}

/** Aaj ki tareekh "YYYY-MM-DD" (user ke apne time zone mein), date input ke liye. */
export function todayISO() {
  const d = new Date()
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

/**
 * Due date ki validation ke liye aaj ki tareekh UTC mein, bilkul backend jaisi
 * (TaskService: DueDate.Date < DateTime.UtcNow.Date). Dikhane ke liye local tareekh hi rehti hai.
 */
export function utcTodayISO() {
  return new Date().toISOString().slice(0, 10)
}

/** Backend "2026-12-30T00:00:00" bhejta hai; hamein sirf din chahiye: "2026-12-30". */
export function dateOnly(value) {
  return value ? String(value).slice(0, 10) : ''
}

/** Sirf din wali tareekh dikhana, bina time zone ke din badle. */
export function formatDueDate(value) {
  const day = dateOnly(value)
  if (!day) return ''
  const [y, m, d] = day.split('-').map(Number)
  return new Date(y, m - 1, d).toLocaleDateString(undefined, { day: 'numeric', month: 'short', year: 'numeric' })
}

/** CreatedAt/UpdatedAt UTC mein hain; "Z" na ho to laga kar local waqt dikhate hain. */
export function formatDateTime(value) {
  if (!value) return ''
  const text = String(value)
  const hasZone = /[zZ]|[+-]\d{2}:\d{2}$/.test(text)
  return new Date(hasZone ? text : `${text}Z`).toLocaleString(undefined, {
    day: 'numeric',
    month: 'short',
    year: 'numeric',
    hour: 'numeric',
    minute: '2-digit',
  })
}

export function isOverdue(task) {
  return Boolean(task.dueDate) && task.status !== 'Completed' && dateOnly(task.dueDate) < todayISO()
}

export function isDueToday(task) {
  return task.status !== 'Completed' && dateOnly(task.dueDate) === todayISO()
}
