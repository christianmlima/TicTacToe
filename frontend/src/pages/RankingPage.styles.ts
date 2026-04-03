import { cn } from '../lib/cn'

export const styles = {
  page: 'max-w-2xl mx-auto px-4 py-8 flex flex-col gap-6',
  center: 'flex items-center justify-center min-h-64 text-ctp-subtext0',
  title: 'text-2xl font-bold text-ctp-text',
  list: 'flex flex-col gap-2',
  row: (isFirst: boolean) =>
    cn(
      'flex items-center gap-4 p-4 rounded-xl border transition-colors',
      isFirst
        ? 'bg-ctp-yellow/10 border-ctp-yellow/40'
        : 'bg-ctp-surface0 border-ctp-surface1',
    ),
  pos: 'text-xl w-8 text-center select-none',
  name: 'flex-1 font-medium text-ctp-text',
  stats: 'flex items-center gap-3 text-sm',
  statW: 'font-semibold text-ctp-green',
  statD: 'font-semibold text-ctp-yellow',
  statL: 'font-semibold text-ctp-red',
  total: 'text-ctp-subtext0',
}
