import { Menu, Rocket, X } from 'lucide-react'
import { useEffect, useState } from 'react'
import { Link, NavLink, useLocation } from 'react-router-dom'
import './Header.css'

export default function Header() {
  const [menuOpen, setMenuOpen] = useState(false)
  const location = useLocation()

  // Close the mobile menu after the user picks a page.
  useEffect(() => {
    setMenuOpen(false)
  }, [location.pathname])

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

        <nav className={menuOpen ? 'header-nav open' : 'header-nav'}>
          <NavLink to="/projects" className="header-link">Projects</NavLink>
          <div className="header-account">
            <NavLink to="/login" className="header-link">Log in</NavLink>
            <Link to="/register" className="button button-primary">Register</Link>
          </div>
        </nav>
      </div>
    </header>
  )
}
