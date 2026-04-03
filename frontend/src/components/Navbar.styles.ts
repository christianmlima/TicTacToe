import { cn } from '../lib/cn'

export const styles = {
  nav: 'flex items-center justify-between px-6 py-3 bg-ctp-crust border-b border-ctp-surface0 sticky top-0 z-10',

  logo: 'font-bold text-base text-ctp-text tracking-tight select-none',

  links: 'flex items-center gap-1',

  link: (isActive: boolean) =>
    cn(
      'px-3 py-1.5 rounded-lg text-sm font-medium transition-colors duration-150',
      isActive
        ? 'bg-ctp-surface0 text-ctp-text'
        : 'text-ctp-subtext0 hover:text-ctp-text hover:bg-ctp-surface0/60',
    ),
}
