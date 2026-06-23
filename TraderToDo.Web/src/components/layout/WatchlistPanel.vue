<script setup lang="ts">
import { ref } from 'vue'
import { Plus, X } from 'lucide-vue-next'
import { useWatchlistStore } from '@/stores/watchlist'
import { formatPercent, formatPrice } from '@/lib/utils'
import Button from '@/components/ui/Button.vue'
import Input from '@/components/ui/Input.vue'
import Kbd from '@/components/ui/Kbd.vue'
import ScrollArea from '@/components/ui/ScrollArea.vue'

const watchlist = useWatchlistStore()
const newSymbol = ref('')
const showAdd = ref(false)

function add() {
  if (!newSymbol.value.trim()) return
  watchlist.addSymbol(newSymbol.value.trim())
  newSymbol.value = ''
  showAdd.value = false
}
</script>

<template>
  <aside class="flex w-56 shrink-0 flex-col border-l border-border bg-panel">
    <div class="panel-header">
      <span class="text-[10px] font-semibold uppercase tracking-wider text-muted">Watchlist</span>
      <Button variant="ghost" size="icon" @click="showAdd = !showAdd">
        <Plus class="h-3.5 w-3.5" />
      </Button>
    </div>

    <div v-if="showAdd" class="flex gap-1 border-b border-border p-2">
      <Input v-model="newSymbol" placeholder="SYMBOL" class="font-mono uppercase" @keyup.enter="add" />
      <Button size="sm" variant="success" @click="add">Add</Button>
    </div>

    <ScrollArea class="flex-1">
      <div
        v-for="item in watchlist.symbols"
        :key="item.symbol"
        class="group flex items-center justify-between border-b border-border-subtle px-3 py-2 hover:bg-panel-hover transition-colors"
      >
        <div>
          <div class="font-mono text-xs font-medium">{{ item.symbol }}</div>
          <div class="font-mono text-[11px] text-muted">{{ formatPrice(item.price) }}</div>
        </div>
        <div class="flex items-center gap-2">
          <span
            class="font-mono text-[11px] font-medium"
            :class="item.changePercent >= 0 ? 'profit' : 'loss'"
          >
            {{ formatPercent(item.changePercent) }}
          </span>
          <button
            class="opacity-0 group-hover:opacity-100 text-muted hover:text-danger transition-opacity"
            @click="watchlist.removeSymbol(item.symbol)"
          >
            <X class="h-3 w-3" />
          </button>
        </div>
      </div>
    </ScrollArea>

    <div class="border-t border-border p-2 text-[10px] text-muted">
      <Kbd class="mr-1">W</Kbd> toggle watchlist
    </div>
  </aside>
</template>
