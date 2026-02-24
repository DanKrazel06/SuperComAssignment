import { render, screen, fireEvent } from '@testing-library/react'
import { vi } from 'vitest'
import { MemoryRouter } from 'react-router-dom'
import TaskCard from '../components/TaskCard'
import { Priority } from '../types'
import type { Task } from '../types'

// Mock the delete mutation
const mockDeleteTask = vi.fn().mockResolvedValue({})
vi.mock('../store/api', () => ({
  useDeleteTaskMutation: () => [mockDeleteTask, { isLoading: false }],
}))

const baseTask: Task = {
  id: 1,
  title: 'Fix login bug',
  description: 'Users cannot log in on Safari',
  dueDate: '2030-12-31T00:00:00',
  priority: Priority.High,
  fullName: 'Alice Smith',
  telephone: '+1234567890',
  email: 'alice@example.com',
  tags: [{ id: 1, name: 'Backend' }, { id: 2, name: 'Urgent' }],
}

const renderCard = (task: Task = baseTask) =>
  render(
    <MemoryRouter>
      <TaskCard task={task} />
    </MemoryRouter>
  )

describe('TaskCard', () => {
  it('renders title and description', () => {
    renderCard()
    expect(screen.getByText('Fix login bug')).toBeInTheDocument()
    expect(screen.getByText('Users cannot log in on Safari')).toBeInTheDocument()
  })

  it('renders priority badge', () => {
    renderCard()
    expect(screen.getByText('High')).toBeInTheDocument()
  })

  it('renders user details', () => {
    renderCard()
    expect(screen.getByText('Alice Smith')).toBeInTheDocument()
    expect(screen.getByText('alice@example.com')).toBeInTheDocument()
    expect(screen.getByText('+1234567890')).toBeInTheDocument()
  })

  it('renders all tags', () => {
    renderCard()
    expect(screen.getByText('Backend')).toBeInTheDocument()
    expect(screen.getByText('Urgent')).toBeInTheDocument()
  })

  it('shows overdue indicator when due date has passed', () => {
    const overdueTask = { ...baseTask, dueDate: '2000-01-01T00:00:00' }
    renderCard(overdueTask)
    expect(screen.getByText(/Overdue/)).toBeInTheDocument()
  })

  it('does not show overdue indicator for future tasks', () => {
    renderCard()
    expect(screen.queryByText(/Overdue/)).not.toBeInTheDocument()
  })

  it('calls delete after confirmation', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true)
    renderCard()
    fireEvent.click(screen.getByText('Delete'))
    expect(mockDeleteTask).toHaveBeenCalledWith(1)
  })

  it('does not delete when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false)
    mockDeleteTask.mockClear()
    renderCard()
    fireEvent.click(screen.getByText('Delete'))
    expect(mockDeleteTask).not.toHaveBeenCalled()
  })
})
