export type TodoStatus = 'Pending' | 'Completed'
export type TradeDirection = 'Buy' | 'Sell'
export type TradeResult = 'Win' | 'Loss' | 'Breakeven'

export interface TaskItem {
  id: number
  title: string
  description?: string | null
  status: TodoStatus
  createdDate: string
}

export interface Trade {
  id: number
  tradeDate: string
  pair: string
  direction: TradeDirection
  riskReward: number
  result: TradeResult
  notes?: string | null
}

export interface Strategy {
  id: number
  name: string
  description?: string | null
  entryRules?: string | null
  exitRules?: string | null
  riskManagementRules?: string | null
}

export interface TradeStats {
  totalTrades: number
  winningTrades: number
  losingTrades: number
  winRate: number
  averageRR: number
}

export interface DailyGoal {
  id: string
  label: string
  target: number
  current: number
  unit: string
}

export interface ChecklistItem {
  id: string
  label: string
  checked: boolean
  category: 'pre-market' | 'during' | 'post-market'
}

export interface WatchlistSymbol {
  symbol: string
  price: number
  change: number
  changePercent: number
}
