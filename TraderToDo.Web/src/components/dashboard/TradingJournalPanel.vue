<script setup lang="ts">
import { BookOpen } from 'lucide-vue-next'
import { useTradesStore } from '@/stores/trades'
import Badge from '@/components/ui/Badge.vue'
import ScrollArea from '@/components/ui/ScrollArea.vue'

const trades = useTradesStore()

const resultVariant = (result: string) => {
  if (result === 'Win') return 'success' as const
  if (result === 'Loss') return 'danger' as const
  return 'default' as const
}

const formatDate = (d: string) =>
  new Date(d).toLocaleString('en-US', { month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit' })
</script>

<template>
  <section class="panel flex flex-col min-h-0">
    <div class="panel-header">
      <div class="flex items-center gap-2">
        <BookOpen class="h-3.5 w-3.5 text-success" />
        <span class="text-[10px] font-semibold uppercase tracking-wider">Trading Journal</span>
      </div>
      <span class="text-[10px] text-muted font-mono">{{ trades.trades.length }} entries</span>
    </div>

    <ScrollArea class="flex-1">
      <table class="w-full text-xs">
        <thead class="sticky top-0 bg-panel border-b border-border">
          <tr class="text-[10px] uppercase tracking-wider text-muted">
            <th class="px-3 py-1.5 text-left font-medium">Time</th>
            <th class="px-3 py-1.5 text-left font-medium">Pair</th>
            <th class="px-3 py-1.5 text-left font-medium">Dir</th>
            <th class="px-3 py-1.5 text-right font-medium">RR</th>
            <th class="px-3 py-1.5 text-right font-medium">Result</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="trade in trades.trades"
            :key="trade.id"
            class="border-b border-border-subtle hover:bg-panel-hover transition-colors"
          >
            <td class="px-3 py-1.5 font-mono text-[11px] text-muted">{{ formatDate(trade.tradeDate) }}</td>
            <td class="px-3 py-1.5 font-mono font-medium">{{ trade.pair }}</td>
            <td class="px-3 py-1.5">
              <span :class="trade.direction === 'Buy' ? 'profit' : 'loss'">{{ trade.direction }}</span>
            </td>
            <td class="px-3 py-1.5 text-right font-mono">{{ trade.riskReward }}</td>
            <td class="px-3 py-1.5 text-right">
              <Badge :variant="resultVariant(trade.result)">{{ trade.result }}</Badge>
            </td>
          </tr>
        </tbody>
      </table>

      <div v-if="!trades.trades.length && !trades.loading" class="p-6 text-center text-xs text-muted">
        No journal entries yet.
      </div>
    </ScrollArea>
  </section>
</template>
