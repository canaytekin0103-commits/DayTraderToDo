<script setup lang="ts">
import { ref } from 'vue'
import { PanelRightClose, PanelRightOpen, Search } from 'lucide-vue-next'
import { useUiStore } from '@/stores/ui'
import { useTradesStore } from '@/stores/trades'
import Button from '@/components/ui/Button.vue'
import Input from '@/components/ui/Input.vue'
import Kbd from '@/components/ui/Kbd.vue'

const ui = useUiStore()
const trades = useTradesStore()
const search = ref('')

defineEmits<{ search: [query: string] }>()
</script>

<template>
  <header class="flex h-10 items-center justify-between border-b border-border bg-panel px-3">
    <div class="flex items-center gap-3">
      <h1 class="text-xs font-semibold uppercase tracking-widest text-muted">Trading Workstation</h1>
      <div v-if="trades.stats" class="hidden items-center gap-3 sm:flex">
        <span class="text-[10px] text-muted">
          Trades <span class="font-mono text-foreground">{{ trades.stats.totalTrades }}</span>
        </span>
        <span class="text-[10px] text-muted">
          W <span class="profit font-mono">{{ trades.stats.winningTrades }}</span>
        </span>
        <span class="text-[10px] text-muted">
          L <span class="loss font-mono">{{ trades.stats.losingTrades }}</span>
        </span>
        <span class="text-[10px] text-muted">
          Avg RR <span class="font-mono text-foreground">{{ trades.stats.averageRR }}</span>
        </span>
      </div>
    </div>

    <div class="flex items-center gap-2">
      <div class="relative hidden md:block">
        <Search class="absolute left-2 top-1/2 h-3 w-3 -translate-y-1/2 text-muted" />
        <Input
          v-model="search"
          placeholder="Search..."
          class="h-7 w-48 pl-7"
          @keyup.enter="$emit('search', search)"
        />
        <Kbd class="absolute right-2 top-1/2 -translate-y-1/2">/</Kbd>
      </div>
      <Button variant="ghost" size="icon" @click="ui.toggleWatchlist()">
        <PanelRightOpen v-if="!ui.watchlistOpen" class="h-3.5 w-3.5" />
        <PanelRightClose v-else class="h-3.5 w-3.5" />
      </Button>
    </div>
  </header>
</template>
