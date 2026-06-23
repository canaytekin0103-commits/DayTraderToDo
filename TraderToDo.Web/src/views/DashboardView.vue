<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useMagicKeys, whenever } from '@vueuse/core'
import { useRouter } from 'vue-router'
import AppShell from '@/components/layout/AppShell.vue'
import DailyGoalsPanel from '@/components/dashboard/DailyGoalsPanel.vue'
import TodoListPanel from '@/components/dashboard/TodoListPanel.vue'
import TradingChecklistPanel from '@/components/dashboard/TradingChecklistPanel.vue'
import TradingJournalPanel from '@/components/dashboard/TradingJournalPanel.vue'
import { useTasksStore } from '@/stores/tasks'
import { useTradesStore } from '@/stores/trades'
import { useUiStore } from '@/stores/ui'

const tasks = useTasksStore()
const trades = useTradesStore()
const ui = useUiStore()
const router = useRouter()
const todoPanel = ref<InstanceType<typeof TodoListPanel> | null>(null)

const { n, w, slash } = useMagicKeys()

whenever(n, () => todoPanel.value?.focusInput())
whenever(w, () => ui.toggleWatchlist())
whenever(slash, () => {
  document.querySelector<HTMLInputElement>('input[placeholder="Search..."]')?.focus()
})

onMounted(async () => {
  document.documentElement.classList.add('dark')
  await Promise.all([tasks.fetchTasks(), trades.fetchTrades()])
  window.addEventListener('keydown', handleKeyNav)
})

function handleKeyNav(e: KeyboardEvent) {
  if (e.target instanceof HTMLInputElement || e.target instanceof HTMLTextAreaElement) return
  const routes = ['/', '/journal', '/strategies', '/settings']
  const idx = parseInt(e.key) - 1
  if (idx >= 0 && idx < routes.length) router.push(routes[idx]!)
}
</script>

<template>
  <AppShell>
    <div class="grid h-full grid-cols-1 gap-px bg-border p-px lg:grid-cols-2 xl:grid-cols-12">
      <div class="min-h-0 xl:col-span-3">
        <DailyGoalsPanel class="h-full" />
      </div>
      <div class="min-h-0 xl:col-span-4">
        <TodoListPanel ref="todoPanel" class="h-full" />
      </div>
      <div class="min-h-0 xl:col-span-2">
        <TradingChecklistPanel class="h-full" />
      </div>
      <div class="min-h-0 xl:col-span-3">
        <TradingJournalPanel class="h-full" />
      </div>
    </div>
  </AppShell>
</template>
