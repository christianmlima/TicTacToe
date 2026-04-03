import { useState } from 'react'
import { useParams, useLocation } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { getGame, makeMove, getGameMoves } from '../api/games'
import { useGameHub } from '../hooks/useGameHub'
import Board from '../components/Board'
import PlayerCard from '../components/PlayerCard'
import MoveLog from '../components/MoveLog'
import type { GameMoveDto } from '../types'
import { styles } from './GamePage.styles'

interface LocationState { playerId: string; playerName: string }

export default function GamePage() {
  const { id } = useParams<{ id: string }>()
  const location = useLocation()
  const state = location.state as LocationState | null
  const queryClient = useQueryClient()
  const playerId = state?.playerId ?? ''

  const [players] = useState<Record<string, string>>(
    state ? { [state.playerId]: state.playerName } : {},
  )

  const { data: game, isLoading, isError } = useQuery({
    queryKey: ['game', id],
    queryFn: () => getGame(id!),
    enabled: !!id,
  })

  const { data: moves = [] } = useQuery({
    queryKey: ['game-moves', id],
    queryFn: () => getGameMoves(id!),
    enabled: !!id,
  })

  const { mutate: doMove, error: moveError } = useMutation({
    mutationFn: (position: number) => makeMove(id!, playerId, position),
    onSuccess: updated => queryClient.setQueryData(['game', id], updated),
  })

  useGameHub(id, {
    onPlayerJoined: g => queryClient.setQueryData(['game', id], g),
    onMoveMade: ({ game: g, move }) => {
      queryClient.setQueryData(['game', id], g)
      queryClient.setQueryData<GameMoveDto[]>(['game-moves', id], prev => [...(prev ?? []), move])
    },
    onGameFinished: g => queryClient.setQueryData(['game', id], g),
  })

  const handleCellClick = (position: number) => {
    if (!game || game.status !== 'InProgress') return
    if (game.currentTurnSymbol === 'X' && game.player1Id !== playerId) return
    if (game.currentTurnSymbol === 'O' && game.player2Id !== playerId) return
    doMove(position)
  }

  if (isLoading) return <div className={styles.center}>Carregando partida…</div>
  if (isError || !game) return <div className={styles.center}>Partida não encontrada.</div>

  const isMyTurn =
    game.status === 'InProgress' &&
    ((game.currentTurnSymbol === 'X' && game.player1Id === playerId) ||
     (game.currentTurnSymbol === 'O' && game.player2Id === playerId))

  const statusText =
    game.status === 'WaitingForPlayer' ? 'Aguardando segundo jogador…'
    : game.status === 'Finished'
      ? game.isDraw ? 'Empate!' : 'Vitória!'
      : isMyTurn ? 'Sua vez!' : 'Vez do oponente…'

  const moveErrorMsg = (moveError as any)?.response?.data?.detail

  return (
    <div className={styles.page}>
      <div className={styles.header}>
        <p className={styles.gameId}>Partida: <code>{game.id}</code></p>
        <p className={styles.status(game.status, game.isDraw, isMyTurn)}>{statusText}</p>
      </div>

      <div className={styles.players}>
        <PlayerCard
          name={players[game.player1Id] ?? 'Jogador 1'}
          symbol="X"
          isActive={game.status === 'InProgress' && game.currentTurnSymbol === 'X'}
          isWinner={game.status === 'Finished' && game.winnerId === game.player1Id}
        />
        <span className={styles.vs}>VS</span>
        {game.player2Id ? (
          <PlayerCard
            name={players[game.player2Id] ?? 'Jogador 2'}
            symbol="O"
            isActive={game.status === 'InProgress' && game.currentTurnSymbol === 'O'}
            isWinner={game.status === 'Finished' && game.winnerId === game.player2Id}
          />
        ) : (
          <div className={styles.waiting}>Aguardando…</div>
        )}
      </div>

      <div className={styles.main}>
        <Board
          boardState={game.boardState}
          winningCombo={game.winningCombo}
          currentTurnSymbol={game.currentTurnSymbol}
          onCellClick={handleCellClick}
          disabled={!isMyTurn || game.status !== 'InProgress'}
        />
        <MoveLog moves={moves} players={players} />
      </div>

      {moveErrorMsg && <p className={styles.error}>{moveErrorMsg}</p>}
    </div>
  )
}
