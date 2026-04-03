import { PieChart, Pie, Cell, Tooltip, Legend, ResponsiveContainer } from 'recharts'
import type { StrategyStatsDto } from '../types'
import { styles } from './StrategyChart.styles'

const COLORS = ['#89b4fa', '#a6e3a1', '#f9e2af']

export default function StrategyChart({ data }: { data: StrategyStatsDto[] }) {
  if (!data.length) return <p className={styles.empty}>Sem dados ainda.</p>
  const pieData = data.map(d => ({ name: d.strategy, value: d.totalGames, winRate: d.winRate }))
  return (
    <div className={styles.wrapper}>
      <ResponsiveContainer width="100%" height="100%">
        <PieChart>
          <Pie
            data={pieData}
            dataKey="value"
            nameKey="name"
            cx="50%"
            cy="50%"
            outerRadius={90}
            label={({ name, payload }) => `${name} (${(payload as any).winRate}%)`}
            labelLine={false}
          >
            {pieData.map((_, i) => <Cell key={i} fill={COLORS[i % COLORS.length]} />)}
          </Pie>
          <Tooltip
            contentStyle={{ background: '#1e1e2e', border: '1px solid #313244', color: '#cdd6f4' }}
            formatter={(v, n, p) => [`${v} partidas (${p.payload.winRate}% win)`, n]}
          />
          <Legend wrapperStyle={{ color: '#a6adc8', fontSize: 12 }} />
        </PieChart>
      </ResponsiveContainer>
    </div>
  )
}
