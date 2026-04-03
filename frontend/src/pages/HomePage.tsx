import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useQuery, useMutation } from '@tanstack/react-query'
import { createGame, joinGame, getActiveGames } from '../api/games'
import { styles } from './HomePage.styles'

export default function HomePage() {
  const navigate = useNavigate()
  const [playerName, setPlayerName] = useState('')
  const [joinId, setJoinId] = useState('')
  const [joinName, setJoinName] = useState('')

  const { data: activeGames = [] } = useQuery({
    queryKey: ['active-games'],
    queryFn: getActiveGames,
    refetchInterval: 5_000,
  })

  const createMutation = useMutation({ mutationFn: createGame })
  const joinMutation = useMutation({
    mutationFn: ({ id, name }: { id: string; name: string }) => joinGame(id, name),
  })

  const handleCreate = async () => {
    if (!playerName.trim()) return
    try {
      const game = await createMutation.mutateAsync(playerName.trim())
      navigate(`/game/${game.id}`, { state: { playerId: game.player1Id, playerName: playerName.trim() } })
    } catch {}
  }

  const handleJoin = async (gameId: string, name: string) => {
    if (!name.trim()) return
    try {
      const game = await joinMutation.mutateAsync({ id: gameId, name: name.trim() })
      navigate(`/game/${game.id}`, { state: { playerId: game.player2Id, playerName: name.trim() } })
    } catch {}
  }

  const error =
    (createMutation.error as any)?.response?.data?.detail ??
    (joinMutation.error as any)?.response?.data?.detail

  const loading = createMutation.isPending || joinMutation.isPending
  const waiting = activeGames.filter(g => g.status === 'WaitingForPlayer')

  return (
    <div className={styles.page}>
      <h1 className={styles.title}>Jogo da Velha</h1>

      <div className={styles.sections}>
        <section className={styles.card}>
          <h2 className={styles.cardTitle}>Nova Partida</h2>
          <input
            className={styles.input}
            placeholder="Seu nome"
            value={playerName}
            onChange={e => setPlayerName(e.target.value)}
            onKeyDown={e => e.key === 'Enter' && handleCreate()}
          />
          <button className={styles.btn} onClick={handleCreate} disabled={loading || !playerName.trim()}>
            Criar Partida
          </button>
        </section>

        <section className={styles.card}>
          <h2 className={styles.cardTitle}>Entrar por ID</h2>
          <input
            className={styles.input}
            placeholder="ID da partida"
            value={joinId}
            onChange={e => setJoinId(e.target.value)}
          />
          <input
            className={styles.input}
            placeholder="Seu nome"
            value={joinName}
            onChange={e => setJoinName(e.target.value)}
            onKeyDown={e => e.key === 'Enter' && handleJoin(joinId, joinName)}
          />
          <button
            className={styles.btn}
            onClick={() => handleJoin(joinId, joinName)}
            disabled={loading || !joinId.trim() || !joinName.trim()}
          >
            Entrar
          </button>
        </section>
      </div>

      {error && <p className={styles.error}>{error}</p>}

      {waiting.length > 0 && (
        <section className={styles.activeSection}>
          <h2 className={styles.activeTitle}>Partidas Aguardando Jogador</h2>
          <div className={styles.gameList}>
            {waiting.map(g => (
              <div key={g.id} className={styles.gameItem}>
                <span className={styles.gameId}>ID: {g.id.slice(0, 8)}…</span>
                <input
                  className={styles.inputSm}
                  placeholder="Seu nome"
                  onKeyDown={e => {
                    if (e.key === 'Enter') handleJoin(g.id, (e.target as HTMLInputElement).value)
                  }}
                />
                <button
                  className={styles.btnSm}
                  onClick={e => handleJoin(g.id, (e.currentTarget.previousSibling as HTMLInputElement).value)}
                >
                  Entrar
                </button>
              </div>
            ))}
          </div>
        </section>
      )}
    </div>
  )
}
