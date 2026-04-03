import { NavLink } from 'react-router-dom'
import { styles } from './Navbar.styles'

const links = [
  { to: '/', label: 'Início', end: true },
  { to: '/dashboard', label: 'Dashboard' },
  { to: '/history', label: 'Histórico' },
  { to: '/ranking', label: 'Ranking' },
]

export default function Navbar() {
  return (
    <nav className={styles.nav}>
      <span className={styles.logo}>⬛ TicTacToe</span>
      <div className={styles.links}>
        {links.map(({ to, label, end }) => (
          <NavLink
            key={to}
            to={to}
            end={end}
            className={({ isActive }) => styles.link(isActive)}
          >
            {label}
          </NavLink>
        ))}
      </div>
    </nav>
  )
}
