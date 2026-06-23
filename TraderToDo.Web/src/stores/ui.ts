import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useUiStore = defineStore('ui', () => {
  const sidebarCollapsed = ref(false)
  const watchlistOpen = ref(true)
  const activePanel = ref<'goals' | 'todos' | 'checklist' | 'journal'>('todos')
  const commandPaletteOpen = ref(false)

  function toggleSidebar() {
    sidebarCollapsed.value = !sidebarCollapsed.value
  }

  function toggleWatchlist() {
    watchlistOpen.value = !watchlistOpen.value
  }

  return {
    sidebarCollapsed,
    watchlistOpen,
    activePanel,
    commandPaletteOpen,
    toggleSidebar,
    toggleWatchlist,
  }
})
