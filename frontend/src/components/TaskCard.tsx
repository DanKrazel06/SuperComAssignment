import { useNavigate } from 'react-router-dom'
import type { Task } from '../types'
import { Priority } from '../types'
import { useDeleteTaskMutation } from '../store/api'

const PRIORITY_CLASS: Record<Priority, string> = {
  [Priority.Low]: 'badge-low',
  [Priority.Medium]: 'badge-medium',
  [Priority.High]: 'badge-high',
  [Priority.Critical]: 'badge-critical',
}

interface Props {
  task: Task
}

export default function TaskCard({ task }: Props) {
  const navigate = useNavigate()
  const [deleteTask, { isLoading }] = useDeleteTaskMutation()

  const handleDelete = async () => {
    if (!window.confirm(`Delete "${task.title}"?`)) return
    await deleteTask(task.id)
  }

  const due = new Date(task.dueDate)
  const isOverdue = due < new Date()

  return (
    <div className="card">
      <div className="card-header">
        <span className={`badge ${PRIORITY_CLASS[task.priority]}`}>{task.priority}</span>
        <span className={`due-date ${isOverdue ? 'overdue' : ''}`}>
          {isOverdue ? '⚠ Overdue · ' : ''}
          {due.toLocaleString([], { dateStyle: 'medium', timeStyle: 'short' })}
        </span>
      </div>

      <h3 className="card-title">{task.title}</h3>
      {task.description && <p className="card-desc">{task.description}</p>}

      <div className="card-user">
        <strong>{task.fullName}</strong>
        <span>{task.email}</span>
        <span>{task.telephone}</span>
      </div>

      {task.tags.length > 0 && (
        <div className="card-tags">
          {task.tags.map((t) => (
            <span key={t.id} className="tag">{t.name}</span>
          ))}
        </div>
      )}

      <div className="card-actions">
        <button className="btn btn-secondary" onClick={() => navigate(`/edit/${task.id}`)}>
          Edit
        </button>
        <button className="btn btn-danger" onClick={handleDelete} disabled={isLoading}>
          {isLoading ? 'Deleting…' : 'Delete'}
        </button>
      </div>
    </div>
  )
}
