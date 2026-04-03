export interface GameDto {
  id: string
  player1Id: string
  player2Id: string | null
  winnerId: string | null
  isDraw: boolean
  status: 'WaitingForPlayer' | 'InProgress' | 'Finished'
  boardState: string       // 9 chars: X, O, _
  currentTurnSymbol: string
  winningCombo: number[] | null
  createdAt: string
  finishedAt: string | null
}

export interface GameMoveDto {
  id: string
  gameId: string
  playerId: string
  position: number
  moveNumber: number
  symbol: string
  boardSnapshot: string
  playedAt: string
}

export interface PlayerDto {
  id: string
  name: string
  createdAt: string
}

export interface GameHistoryDto {
  id: string
  player1Name: string
  player2Name: string | null
  winnerName: string | null
  isDraw: boolean
  status: string
  createdAt: string
  finishedAt: string | null
}

export interface PlayerStatsDto {
  playerId: string
  playerName: string
  totalGames: number
  wins: number
  draws: number
  losses: number
}

export interface StrategyStatsDto {
  strategy: string
  totalGames: number
  wins: number
  winRate: number
}

export interface DashboardDto {
  playerStats: PlayerStatsDto[]
  strategyStats: StrategyStatsDto[]
  totalGames: number
  totalPlayers: number
}

export interface PagedResult<T> {
  items: T[]
  total: number
}
