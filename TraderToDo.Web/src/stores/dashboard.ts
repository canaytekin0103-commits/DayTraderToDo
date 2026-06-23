import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { ChecklistItem, DailyGoal } from '@/types'

export const useDashboardStore = defineStore('dashboard', () => {
  const goals = ref<DailyGoal[]>([
    { id: '1', label: 'Max Trades', target: 3, current: 1, unit: 'trades' },
    { id: '2', label: 'Risk Per Trade', target: 1, current: 0.5, unit: '%' },
    { id: '3', label: 'Daily P&L Target', target: 2, current: 0.8, unit: '%' },
    { id: '4', label: 'Review Sessions', target: 2, current: 0, unit: 'done' },
  ])

  const checklist = ref<ChecklistItem[]>([
    { id: 'c1', label: 'Check economic calendar', checked: false, category: 'pre-market' },
    { id: 'c2', label: 'Mark key S/R levels', checked: false, category: 'pre-market' },
    { id: 'c3', label: 'Set max daily loss limit', checked: false, category: 'pre-market' },
    { id: 'c4', label: 'Wait for A+ setup only', checked: false, category: 'during' },
    { id: 'c5', label: 'Log every trade immediately', checked: false, category: 'during' },
    { id: 'c6', label: 'No revenge trading', checked: false, category: 'during' },
    { id: 'c7', label: 'Journal all trades', checked: false, category: 'post-market' },
    { id: 'c8', label: 'Review mistakes', checked: false, category: 'post-market' },
  ])

  function toggleChecklist(id: string) {
    const item = checklist.value.find((c) => c.id === id)
    if (item) item.checked = !item.checked
  }

  const checklistProgress = () => {
    const done = checklist.value.filter((c) => c.checked).length
    return Math.round((done / checklist.value.length) * 100)
  }

  return { goals, checklist, toggleChecklist, checklistProgress }
})
