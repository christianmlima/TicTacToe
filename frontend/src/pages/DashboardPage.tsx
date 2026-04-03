import { useQuery } from '@tanstack/react-query'
import { getDashboard } from '../api/games'
import WinChart from '../components/WinChart'
import StrategyChart from '../components/StrategyChart'
import { styles } from './DashboardPage.styles'

export default function DashboardPage() {
  const { data, isLoading } = useQuery({
    queryKey: ['dashboard'],
    queryFn: getDashboard,
  })

  if (isLoading) return <div className={styles.center}>Carregando…</div>
  if (!data) return <div className={styles.center}>Sem dados disponíveis.</div>

  return (
    <div className={styles.page}>
      <h1 className={styles.title}>Dashboard</h1>

      <div className={styles.stats}>
        <div className={styles.statCard}>
          <span className={styles.num}>{data.totalGames}</span>
          <span className={styles.label}>Partidas</span>
        </div>
        <div className={styles.statCard}>
          <span className={styles.num}>{data.totalPlayers}</span>
          <span className={styles.label}>Jogadores</span>
        </div>
      </div>

      <div className={styles.charts}>
        <section className={styles.chartCard}>
          <h2 className={styles.chartTitle}>Vitórias por Jogador</h2>
          <WinChart data={data.playerStats} />
        </section>
        <section className={styles.chartCard}>
          <h2 className={styles.chartTitle}>Estratégia de Abertura</h2>
          <StrategyChart data={data.strategyStats} />
        </section>
      </div>
    </div>
  )
}
