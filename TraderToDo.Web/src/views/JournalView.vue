<script setup lang="ts">
import { onMounted } from 'vue'
import AppShell from '@/components/layout/AppShell.vue'
import TradingJournalPanel from '@/components/dashboard/TradingJournalPanel.vue'
import { useTradesStore } from '@/stores/trades'

const trades = useTradesStore()
onMounted(() => trades.fetchTrades())
</script>

<template>
  <AppShell>
    <TradingJournalPanel class="h-full" />
  </AppShell>
</template>
