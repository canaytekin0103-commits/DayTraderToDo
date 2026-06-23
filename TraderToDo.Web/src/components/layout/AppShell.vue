<script setup lang="ts">
import { onMounted } from 'vue'
import { useUiStore } from '@/stores/ui'
import Sidebar from '@/components/layout/Sidebar.vue'
import TopBar from '@/components/layout/TopBar.vue'
import WatchlistPanel from '@/components/layout/WatchlistPanel.vue'

const ui = useUiStore()

onMounted(() => {
  document.documentElement.classList.add('dark')
})
</script>

<template>
  <div class="flex h-screen w-screen overflow-hidden bg-background">
    <Sidebar />
    <div class="flex min-w-0 flex-1 flex-col">
      <TopBar />
      <main class="min-h-0 flex-1 overflow-hidden">
        <slot />
      </main>
    </div>
    <WatchlistPanel v-if="ui.watchlistOpen" />
  </div>
</template>
