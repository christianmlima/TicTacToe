import { cn } from '../lib/cn'

export const styles = {
  container: 'flex flex-col gap-2 min-w-48',

  title: 'text-xs font-semibold uppercase tracking-wider text-ctp-subtext0',

  empty: 'text-sm text-ctp-overlay1',

  list: 'flex flex-col gap-0 max-h-72 overflow-y-auto',

  item: 'flex items-center gap-2 text-sm py-1.5 border-b border-ctp-surface0 last:border-0',

  sym: (symbol: string) =>
    cn(
      'text-xs font-bold w-5 h-5 flex items-center justify-center rounded shrink-0',
      symbol === 'X' ? 'text-ctp-blue bg-ctp-blue/10' : 'text-ctp-peach bg-ctp-peach/10',
    ),

  text: 'text-ctp-subtext1 leading-tight',
}
