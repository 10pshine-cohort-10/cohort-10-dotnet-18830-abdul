import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/useAuth'
import Avatar from './Avatar'
import Icon from './Icon'

const NAV_ITEMS = [
  { to: '/dashboard', label: 'Dashboard', icon: 'dashboard' },
  { to: '/tasks', label: 'Tasks', icon: 'tasks' },
  { to: '/profile', label: 'Profile', icon: 'profile' },
]

/** Login ke baad ke saare pages ka frame: baayen sidebar (mobile par upar), daayen page ka content. */
export default function Layout() {
  const { user, isAdmin, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login', { replace: true })
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand-mark">
          <span className="brand-logo">✓</span>
          Taskboard
        </div>

        <nav className="side-nav" aria-label="Main">
          {NAV_ITEMS.map((item) => (
            <NavLink key={item.to} to={item.to}>
              <Icon name={item.icon} />
              {item.label}
            </NavLink>
          ))}
        </nav>

        <div className="side-user">
          <Avatar name={user?.fullName} size="sm" />
          <div className="side-user-text">
            <span className="side-user-name">{user?.fullName}</span>
            <span className="side-user-role">{isAdmin ? 'Admin' : 'Member'}</span>
          </div>
          <button type="button" className="btn-icon" onClick={handleLogout} title="Log out" aria-label="Log out">
            <Icon name="logout" />
          </button>
        </div>
      </aside>

      <main className="page">
        <Outlet />
      </main>
    </div>
  )
}
