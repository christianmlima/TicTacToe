import { useQuery } from '@tanstack/react-query'
import { getRanking } from '../api/games'
import { styles } from './RankingPage.styles'

const medals = ['🥇', '🥈', '🥉']

export default function RankingPage() {
  const { data: players = [], isLoading } = useQuery({
    queryKey: ['ranking'],
    queryFn: getRanking,
  })

  return (
    <div className={styles.page}>
      <h1 className={styles.title}>Ranking</h1>

      {isLoading ? (
        <p className={styles.center}>Carregando…</p>
      ) : players.length === 0 ? (
        <p className={styles.center}>Nenhuma partida finalizada ainda.</p>
      ) : (
        <div className={styles.list}>
          {players.map((p, i) => (
            <div key={p.playerId} className={styles.row(i === 0)}>
              <span className={styles.pos}>{medals[i] ?? `#${i + 1}`}</span>
              <span className={styles.name}>{p.playerName}</span>
              <div className={styles.stats}>
                <span className={styles.statW}>{p.wins}V</span>
                <span className={styles.statD}>{p.draws}E</span>
                <span className={styles.statL}>{p.losses}D</span>
                <span className={styles.total}>{p.totalGames} jogos</span>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
