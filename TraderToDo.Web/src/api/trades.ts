import { api } from './client'
import type { Trade, TradeStats } from '@/types'

export const tradesApi = {
  getAll: () => api.get<Trade[]>('/trades'),
  create: (trade: Omit<Trade, 'id'>) => api.post<Trade>('/trades', trade),
  getStats: () => api.get<TradeStats>('/stats'),
}
