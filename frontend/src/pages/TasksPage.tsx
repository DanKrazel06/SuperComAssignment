import { useState } from 'react'
import { useGetTasksQuery } from '../store/api'
import TaskCard from '../components/TaskCard'
import { Priority } from '../types'

const PRIORITIES = ['All', ...Object.values(Priority)] as const

export default function TasksPage() {
  const { data: tasks = [], isLoading, isError } = useGetTasksQuery()
  const [filter, setFilter] = useState<string>('All')

  const filtered = filter === 'All' ? tasks : tasks.filter((t) => t.priority === filter)

  if (isLoading) return <p className="state-msg">Loading tasks…</p>
  if (isError) return <p className="state-msg error">Failed to load tasks. Is the backend running?</p>

  return (
    <div>
      <div className="toolbar">
        <h2>All Tasks <span className="count">({filtered.length})</span></h2>
        <div className="filter-group">
          {PRIORITIES.map((p) => (
            <button
              key={p}
              className={`filter-btn ${filter === p ? 'active' : ''}`}
              onClick={() => setFilter(p)}
            >
              {p}
            </button>
          ))}
        </div>
      </div>

      {filtered.length === 0 ? (
        <p className="state-msg">No tasks found. Click "+ New Task" to create one.</p>
      ) : (
        <div className="task-grid">
          {filtered.map((task) => (
            <TaskCard key={task.id} task={task} />
          ))}
        </div>
      )}
    </div>
  )
}
