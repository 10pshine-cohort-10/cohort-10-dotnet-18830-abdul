import { useState } from 'react'
import { Link } from 'react-router-dom'
import { getCategories, getUsers } from '../api/tasksApi'
import { useAuth } from '../context/useAuth'
import { useApiData } from '../hooks/useApiData'
import { PRIORITIES, STATUSES, dateOnly, utcTodayISO } from '../utils/taskMeta'

const TITLE_MIN = 3
const TITLE_MAX = 200
const DESCRIPTION_MAX = 2000

function toFormValues(task) {
  return {
    title: task?.title ?? '',
    description: task?.description ?? '',
    status: task?.status ?? 'Pending',
    priority: task?.priority ?? 'Medium',
    dueDate: dateOnly(task?.dueDate),
    categoryId: task?.categoryId ? String(task.categoryId) : '',
    assignedToUserId: task?.assignedToUserId ? String(task.assignedToUserId) : '',
  }
}

/** Backend ke CreateTaskDto/UpdateTaskDto jaise hi rules, taake ghalti foran nazar aaye. */
function validate(values, originalDueDate) {
  const errors = {}
  const title = values.title.trim()
  if (title.length < TITLE_MIN || title.length > TITLE_MAX) {
    errors.title = `Title must be ${TITLE_MIN} to ${TITLE_MAX} characters.`
  }
  if (values.description.length > DESCRIPTION_MAX) {
    errors.description = `Description can be at most ${DESCRIPTION_MAX} characters.`
  }
  // Purani (pehle se guzri hui) tareekh na badli ho to chalne do, jaise backend karta hai
  const dueChanged = values.dueDate !== originalDueDate
  // Backend jaisa hi din ka hisaab (UTC), taake browser jo tareekh qubool kare wo API bhi kare
  if (values.dueDate && dueChanged && values.dueDate < utcTodayISO()) {
    errors.dueDate = 'Due date cannot be in the past.'
  }
  return errors
}

/**
 * New Task aur Edit Task dono ka form.
 * onSubmit ko backend wala object milta hai; wo Promise lautaye, error ho to throw kare.
 */
