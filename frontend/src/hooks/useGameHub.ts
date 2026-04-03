import { useEffect, useRef } from 'react'
import { HubConnectionBuilder, HubConnection, LogLevel } from '@microsoft/signalr'
import type { GameDto, GameMoveDto } from '../types'

interface GameHubCallbacks {
  onPlayerJoined?: (game: GameDto) => void
  onMoveMade?: (payload: { game: GameDto; move: GameMoveDto }) => void
  onGameFinished?: (game: GameDto) => void
}

export function useGameHub(gameId: string | undefined, callbacks: GameHubCallbacks) {
  const connectionRef = useRef<HubConnection | null>(null)

  const callbacksRef = useRef(callbacks)
  callbacksRef.current = callbacks

  useEffect(() => {
    if (!gameId) return

    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/game')
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()

    connection.on('PlayerJoined', (game: GameDto) => callbacksRef.current.onPlayerJoined?.(game))
    connection.on('MoveMade', (payload: { game: GameDto; move: GameMoveDto }) => callbacksRef.current.onMoveMade?.(payload))
    connection.on('GameFinished', (game: GameDto) => callbacksRef.current.onGameFinished?.(game))

    connection.start().then(() => connection.invoke('JoinGame', gameId))

    connectionRef.current = connection

    return () => {
      connection.invoke('LeaveGame', gameId).catch(() => {})
      connection.stop()
    }
  }, [gameId])
}
