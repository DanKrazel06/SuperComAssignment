import { render, screen, fireEvent } from '@testing-library/react'
import { vi } from 'vitest'
import { MemoryRouter } from 'react-router-dom'
import TasksPage from '../pages/TasksPage'
import { Priority } from '../types'
import type { Task } from '../types'

const mockDeleteTask = vi.fn().mockResolvedValue({})

const mockTasks: Task[] = [
  {
    id: 1, title: 'Low priority task', description: '',
    dueDate: '2030-01-01T00:00:00', priority: Priority.Low,
    fullName: 'Alice', telephone: '111', email: 'a@a.com', tags: [],
  },
  {
    id: 2, title: 'Critical task', description: '',
    dueDate: '2030-06-01T00:00:00', priority: Priority.Critical,
    fullName: 'Bob', telephone: '222', email: 'b@b.com',
    tags: [{ id: 1, name: 'Urgent' }],
  },
]

vi.mock('../store/api', () => ({
  useGetTasksQuery: vi.fn(),
  useDeleteTaskMutation: () => [mockDeleteTask, { isLoading: false }],
}))

import { useGetTasksQuery } from '../store/api'
const mockedGetTasks = vi.mocked(useGetTasksQuery)

const renderPage = () =>
  render(<MemoryRouter><TasksPage /></MemoryRouter>)

describe('TasksPage', () => {
  it('shows loading message while fetching', () => {
    mockedGetTasks.mockReturnValue({ data: undefined, isLoading: true, isError: false } as any)
    renderPage()
    expect(screen.getByText(/Loading tasks/)).toBeInTheDocument()
  })

  it('shows error message on fetch failure', () => {
    mockedGetTasks.mockReturnValue({ data: undefined, isLoading: false, isError: true } as any)
    renderPage()
    expect(screen.getByText(/Failed to load/)).toBeInTheDocument()
  })

  it('shows empty state when no tasks', () => {
    mockedGetTasks.mockReturnValue({ data: [], isLoading: false, isError: false } as any)
    renderPage()
    expect(screen.getByText(/No tasks found/)).toBeInTheDocument()
  })

  it('renders all tasks when loaded', () => {
    mockedGetTasks.mockReturnValue({ data: mockTasks, isLoading: false, isError: false } as any)
    renderPage()
    expect(screen.getByText('Low priority task')).toBeInTheDocument()
    expect(screen.getByText('Critical task')).toBeInTheDocument()
  })

  it('shows correct task count', () => {
    mockedGetTasks.mockReturnValue({ data: mockTasks, isLoading: false, isError: false } as any)
    renderPage()
    expect(screen.getByText('(2)')).toBeInTheDocument()
  })

  it('filters tasks by priority', () => {
    mockedGetTasks.mockReturnValue({ data: mockTasks, isLoading: false, isError: false } as any)
    renderPage()
    fireEvent.click(screen.getByRole('button', { name: 'Critical' }))
    expect(screen.queryByText('Low priority task')).not.toBeInTheDocument()
    expect(screen.getByText('Critical task')).toBeInTheDocument()
  })

  it('shows all tasks when All filter is selected', () => {
    mockedGetTasks.mockReturnValue({ data: mockTasks, isLoading: false, isError: false } as any)
    renderPage()
    fireEvent.click(screen.getByRole('button', { name: 'Critical' }))
    fireEvent.click(screen.getByRole('button', { name: 'All' }))
    expect(screen.getByText('Low priority task')).toBeInTheDocument()
    expect(screen.getByText('Critical task')).toBeInTheDocument()
  })
})
