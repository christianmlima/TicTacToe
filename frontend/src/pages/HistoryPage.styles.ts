import { cn } from '../lib/cn'

export const styles = {
  page: 'max-w-4xl mx-auto px-4 py-8 flex flex-col gap-6',
  center: 'flex items-center justify-center min-h-64 text-ctp-subtext0',
  title: 'text-2xl font-bold text-ctp-text',
  table: 'w-full text-sm border-collapse',
  th: 'text-left py-2 px-4 text-ctp-subtext0 font-medium border-b border-ctp-surface1',
  td: 'py-2 px-4 border-b border-ctp-surface1 text-ctp-text',
  result: (isDraw: boolean, hasWinner: boolean) =>
    cn(
      'py-2 px-4 border-b border-ctp-surface1 font-medium',
      isDraw && 'text-ctp-yellow',
      hasWinner && !isDraw && 'text-ctp-green',
      !isDraw && !hasWinner && 'text-ctp-subtext0',
    ),
  pagination: 'flex items-center justify-center gap-4',
  pageBtn: [
    'px-3 py-1.5 rounded-lg bg-ctp-surface0 border border-ctp-surface1 text-sm text-ctp-text',
    'hover:bg-ctp-surface1 disabled:opacity-40 disabled:cursor-not-allowed transition-colors',
  ].join(' '),
  pageInfo: 'text-sm text-ctp-subtext0',
}
