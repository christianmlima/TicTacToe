import type { GameMoveDto } from '../types'
import { styles } from './MoveLog.styles'

interface MoveLogProps {
  moves: GameMoveDto[]
  players: Record<string, string>
}

export default function MoveLog({ moves, players }: MoveLogProps) {
  return (
    <div className={styles.container}>
      <h3 className={styles.title}>Log de Jogadas</h3>
      {moves.length === 0 ? (
        <p className={styles.empty}>Nenhuma jogada ainda.</p>
      ) : (
        <ul className={styles.list}>
          {[...moves].reverse().map(m => (
            <li key={m.id} className={styles.item}>
              <span className={styles.sym(m.symbol)}>{m.symbol}</span>
              <span className={styles.text}>
                <strong className="text-ctp-text font-medium">{players[m.playerId] ?? 'Jogador'}</strong>
                {' '}pos{' '}
                <strong className="text-ctp-text font-medium">{m.position}</strong>
              </span>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
