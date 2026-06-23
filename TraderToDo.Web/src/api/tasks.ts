import { api } from './client'
import type { TaskItem } from '@/types'

export const tasksApi = {
  getAll: () => api.get<TaskItem[]>('/tasks'),
  create: (task: Omit<TaskItem, 'id' | 'createdDate'>) =>
    api.post<TaskItem>('/tasks', task),
  update: (task: TaskItem) => api.put(`/tasks/${task.id}`, task),
  remove: (id: number) => api.delete(`/tasks/${id}`),
}
