import { useState } from 'react'
import { useGetTasksQuery } from '../store/api'
import TaskCard from '../components/TaskCard'
import { Priority } from '../types'
import { PAGE_SIZE } from '../utils/validators'

const PRIORITIES = ['All', ...Object.values(Priority)] as const

export default function TasksPage() {
  const [page, setPage] = useState(1)
  const [filter, setFilter] = useState<string>('All')

  const { data, isLoading, isError } = useGetTasksQuery({
    page,
    pageSize: PAGE_SIZE,
    priority: filter,
  })

  const tasks = data?.items ?? []
  const totalPages = data?.totalPages ?? 1
  const totalCount = data?.totalCount ?? 0

  const handleFilterChange = (p: string) => {
    setFilter(p)
    setPage(1)
  }

  if (isLoading) return <p className="state-msg">Loading tasks…</p>
  if (isError) return <p className="state-msg error">Failed to load tasks. Is the backend running?</p>

  return (
    <div>
      <div className="toolbar">
        <h2>All Tasks <span className="count">({totalCount})</span></h2>
        <div className="filter-group">
          {PRIORITIES.map((p) => (
            <button
              key={p}
              className={`filter-btn ${filter === p ? 'active' : ''}`}
              onClick={() => handleFilterChange(p)}
            >
              {p}
            </button>
          ))}
        </div>
      </div>

      {tasks.length === 0 ? (
        <p className="state-msg">No tasks found. Click "+ New Task" to create one.</p>
      ) : (
        <div className="task-grid">
          {tasks.map((task) => (
            <TaskCard key={task.id} task={task} />
          ))}
        </div>
      )}

      {totalPages > 1 && (
        <div className="pagination">
          <button
            className="page-btn"
            onClick={() => setPage((p) => p - 1)}
            disabled={page === 1}
          >
            ← Prev
          </button>

          {Array.from({ length: totalPages }, (_, i) => i + 1).map((p) => (
            <button
              key={p}
              className={`page-btn ${p === page ? 'active' : ''}`}
              onClick={() => setPage(p)}
            >
              {p}
            </button>
          ))}

          <button
            className="page-btn"
            onClick={() => setPage((p) => p + 1)}
            disabled={page === totalPages}
          >
            Next →
          </button>
        </div>
      )}
    </div>
  )
}
