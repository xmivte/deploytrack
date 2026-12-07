import { ExternalLink, Pencil, Plus, ShieldCheck, Trash2 } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api, ApiError } from '../api/client'
import type { Environment, EnvironmentRequest, PagedResponse, Project, ProjectOverview } from '../api/types'
import { useAuth } from '../auth/useAuth'
import ConfirmDialog from '../components/ConfirmDialog'
import EnvironmentForm from '../components/EnvironmentForm'
import Modal from '../components/Modal'
import './ProjectPage.css'

export default function ProjectPage() {
  const { projectId } = useParams()
  const { user } = useAuth()
  const isAdmin = user?.role === 'Admin'

  const [project, setProject] = useState<Project | null>(null)
  const [environments, setEnvironments] = useState<Environment[]>([])
  const [overview, setOverview] = useState<ProjectOverview | null>(null)
  const [error, setError] = useState('')

  const [creating, setCreating] = useState(false)
  const [editing, setEditing] = useState<Environment | null>(null)
  const [deleting, setDeleting] = useState<Environment | null>(null)

  // Three requests at once: the project itself, its environments with all their fields,
  // and the overview, which adds the version currently running in each environment.
  const load = useCallback(async () => {
    try {
      const [projectData, environmentPage, overviewData] = await Promise.all([
        api<Project>(`/api/projects/${projectId}`),
        api<PagedResponse<Environment>>(`/api/projects/${projectId}/environments?pageSize=50`),
        api<ProjectOverview>(`/api/projects/${projectId}/overview`),
      ])
      setProject(projectData)
      setEnvironments(environmentPage.items)
      setOverview(overviewData)
      setError('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
    }
  }, [projectId])

  useEffect(() => {
    load()
  }, [load])

  async function createEnvironment(request: EnvironmentRequest) {
    await api<Environment>(`/api/projects/${projectId}/environments`, 'POST', request)
    setCreating(false)
    load()
  }

  async function updateEnvironment(request: EnvironmentRequest) {
    await api<Environment>(`/api/projects/${projectId}/environments/${editing!.id}`, 'PUT', request)
    setEditing(null)
    load()
  }

  async function deleteEnvironment() {
    await api<void>(`/api/projects/${projectId}/environments/${deleting!.id}`, 'DELETE')
    load()
  }

  if (error && project == null) {
    return <p className="form-error">{error}</p>
  }

  if (project == null) {
    return <p className="muted">Loading...</p>
  }

  return (
    <>
      <p className="breadcrumbs"><Link to="/projects">Projects</Link> / {project.name}</p>
      <div className="page-header">
        <div>
          <h1>{project.name}</h1>
          {project.description && <p className="muted">{project.description}</p>}
          {project.repositoryUrl && (
            <a href={project.repositoryUrl} className="project-link">
              {project.repositoryUrl} <ExternalLink size={14} aria-hidden="true" />
            </a>
          )}
        </div>
        {isAdmin && (
          <button className="button button-primary" onClick={() => setCreating(true)}>
            <Plus size={16} aria-hidden="true" /> New environment
          </button>
        )}
      </div>

      {environments.length === 0 && <p className="muted">This project has no environments yet.</p>}

      <div className="environment-grid">
        {environments.map((environment) => {
          const running = overview?.environments.find((e) => e.environmentId === environment.id)
          return (
            <article key={environment.id} className="environment-card"
              style={{ borderLeftColor: environment.color ?? 'var(--border)' }}>
              <div className="environment-card-head">
                <h2>{environment.name}</h2>
                {isAdmin && (
                  <span>
                    <button className="icon-button" onClick={() => setEditing(environment)} aria-label={`Edit ${environment.name}`}>
                      <Pencil size={16} />
                    </button>
                    <button className="icon-button" onClick={() => setDeleting(environment)} aria-label={`Delete ${environment.name}`}>
                      <Trash2 size={16} />
                    </button>
                  </span>
                )}
              </div>
              <p className="environment-meta">{environment.type}{environment.region && ` · ${environment.region}`}</p>

              <p className="environment-label">Running version</p>
              {running?.currentVersion ? (
                <>
                  <p className="environment-version">{running.currentVersion}</p>
                  <p className="environment-meta">
                    <code>{running.currentCommitSha?.slice(0, 7)}</code>
                    {running.deployedAt && ` · ${new Date(running.deployedAt).toLocaleDateString()}`}
                  </p>
                </>
              ) : (
                <p className="environment-meta">Nothing deployed yet</p>
              )}

              <div className="environment-card-foot">
                {environment.requiresApproval
                  ? <span className="environment-meta"><ShieldCheck size={14} aria-hidden="true" /> Requires approval</span>
                  : <span />}
                <Link to={`/projects/${projectId}/environments/${environment.id}`}>History</Link>
              </div>
            </article>
          )
        })}
      </div>

      {creating && (
        <Modal title="New environment" onClose={() => setCreating(false)}>
          <EnvironmentForm onSave={createEnvironment} onCancel={() => setCreating(false)} />
        </Modal>
      )}

      {editing && (
        <Modal title="Edit environment" onClose={() => setEditing(null)}>
          <EnvironmentForm environment={editing} onSave={updateEnvironment} onCancel={() => setEditing(null)} />
        </Modal>
      )}

      {deleting && (
        <ConfirmDialog
          title="Delete environment"
          message={`Delete "${deleting.name}"? An environment can only be deleted when it has no deployments.`}
          confirmLabel="Delete"
          onConfirm={deleteEnvironment}
          onClose={() => setDeleting(null)}
        />
      )}
    </>
  )
}
