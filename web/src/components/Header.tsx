import { LogOut, Menu, Rocket, UserRound, X } from 'lucide-react'
import { useState } from 'react'
import { Link, NavLink, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'
import './Header.css'

export default function Header() {
  const [menuOpen, setMenuOpen] = useState(false)
  const navigate = useNavigate()
  const { user, logout } = useAuth()

  // Leave the protected page first. Otherwise the page notices the missing user and
  // redirects to the login page instead.
  async function handleLogout() {
    navigate('/')
    await logout()
  }

  return (
    <header className="header">
      <div className="header-bar container">
        <Link to="/" className="header-logo">
          <Rocket size={20} aria-hidden="true" />
          DeployTrack
        </Link>

        {/* Only visible on narrow screens, where the menu is collapsed. */}
        <button
          className="header-toggle"
          onClick={() => setMenuOpen(!menuOpen)}
          aria-label={menuOpen ? 'Close menu' : 'Open menu'}
          aria-expanded={menuOpen}
        >
          {menuOpen ? <X size={22} /> : <Menu size={22} />}
        </button>

        {/* Clicking any link or button inside the menu also closes it on mobile. */}
        <nav className={menuOpen ? 'header-nav open' : 'header-nav'} onClick={() => setMenuOpen(false)}>
          {user && <NavLink to="/projects" className="header-link">Projects</NavLink>}
          {user?.role === 'Admin' && <NavLink to="/users" className="header-link">Users</NavLink>}

          {user ? (
            <div className="header-account">
              <span className="header-user">
                <UserRound size={16} aria-hidden="true" />
                {user.email} <span className="header-role">{user.role}</span>
              </span>
              <button className="button" onClick={handleLogout}>
                <LogOut size={16} aria-hidden="true" /> Log out
              </button>
            </div>
          ) : (
            <div className="header-account">
              <NavLink to="/login" className="header-link">Log in</NavLink>
              <Link to="/register" className="button button-primary">Register</Link>
            </div>
          )}
        </nav>
      </div>
    </header>
  )
}
