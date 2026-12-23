import { useEffect, useRef, useState } from 'react'
import { Link, useLocation, useSearchParams } from 'react-router-dom'
import { getCategories, getTasks, getUsers } from '../api/tasksApi'
import Icon from '../components/Icon'
import { PriorityTag, StatusBadge, StatusMark } from '../components/TaskBadges'
import { useAuth } from '../context/useAuth'
import { useApiData } from '../hooks/useApiData'
import { PRIORITIES, STATUSES, formatDueDate, isDueToday, isOverdue } from '../utils/taskMeta'

const FILTER_KEYS = ['status', 'priority', 'categoryId', 'assignedToUserId', 'search']

/**
 * Task List: filters (status, priority, category, assignee), search, aur "New task".
 * Filters URL mein rehte hain (/tasks?status=Pending), is liye refresh ya link share par bhi wahi list.
 */
export default function TasksPage() {
  const { user, isAdmin } = useAuth()
  const location = useLocation()
  const [params, setParams] = useSearchParams()
  const [searchText, setSearchText] = useState(params.get('search') ?? '')

  const filters = Object.fromEntries(FILTER_KEYS.map((k) => [k, params.get(k) ?? '']))
  const activeFilterCount = FILTER_KEYS.filter((k) => filters[k]).length

  const tasks = useApiData(() => getTasks(filters), `tasks:${user?.id}:${params.toString()}`, {
    keepPrevious: true,
  })
  const categories = useApiData(getCategories, 'categories')
  const users = useApiData(isAdmin ? getUsers : () => Promise.resolve([]), `users:${isAdmin}`)

  /**
   * Filter badalna hamesha ABHI ke URL se (window.location), taake 300ms baad chalne wala
   * search timer beech mein chune gaye status/priority filter ko mita na de.
   */
  const setFilter = (key, value) => {
    const next = new URLSearchParams(window.location.search)
    if (value) next.set(key, value)
    else next.delete(key)
    setParams(next, { replace: true })
  }

  // Search: likhna rukne ke 300ms baad hi request jaye
  const searchTimer = useRef(null)
  const pendingSearch = useRef(null) // wo search jo timer abhi URL mein dalega
  useEffect(() => () => clearTimeout(searchTimer.current), [])

  const handleSearchChange = (event) => {
    const text = event.target.value
    setSearchText(text)
    clearTimeout(searchTimer.current)
    pendingSearch.current = text.trim()
    searchTimer.current = setTimeout(() => {
      pendingSearch.current = null
      setFilter('search', text.trim())
    }, 300)
  }

  // URL bahar se badle (jaise sidebar ka "Tasks" link) to search box bhi usi ke mutabiq ho
  const urlSearch = params.get('search') ?? ''
  const [syncedUrlSearch, setSyncedUrlSearch] = useState(urlSearch)
  if (urlSearch !== syncedUrlSearch) {
    setSyncedUrlSearch(urlSearch)
    if (urlSearch !== searchText.trim()) setSearchText(urlSearch)
  }

  // ...aur koi purana search timer us naye URL ko wapas na badle
  useEffect(() => {
    if (pendingSearch.current !== null && pendingSearch.current !== urlSearch) {
      clearTimeout(searchTimer.current)
      pendingSearch.current = null
    }
  }, [urlSearch])

  const clearFilters = () => {
    clearTimeout(searchTimer.current)
    pendingSearch.current = null
    setSearchText('')
    setParams({}, { replace: true })
  }

  const flash = location.state?.flash
  const list = tasks.data ?? []

  return (
    <section>
      <header className="page-header">
        <div>
          <h1 className="page-title">Tasks</h1>
          <p className="muted">
            {isAdmin ? 'Every task across the team.' : 'Tasks assigned to you or created by you.'}
          </p>
        </div>
        <Link to="/tasks/new" className="btn btn-primary">
          New task
        </Link>
      </header>

      {flash && (
        <div className="alert alert-success" role="status">
          {flash}
        </div>
      )}

      <div className="filters" role="search">
        <div className="search-box">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" aria-hidden="true">
            <circle cx="11" cy="11" r="7" />
            <path d="M20 20l-3.5-3.5" />
          </svg>
          <input
            type="search"
            aria-label="Search tasks"
            placeholder="Search title or description"
            value={searchText}
            onChange={handleSearchChange}
          />
        </div>

        <select aria-label="Status" value={filters.status} onChange={(e) => setFilter('status', e.target.value)}>
          <option value="">All statuses</option>
          {STATUSES.map((s) => (
            <option key={s.value} value={s.value}>
              {s.label}
            </option>
          ))}
        </select>

        <select aria-label="Priority" value={filters.priority} onChange={(e) => setFilter('priority', e.target.value)}>
          <option value="">All priorities</option>
          {PRIORITIES.map((p) => (
            <option key={p.value} value={p.value}>
              {p.label}
            </option>
          ))}
        </select>

        <select
          aria-label="Category"
          value={filters.categoryId}
          onChange={(e) => setFilter('categoryId', e.target.value)}
        >
          <option value="">All categories</option>
          {(categories.data ?? []).map((c) => (
            <option key={c.id} value={c.id}>
              {c.name}
            </option>
          ))}
        </select>

        {isAdmin && (
          <select
            aria-label="Assigned to"
            value={filters.assignedToUserId}
            onChange={(e) => setFilter('assignedToUserId', e.target.value)}
          >
            <option value="">Everyone</option>
            {(users.data ?? []).map((u) => (
              <option key={u.id} value={u.id}>
                {u.fullName}
              </option>
            ))}
          </select>
        )}

        {activeFilterCount > 0 && (
          <button type="button" className="btn btn-ghost btn-sm" onClick={clearFilters}>
            Clear filters
          </button>
        )}
      </div>

      {tasks.error && (
        <div className="alert alert-error" role="alert">
          {tasks.error}
        </div>
      )}

      {tasks.data && (
        <p className="result-count" aria-live="polite">
          {list.length} {list.length === 1 ? 'task' : 'tasks'}
          {tasks.loading && <span className="updating">Updating…</span>}
        </p>
      )}
      {!tasks.data && tasks.loading && <p className="muted">Loading tasks…</p>}

      {tasks.data && list.length === 0 && (
        <div className="empty-state">
          {activeFilterCount > 0 ? (
            <>
              <p>No tasks match these filters.</p>
              <button type="button" className="btn btn-ghost" onClick={clearFilters}>
                Clear filters
              </button>
            </>
          ) : (
            <>
              <p>No tasks yet. Add your first one.</p>
              <Link to="/tasks/new" className="btn btn-primary">
                New task
              </Link>
            </>
          )}
        </div>
      )}

      {list.length > 0 && (
        <ul className={`task-list ${tasks.loading ? 'is-updating' : ''}`}>
          <li className={`task-list-head ${isAdmin ? 'with-assignee' : ''}`} aria-hidden="true">
            <span />
            <span>Task</span>
            <span>Status</span>
            <span>Priority</span>
            <span>Due</span>
            {isAdmin && <span>Assigned to</span>}
          </li>
          {list.map((task) => (
            <li key={task.id}>
              <Link to={`/tasks/${task.id}`} className={`task-row ${isAdmin ? 'with-assignee' : ''}`}>
                <StatusMark status={task.status} />
                <span className="task-row-main">
                  <span className={`task-row-title ${task.status === 'Completed' ? 'is-done' : ''}`}>
                    {task.title}
                  </span>
                  {task.categoryName && <span className="category-chip">{task.categoryName}</span>}
                </span>
                <StatusBadge status={task.status} />
                <PriorityTag priority={task.priority} />
                <span
                  className={`due ${isOverdue(task) ? 'due-overdue' : ''} ${isDueToday(task) ? 'due-today' : ''}`}
                >
                  {task.dueDate ? (
                    <>
                      <Icon name="calendar" size={14} />
                      {isDueToday(task) ? 'Today' : formatDueDate(task.dueDate)}
                      {isOverdue(task) && <span className="sr-only"> (overdue)</span>}
                    </>
                  ) : (
                    <span className="muted">—</span>
                  )}
                </span>
                {isAdmin && <span className="assignee">{task.assignedToUserName ?? 'Unassigned'}</span>}
              </Link>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
