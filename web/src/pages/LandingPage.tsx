import { CheckCircle, FolderGit2, History } from 'lucide-react'
import { Link } from 'react-router-dom'
import landingImage from '../assets/landing.svg'
import './LandingPage.css'

const features = [
  { icon: FolderGit2, title: 'Projects', text: 'All projects and the environments they are deployed to.' },
  { icon: CheckCircle, title: 'Approvals', text: 'Protected environments need a release manager to approve.' },
  { icon: History, title: 'History', text: 'Who deployed which version, where and when.' },
]

export default function LandingPage() {
  return (
    <>
      <section className="landing-intro">
        <div>
          <h1>Know what runs where.</h1>
          <p className="muted">
            Register deployments in one place and control who may deploy to protected environments.
          </p>
          <div className="landing-actions">
            <Link to="/register" className="button button-primary">Get started</Link>
            <Link to="/login" className="button">Log in</Link>
          </div>
        </div>
        <img src={landingImage} alt="Environments with the version running in each" />
      </section>

      <section className="landing-features">
        {features.map((feature) => (
          <div key={feature.title} className="landing-feature">
            <feature.icon size={20} className="landing-feature-icon" aria-hidden="true" />
            <h2>{feature.title}</h2>
            <p className="muted">{feature.text}</p>
          </div>
        ))}
      </section>
    </>
  )
}
