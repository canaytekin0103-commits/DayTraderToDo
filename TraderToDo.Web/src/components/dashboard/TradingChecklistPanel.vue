<script setup lang="ts">
import { computed } from 'vue'
import { ClipboardCheck } from 'lucide-vue-next'
import { useDashboardStore } from '@/stores/dashboard'
import Badge from '@/components/ui/Badge.vue'
import ScrollArea from '@/components/ui/ScrollArea.vue'

const dashboard = useDashboardStore()

const categories = [
  { key: 'pre-market' as const, label: 'Pre-Market' },
  { key: 'during' as const, label: 'During Session' },
  { key: 'post-market' as const, label: 'Post-Market' },
]

const progress = computed(() => dashboard.checklistProgress())

const grouped = computed(() =>
  categories.map((cat) => ({
    ...cat,
    items: dashboard.checklist.filter((c) => c.category === cat.key),
  })),
)
</script>

<template>
  <section class="panel flex flex-col min-h-0">
    <div class="panel-header">
      <div class="flex items-center gap-2">
        <ClipboardCheck class="h-3.5 w-3.5 text-success" />
        <span class="text-[10px] font-semibold uppercase tracking-wider">Trading Checklist</span>
      </div>
      <Badge :variant="progress === 100 ? 'success' : 'default'">{{ progress }}%</Badge>
    </div>

    <ScrollArea class="flex-1">
      <div v-for="group in grouped" :key="group.key" class="border-b border-border">
        <div class="px-3 py-1.5 text-[10px] uppercase tracking-wider text-muted bg-background/50">
          {{ group.label }}
        </div>
        <button
          v-for="item in group.items"
          :key="item.id"
          class="flex w-full items-center gap-2 px-3 py-1.5 text-left hover:bg-panel-hover transition-colors"
          @click="dashboard.toggleChecklist(item.id)"
        >
          <span
            class="h-3.5 w-3.5 shrink-0 border transition-colors"
            :class="item.checked ? 'border-success bg-success/20' : 'border-border'"
          />
          <span class="text-xs" :class="item.checked ? 'text-muted line-through' : ''">
            {{ item.label }}
          </span>
        </button>
      </div>
    </ScrollArea>
  </section>
</template>
