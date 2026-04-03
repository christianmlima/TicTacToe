import { cn } from '../lib/cn'

export const styles = {
  grid: 'grid grid-cols-3 gap-2 w-72',

  cell: (symbol: string, isWinning: boolean) =>
    cn(
      'aspect-square flex items-center justify-center text-4xl font-bold rounded-xl',
      'border-2 transition-all duration-150',
      !symbol && [
        'bg-ctp-surface0 border-ctp-surface1',
        'hover:bg-ctp-surface1 hover:border-ctp-surface2',
        'cursor-pointer',
      ],
      symbol && 'cursor-default',
      symbol === 'X' && !isWinning && 'bg-ctp-blue/10 border-ctp-blue/30 text-ctp-blue',
      symbol === 'O' && !isWinning && 'bg-ctp-peach/10 border-ctp-peach/30 text-ctp-peach',
      isWinning && 'bg-ctp-green/20 border-ctp-green',
      isWinning && symbol === 'X' && 'text-ctp-blue',
      isWinning && symbol === 'O' && 'text-ctp-peach',
      'disabled:opacity-60 disabled:cursor-not-allowed',
    ),
}
