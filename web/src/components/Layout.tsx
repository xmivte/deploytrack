import { Outlet } from 'react-router-dom'
import Footer from './Footer'
import Header from './Header'

export default function Layout() {
  return (
    <div className="layout">
      <Header />
      {/* The current page is rendered here. */}
      <main className="content container">
        <Outlet />
      </main>
      <Footer />
    </div>
  )
}
