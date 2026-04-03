import { cn } from '../lib/cn'

export const styles = {
  card: (isActive: boolean, isWinner: boolean) =>
    cn(
      'flex flex-col items-center gap-2 p-4 rounded-xl border-2 min-w-32 transition-all duration-200',
      'bg-ctp-surface0',
      !isActive && !isWinner && 'border-ctp-surface1',
      isActive && !isWinner && 'border-ctp-lavender shadow-lg shadow-ctp-lavender/20',
      isWinner && 'border-ctp-yellow shadow-lg shadow-ctp-yellow/20',
    ),

  symbol: (symbol: 'X' | 'O') =>
    cn('text-3xl font-bold', symbol === 'X' ? 'text-ctp-blue' : 'text-ctp-peach'),

  name: 'text-sm font-medium text-ctp-text truncate max-w-28',

  badge: 'text-xs px-2 py-0.5 rounded-full bg-ctp-lavender/20 text-ctp-lavender font-medium',

  winBadge: 'text-xs px-2 py-0.5 rounded-full bg-ctp-yellow/20 text-ctp-yellow font-medium',
}
