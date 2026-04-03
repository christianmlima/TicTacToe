import { BarChart, Bar, XAxis, YAxis, Tooltip, Legend, ResponsiveContainer } from 'recharts'
import type { PlayerStatsDto } from '../types'
import { styles } from './WinChart.styles'

const COLORS = { wins: '#a6e3a1', draws: '#f9e2af', losses: '#f38ba8' }

export default function WinChart({ data }: { data: PlayerStatsDto[] }) {
  if (!data.length) return <p className={styles.empty}>Sem dados ainda.</p>
  return (
    <div className={styles.wrapper}>
      <ResponsiveContainer width="100%" height="100%">
        <BarChart data={data} margin={{ top: 5, right: 10, left: -10, bottom: 5 }}>
          <XAxis dataKey="playerName" tick={{ fill: '#a6adc8', fontSize: 12 }} />
          <YAxis tick={{ fill: '#a6adc8', fontSize: 12 }} allowDecimals={false} />
          <Tooltip contentStyle={{ background: '#1e1e2e', border: '1px solid #313244', color: '#cdd6f4' }} />
          <Legend wrapperStyle={{ color: '#a6adc8', fontSize: 12 }} />
          <Bar dataKey="wins" name="Vitórias" fill={COLORS.wins} radius={[4, 4, 0, 0]} />
          <Bar dataKey="draws" name="Empates" fill={COLORS.draws} radius={[4, 4, 0, 0]} />
          <Bar dataKey="losses" name="Derrotas" fill={COLORS.losses} radius={[4, 4, 0, 0]} />
        </BarChart>
      </ResponsiveContainer>
    </div>
  )
}
