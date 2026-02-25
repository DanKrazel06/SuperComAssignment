export enum Priority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical',
}

export interface Tag {
  id: number
  name: string
}

export interface Task {
  id: number
  title: string
  description?: string
  dueDate: string
  priority: Priority
  fullName: string
  telephone: string
  email: string
  tags: Tag[]
}

export interface CreateTaskPayload {
  title: string
  description?: string
  dueDate: string
  priority: Priority
  fullName: string
  telephone: string
  email: string
  tagIds: number[]
}

export type UpdateTaskPayload = CreateTaskPayload

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export interface TasksQuery {
  page?: number
  pageSize?: number
  priority?: string
}
