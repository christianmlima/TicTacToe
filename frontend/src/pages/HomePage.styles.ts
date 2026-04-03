export const styles = {
  page: 'max-w-2xl mx-auto px-4 py-10 flex flex-col gap-8',
  title: 'text-4xl font-bold text-ctp-text text-center',
  sections: 'grid grid-cols-1 sm:grid-cols-2 gap-4',
  card: 'flex flex-col gap-3 p-6 rounded-2xl bg-ctp-surface0 border border-ctp-surface1',
  cardTitle: 'text-lg font-semibold text-ctp-text',
  input: [
    'w-full px-3 py-2 rounded-lg bg-ctp-surface1 border border-ctp-surface2',
    'text-ctp-text placeholder:text-ctp-overlay1',
    'focus:outline-none focus:border-ctp-lavender transition-colors',
  ].join(' '),
  btn: [
    'px-4 py-2 rounded-lg bg-ctp-mauve text-ctp-crust font-semibold',
    'hover:bg-ctp-mauve/80 disabled:opacity-40 disabled:cursor-not-allowed transition-colors',
  ].join(' '),
  error: 'text-ctp-red text-sm text-center',
  activeSection: 'flex flex-col gap-3',
  activeTitle: 'text-base font-semibold text-ctp-text',
  gameList: 'flex flex-col gap-2',
  gameItem: 'flex items-center gap-2 p-3 rounded-xl bg-ctp-surface0 border border-ctp-surface1',
  gameId: 'text-xs font-mono text-ctp-subtext0 flex-1 truncate',
  inputSm: [
    'px-2 py-1.5 rounded-lg bg-ctp-surface1 border border-ctp-surface2 text-sm',
    'text-ctp-text placeholder:text-ctp-overlay1',
    'focus:outline-none focus:border-ctp-lavender transition-colors w-28',
  ].join(' '),
  btnSm: [
    'px-3 py-1.5 rounded-lg bg-ctp-mauve text-ctp-crust text-sm font-medium',
    'hover:bg-ctp-mauve/80 transition-colors whitespace-nowrap',
  ].join(' '),
}
