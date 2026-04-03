import api from './client'
import type { GameDto, GameMoveDto, PagedResult, GameHistoryDto, PlayerStatsDto, DashboardDto, PlayerDto } from '../types'

// Games
export const createGame = (playerName: string) =>
  api.post<GameDto>('/games', { playerName }).then(r => r.data)

export const getActiveGames = () =>
  api.get<GameDto[]>('/games/active').then(r => r.data)

export const getGame = (id: string) =>
  api.get<GameDto>(`/games/${id}`).then(r => r.data)

export const joinGame = (id: string, playerName: string) =>
  api.post<GameDto>(`/games/${id}/join`, { playerName }).then(r => r.data)

export const makeMove = (id: string, playerId: string, position: number) =>
  api.post<GameDto>(`/games/${id}/move`, { playerId, position }).then(r => r.data)

export const getGameMoves = (id: string) =>
  api.get<GameMoveDto[]>(`/games/${id}/moves`).then(r => r.data)

// Stats
export const getDashboard = () =>
  api.get<DashboardDto>('/stats/dashboard').then(r => r.data)

export const getHistory = (page = 1, pageSize = 20) =>
  api.get<PagedResult<GameHistoryDto>>('/stats/history', { params: { page, pageSize } }).then(r => r.data)

export const getRanking = () =>
  api.get<PlayerStatsDto[]>('/stats/ranking').then(r => r.data)

// Players
export const getPlayers = () =>
  api.get<PlayerDto[]>('/players').then(r => r.data)
