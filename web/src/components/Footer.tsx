import { BookOpen, Code } from 'lucide-react'
import './Footer.css'

// The API address comes from the build settings, so the same code works locally and on Azure.
const apiDocsUrl = `${import.meta.env.VITE_API_URL ?? 'http://localhost:5233'}/scalar`

export default function Footer() {
  return (
    <footer className="footer">
      <div className="footer-bar container">
        <p>DeployTrack, KTU 2026</p>
        <ul className="footer-links">
          <li>
            <a href={apiDocsUrl}><BookOpen size={14} aria-hidden="true" /> API docs</a>
          </li>
          <li>
            <a href="https://github.com/xmivte/deploytrack"><Code size={14} aria-hidden="true" /> GitHub</a>
          </li>
        </ul>
      </div>
    </footer>
  )
}
