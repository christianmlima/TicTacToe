import { styles } from './Board.styles'

interface BoardProps {
  boardState: string
  winningCombo: number[] | null
  currentTurnSymbol: string
  onCellClick?: (pos: number) => void
  disabled?: boolean
}

export default function Board({ boardState, winningCombo, onCellClick, disabled }: BoardProps) {
  return (
    <div className={styles.grid}>
      {Array.from({ length: 9 }, (_, i) => {
        const symbol = boardState[i] === '_' ? '' : boardState[i]
        const isWinning = winningCombo?.includes(i) ?? false
        return (
          <button
            key={i}
            className={styles.cell(symbol, isWinning)}
            onClick={() => onCellClick?.(i)}
            disabled={disabled || !!symbol}
          >
            {symbol}
          </button>
        )
      })}
    </div>
  )
}
