import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { WatchlistSymbol } from '@/types'

export const useWatchlistStore = defineStore('watchlist', () => {
  const symbols = ref<WatchlistSymbol[]>([
    { symbol: 'EURUSD', price: 1.0842, change: 0.0012, changePercent: 0.11 },
    { symbol: 'GBPUSD', price: 1.2634, change: -0.0023, changePercent: -0.18 },
    { symbol: 'USDJPY', price: 157.82, change: 0.34, changePercent: 0.22 },
    { symbol: 'XAUUSD', price: 2341.5, change: 12.3, changePercent: 0.53 },
    { symbol: 'BTCUSD', price: 64250, change: -420, changePercent: -0.65 },
    { symbol: 'NAS100', price: 18234.5, change: 89.2, changePercent: 0.49 },
  ])

  function addSymbol(symbol: string) {
    if (symbols.value.some((s) => s.symbol === symbol.toUpperCase())) return
    symbols.value.push({
      symbol: symbol.toUpperCase(),
      price: 0,
      change: 0,
      changePercent: 0,
    })
  }

  function removeSymbol(symbol: string) {
    symbols.value = symbols.value.filter((s) => s.symbol !== symbol)
  }

  return { symbols, addSymbol, removeSymbol }
})
