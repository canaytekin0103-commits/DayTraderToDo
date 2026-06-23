<script setup lang="ts">
import { computed } from 'vue'
import { Target } from 'lucide-vue-next'
import { useDashboardStore } from '@/stores/dashboard'

const dashboard = useDashboardStore()

const progress = computed(() =>
  dashboard.goals.map((g) => ({
    ...g,
    pct: Math.min(Math.round((g.current / g.target) * 100), 100),
    done: g.current >= g.target,
  })),
)
</script>

<template>
  <section class="panel flex flex-col">
    <div class="panel-header">
      <div class="flex items-center gap-2">
        <Target class="h-3.5 w-3.5 text-success" />
        <span class="text-[10px] font-semibold uppercase tracking-wider">Daily Goals</span>
      </div>
    </div>
    <div class="grid grid-cols-2 gap-px bg-border p-px">
      <div
        v-for="goal in progress"
        :key="goal.id"
        class="bg-panel p-3 animate-fade-in"
      >
        <div class="flex items-center justify-between">
          <span class="text-[10px] text-muted">{{ goal.label }}</span>
          <span :class="goal.done ? 'profit' : 'text-foreground'" class="font-mono text-[10px]">
            {{ goal.current }}/{{ goal.target }} {{ goal.unit }}
          </span>
        </div>
        <div class="mt-2 h-1 bg-background">
          <div
            class="h-full transition-all duration-300"
            :class="goal.done ? 'bg-success' : 'bg-border'"
            :style="{ width: `${goal.pct}%` }"
          />
        </div>
      </div>
    </div>
  </section>
</template>