export default function TaskForm({ task, submitLabel, submittingLabel, cancelTo, onSubmit }) {
  const { isAdmin } = useAuth()
  const [values, setValues] = useState(() => toFormValues(task))
  const [errors, setErrors] = useState({})
  const [submitError, setSubmitError] = useState('')
  const [submitting, setSubmitting] = useState(false)
  const originalDueDate = dateOnly(task?.dueDate)
  // Purani (guzri hui) due date wala task edit ho to wo tareekh input mein ghalat na lage
  const dueDateMin = originalDueDate && originalDueDate < utcTodayISO() ? originalDueDate : utcTodayISO()

  const categories = useApiData(getCategories, 'categories')
  const users = useApiData(isAdmin ? getUsers : () => Promise.resolve([]), `users:${isAdmin}`)

  const handleChange = (event) => {
    const { name, value } = event.target
    setValues((current) => ({ ...current, [name]: value }))
    // Field badalte hi us ka purana error hata do
    setErrors((current) => (current[name] ? { ...current, [name]: undefined } : current))
  }

  const handleSubmit = async (event) => {
    event.preventDefault()
    setSubmitError('')
    const found = validate(values, originalDueDate)
    setErrors(found)
    if (Object.keys(found).length > 0) return

    setSubmitting(true)
    try {
      await onSubmit({
        title: values.title.trim(),
        description: values.description.trim() || null,
        status: values.status,
        priority: values.priority,
        // Din na badla ho to server wali asal qeemat (time ke saath) hi wapas jaye
        dueDate: values.dueDate === originalDueDate ? (task?.dueDate ?? null) : values.dueDate || null,
        categoryId: values.categoryId ? Number(values.categoryId) : null,
        // Admin: form se. Regular user: mojooda assignee waisa hi (naya task ho to backend khud usi ko assign karta hai)
        assignedToUserId: isAdmin
          ? values.assignedToUserId
            ? Number(values.assignedToUserId)
            : null
          : (task?.assignedToUserId ?? null),
      })
    } catch (err) {
      setSubmitError(err.message || 'Could not save the task.')
      setSubmitting(false)
    }
  }

  const errorFor = (name) =>
    errors[name] && (
      <span className="field-error" id={`${name}-error`}>
        {errors[name]}
      </span>
    )

  return (
    <form className="task-form" onSubmit={handleSubmit} noValidate>
      {submitError && (
        <div className="alert alert-error" role="alert">
          {submitError}
        </div>
      )}

      <div className="form-field">
        <label htmlFor="title">Title</label>
        <input
          id="title"
          name="title"
          value={values.title}
          onChange={handleChange}
          placeholder="What needs to be done?"
          maxLength={TITLE_MAX}
          aria-invalid={Boolean(errors.title)}
          aria-describedby={errors.title ? 'title-error' : undefined}
        />
        {errorFor('title')}
      </div>

      <div className="form-field">
        <label htmlFor="description">
          Description <span className="optional">optional</span>
        </label>
        <textarea
          id="description"
          name="description"
          rows={5}
          value={values.description}
          onChange={handleChange}
          placeholder="Add details, links or acceptance criteria."
          aria-invalid={Boolean(errors.description)}
          aria-describedby={errors.description ? 'description-error' : undefined}
        />
        <span className="field-hint char-count">
          {values.description.length} / {DESCRIPTION_MAX}
        </span>
        {errorFor('description')}
      </div>

      <div className="form-row">
        <div className="form-field">
          <label htmlFor="status">Status</label>
          <select id="status" name="status" value={values.status} onChange={handleChange}>
            {STATUSES.map((s) => (
              <option key={s.value} value={s.value}>
                {s.label}
              </option>
            ))}
          </select>
        </div>

        <div className="form-field">
          <label htmlFor="priority">Priority</label>
          <select id="priority" name="priority" value={values.priority} onChange={handleChange}>
            {PRIORITIES.map((p) => (
              <option key={p.value} value={p.value}>
                {p.label}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className="form-row">
        <div className="form-field">
          <label htmlFor="dueDate">
            Due date <span className="optional">optional</span>
          </label>
          <input
            id="dueDate"
            name="dueDate"
            type="date"
            min={dueDateMin}
            value={values.dueDate}
            onChange={handleChange}
            aria-invalid={Boolean(errors.dueDate)}
            aria-describedby={errors.dueDate ? 'dueDate-error' : undefined}
          />
          {errorFor('dueDate')}
        </div>

        <div className="form-field">
          <label htmlFor="categoryId">
            Category <span className="optional">optional</span>
          </label>
          <select id="categoryId" name="categoryId" value={values.categoryId} onChange={handleChange}>
            <option value="">No category</option>
            {(categories.data ?? []).map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
          {categories.error && <span className="field-error">Categories could not be loaded.</span>}
        </div>
      </div>

      {isAdmin ? (
        <div className="form-field">
          <label htmlFor="assignedToUserId">Assign to</label>
          <select
            id="assignedToUserId"
            name="assignedToUserId"
            value={values.assignedToUserId}
            onChange={handleChange}
          >
            <option value="">Unassigned</option>
            {(users.data ?? []).map((u) => (
              <option key={u.id} value={u.id}>
                {u.fullName} ({u.email})
              </option>
            ))}
          </select>
          {users.error && <span className="field-error">Users could not be loaded.</span>}
        </div>
      ) : (
        <p className="field-hint">
          {task ? `Assigned to ${task.assignedToUserName ?? 'you'}.` : 'This task will be assigned to you.'}
        </p>
      )}

      <div className="form-actions">
        <button type="submit" className="btn btn-primary" disabled={submitting}>
          {submitting && <span className="spinner" aria-hidden="true" />}
          {submitting ? submittingLabel : submitLabel}
        </button>
        <Link to={cancelTo} className="btn btn-ghost">
          Cancel
        </Link>
      </div>
    </form>
  )
}
