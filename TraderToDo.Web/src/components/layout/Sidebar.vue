<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  LayoutDashboard,
  BookOpen,
  Target,
  Settings,
  ChevronLeft,
  ChevronRight,
  TrendingUp,
} from 'lucide-vue-next'
import { useUiStore } from '@/stores/ui'
import { useTradesStore } from '@/stores/trades'
import Button from '@/components/ui/Button.vue'
import Kbd from '@/components/ui/Kbd.vue'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const trades = useTradesStore()

const navItems = [
  { to: '/', icon: LayoutDashboard, label: 'Dashboard', shortcut: '1' },
  { to: '/journal', icon: BookOpen, label: 'Journal', shortcut: '2' },
  { to: '/strategies', icon: Target, label: 'Strategies', shortcut: '3' },
  { to: '/settings', icon: Settings, label: 'Settings', shortcut: '4' },
]

const winRate = computed(() => trades.stats?.winRate ?? 0)
</script>

<template>
  <aside
    :class="[
      'flex flex-col border-r border-border bg-panel transition-all duration-200',
      ui.sidebarCollapsed ? 'w-12' : 'w-52',
    ]"
  >
    <div class="flex h-10 items-center justify-between border-b border-border px-2">
      <div v-if="!ui.sidebarCollapsed" class="flex items-center gap-2 px-1">
        <TrendingUp class="h-4 w-4 text-success" />
        <span class="text-xs font-semibold tracking-wide">DayTrader</span>
      </div>
      <Button variant="ghost" size="icon" @click="ui.toggleSidebar()">
        <ChevronLeft v-if="!ui.sidebarCollapsed" class="h-3.5 w-3.5" />
        <ChevronRight v-else class="h-3.5 w-3.5" />
      </Button>
    </div>

    <nav class="flex-1 space-y-0.5 p-1.5">
      <button
        v-for="item in navItems"
        :key="item.to"
        :class="[
          'flex w-full items-center gap-2 px-2 py-1.5 text-xs transition-colors',
          route.path === item.to
            ? 'bg-panel-hover text-foreground border-l-2 border-success'
            : 'text-muted hover:bg-panel-hover hover:text-foreground border-l-2 border-transparent',
        ]"
        @click="router.push(item.to)"
      >
        <component :is="item.icon" class="h-3.5 w-3.5 shrink-0" />
        <span v-if="!ui.sidebarCollapsed" class="flex-1 text-left">{{ item.label }}</span>
        <Kbd v-if="!ui.sidebarCollapsed" class="opacity-50">{{ item.shortcut }}</Kbd>
      </button>
    </nav>

    <div v-if="!ui.sidebarCollapsed" class="border-t border-border p-2">
      <div class="panel p-2">
        <div class="text-[10px] uppercase tracking-wider text-muted">Session</div>
        <div class="mt-1 flex items-baseline justify-between">
          <span class="text-[10px] text-muted">Win Rate</span>
          <span :class="winRate >= 50 ? 'profit' : 'loss'" class="font-mono text-sm font-semibold">
            {{ winRate.toFixed(1) }}%
          </span>
        </div>
        <div class="mt-1 h-1 bg-background">
          <div
            class="h-full transition-all"
            :class="winRate >= 50 ? 'bg-success' : 'bg-danger'"
            :style="{ width: `${Math.min(winRate, 100)}%` }"
          />
        </div>
      </div>
    </div>
  </aside>
</template>
