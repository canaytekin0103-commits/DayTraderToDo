import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { tasksApi } from '@/api/tasks'
import type { TaskItem } from '@/types'

export const useTasksStore = defineStore('tasks', () => {
  const tasks = ref<TaskItem[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  const pending = computed(() => tasks.value.filter((t) => t.status === 'Pending'))
  const completed = computed(() => tasks.value.filter((t) => t.status === 'Completed'))

  async function fetchTasks() {
    loading.value = true
    error.value = null
    try {
      tasks.value = await tasksApi.getAll()
    } catch (e) {
      error.value = (e as Error).message
    } finally {
      loading.value = false
    }
  }

  async function addTask(title: string, description = '') {
    const created = await tasksApi.create({ title, description, status: 'Pending' })
    tasks.value.unshift(created)
  }

  async function toggleTask(id: number) {
    const task = tasks.value.find((t) => t.id === id)
    if (!task) return
    const updated = { ...task, status: task.status === 'Pending' ? 'Completed' as const : 'Pending' as const }
    await tasksApi.update(updated)
    task.status = updated.status
  }

  async function removeTask(id: number) {
    await tasksApi.remove(id)
    tasks.value = tasks.value.filter((t) => t.id !== id)
  }

  function reorder(pendingIds: number[]) {
    const completedList = completed.value
    const reordered = pendingIds
      .map((id) => tasks.value.find((t) => t.id === id))
      .filter(Boolean) as TaskItem[]
    tasks.value = [...reordered, ...completedList]
  }

  return { tasks, pending, completed, loading, error, fetchTasks, addTask, toggleTask, removeTask, reorder }
})
