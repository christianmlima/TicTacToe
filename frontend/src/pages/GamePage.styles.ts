import { cn } from '../lib/cn'

export const styles = {
  page: 'max-w-3xl mx-auto px-4 py-8 flex flex-col gap-6',

  center: 'flex items-center justify-center min-h-64 text-ctp-subtext0',

  header: 'flex flex-col items-center gap-1',

  gameId: 'text-xs text-ctp-overlay1 font-mono',

  status: (gameStatus: string, isDraw: boolean, isMyTurn: boolean) =>
    cn(
      'text-lg font-semibold',
      gameStatus === 'WaitingForPlayer' && 'text-ctp-overlay1',
      gameStatus === 'InProgress' && isMyTurn && 'text-ctp-lavender',
      gameStatus === 'InProgress' && !isMyTurn && 'text-ctp-subtext0',
      gameStatus === 'Finished' && isDraw && 'text-ctp-yellow',
      gameStatus === 'Finished' && !isDraw && 'text-ctp-green',
    ),

  players: 'flex items-center justify-center gap-4',

  vs: 'text-xl font-bold text-ctp-surface2',

  waiting: [
    'flex items-center justify-center min-w-32 p-4 rounded-xl',
    'border-2 border-dashed border-ctp-surface1 text-ctp-overlay1 text-sm',
  ].join(' '),

  main: 'flex flex-col sm:flex-row items-start justify-center gap-8',

  error: 'text-ctp-red text-sm text-center',
}
