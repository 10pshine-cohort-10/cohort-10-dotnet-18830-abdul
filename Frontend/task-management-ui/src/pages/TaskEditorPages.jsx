import { Link, useNavigate, useParams } from 'react-router-dom'
import { getErrorMessage } from '../api/errors'
import { createTask, getTask, updateTask } from '../api/tasksApi'
import TaskForm from '../components/TaskForm'
import { useAuth } from '../context/useAuth'
import { useApiData } from '../hooks/useApiData'

/** New Task screen. */
export function NewTaskPage() {
  const navigate = useNavigate()

  const handleCreate = async (task) => {
    try {
      const created = await createTask(task)
      navigate(`/tasks/${created.id}`, { replace: true, state: { flash: 'Task created.' } })
    } catch (err) {
      throw new Error(getErrorMessage(err, 'Could not create the task.'), { cause: err })
    }
  }

  return (
    <section className="editor-page">
      <Link to="/tasks" className="back-link">
        ← All tasks
      </Link>
      <h1 className="page-title">New task</h1>
      <p className="muted">Give it a clear title. Everything else can be changed later.</p>
      <TaskForm submitLabel="Create task" submittingLabel="Creating…" cancelTo="/tasks" onSubmit={handleCreate} />
    </section>
  )
}

/** Edit Task screen. */
export function EditTaskPage() {
  const { id } = useParams()
  const { user } = useAuth()
  const navigate = useNavigate()
  const task = useApiData(() => getTask(id), `edit:${user?.id}:${id}`)

  const handleSave = async (values) => {
    try {
      await updateTask(id, values)
      navigate(`/tasks/${id}`, { replace: true, state: { flash: 'Changes saved.' } })
    } catch (err) {
      throw new Error(getErrorMessage(err, 'Could not save the changes.'), { cause: err })
    }
  }

  return (
    <section className="editor-page">
      <Link to={`/tasks/${id}`} className="back-link">
        ← Back to task
      </Link>
      <h1 className="page-title">Edit task</h1>

      {task.error && (
        <div className="alert alert-error" role="alert">
          {task.error}
        </div>
      )}
      {task.loading && <p className="muted">Loading task…</p>}
      {task.data && (
        <TaskForm
          key={task.data.id}
          task={task.data}
          submitLabel="Save changes"
          submittingLabel="Saving…"
          cancelTo={`/tasks/${id}`}
          onSubmit={handleSave}
        />
      )}
    </section>
  )
}
