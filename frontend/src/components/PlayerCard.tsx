import { styles } from './PlayerCard.styles'

interface PlayerCardProps {
  name: string
  symbol: 'X' | 'O'
  isActive: boolean
  isWinner?: boolean
}

export default function PlayerCard({ name, symbol, isActive, isWinner = false }: PlayerCardProps) {
  return (
    <div className={styles.card(isActive, isWinner)}>
      <span className={styles.symbol(symbol)}>{symbol}</span>
      <span className={styles.name}>{name}</span>
      {isActive && !isWinner && <span className={styles.badge}>Sua vez</span>}
      {isWinner && <span className={styles.winBadge}>Vencedor!</span>}
    </div>
  )
}
