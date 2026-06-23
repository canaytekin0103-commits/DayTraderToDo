import { defineStore } from 'pinia'
import { ref } from 'vue'
import { tradesApi } from '@/api/trades'
import type { Trade, TradeStats } from '@/types'

export const useTradesStore = defineStore('trades', () => {
  const trades = ref<Trade[]>([])
  const stats = ref<TradeStats | null>(null)
  const loading = ref(false)

  async function fetchTrades() {
    loading.value = true
    try {
      const [tradesData, statsData] = await Promise.all([
        tradesApi.getAll(),
        tradesApi.getStats(),
      ])
      trades.value = tradesData
      stats.value = statsData
    } finally {
      loading.value = false
    }
  }

  return { trades, stats, loading, fetchTrades }
})
