import { FolderGit2, Pencil, Plus, Search, Trash2 } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api, ApiError } from '../api/client'
import type { PagedResponse, Project, ProjectRequest } from '../api/types'
import { useAuth } from '../auth/useAuth'
import ConfirmDialog from '../components/ConfirmDialog'
import Modal from '../components/Modal'
import Pagination from '../components/Pagination'
import ProjectForm from '../components/ProjectForm'
import './ProjectsPage.css'

const PAGE_SIZE = 9

export default function ProjectsPage() {
  const { user } = useAuth()
  const isAdmin = user?.role === 'Admin'

  const [search, setSearch] = useState('')
  const [page, setPage] = useState(1)
  const [result, setResult] = useState<PagedResponse<Project> | null>(null)
  const [error, setError] = useState('')

  // Which modal is open: creating, editing a project, or confirming a delete.
  const [creating, setCreating] = useState(false)
  const [editing, setEditing] = useState<Project | null>(null)
  const [deleting, setDeleting] = useState<Project | null>(null)

  const load = useCallback(async () => {
    const query = new URLSearchParams({ page: String(page), pageSize: String(PAGE_SIZE) })
    if (search.trim() !== '') {
      query.set('search', search.trim())
    }

    try {
      setResult(await api<PagedResponse<Project>>(`/api/projects?${query}`))
      setError('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
    }
  }, [page, search])

  // Reload whenever the page or the search text changes.
  useEffect(() => {
    load()
  }, [load])

  async function createProject(request: ProjectRequest) {
    await api<Project>('/api/projects', 'POST', request)
    setCreating(false)
    load()
  }

  async function updateProject(request: ProjectRequest) {
    await api<Project>(`/api/projects/${editing!.id}`, 'PUT', request)
    setEditing(null)
    load()
  }

  async function deleteProject() {
    await api<void>(`/api/projects/${deleting!.id}`, 'DELETE')
    load()
  }

  return (
    <>
      <div className="page-header">
        <h1>Projects</h1>
        {isAdmin && (
          <button className="button button-primary" onClick={() => setCreating(true)}>
            <Plus size={16} aria-hidden="true" /> New project
          </button>
        )}
      </div>

      <div className="field projects-search">
        <label htmlFor="search">Search</label>
        <div className="search-box">
          <Search size={16} aria-hidden="true" />
          <input id="search" type="search" placeholder="Name or description"
            value={search} onChange={(e) => { setSearch(e.target.value); setPage(1) }} />
        </div>
      </div>

      {error && <p className="form-error">{error}</p>}

      {result && result.items.length === 0 && <p className="muted">No projects found.</p>}

      <div className="project-grid">
        {result?.items.map((project) => (
          <article key={project.id} className="project-card">
            <div className="project-card-top">
              {project.logoUrl
                ? <img src={project.logoUrl} alt="" className="project-logo" />
                : <FolderGit2 size={32} className="project-logo-placeholder" aria-hidden="true" />}
              <div>
                <h2><Link to={`/projects/${project.id}`}>{project.name}</Link></h2>
                {project.repositoryUrl && <p className="project-repo">{project.repositoryUrl.replace('https://', '')}</p>}
              </div>
            </div>
            <p className="project-description muted">{project.description ?? 'No description.'}</p>
            <div className="project-card-bottom">
              <span className="muted">Created {new Date(project.createdAt).toLocaleDateString()}</span>
              {isAdmin && (
                <span>
                  <button className="icon-button" onClick={() => setEditing(project)} aria-label={`Edit ${project.name}`}>
                    <Pencil size={16} />
                  </button>
                  <button className="icon-button" onClick={() => setDeleting(project)} aria-label={`Delete ${project.name}`}>
                    <Trash2 size={16} />
                  </button>
                </span>
              )}
            </div>
          </article>
        ))}
      </div>

      {result && <Pagination page={result.page} totalPages={result.totalPages} onChange={setPage} />}

      {creating && (
        <Modal title="New project" onClose={() => setCreating(false)}>
          <ProjectForm onSave={createProject} onCancel={() => setCreating(false)} />
        </Modal>
      )}

      {editing && (
        <Modal title="Edit project" onClose={() => setEditing(null)}>
          <ProjectForm project={editing} onSave={updateProject} onCancel={() => setEditing(null)} />
        </Modal>
      )}

      {deleting && (
        <ConfirmDialog
          title="Delete project"
          message={`Delete "${deleting.name}"? A project can only be deleted after all its environments are removed.`}
          confirmLabel="Delete"
          onConfirm={deleteProject}
          onClose={() => setDeleting(null)}
        />
      )}
    </>
  )
}
