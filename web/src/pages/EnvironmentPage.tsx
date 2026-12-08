import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api, ApiError } from '../api/client'
import {
  can, deploymentStatuses,
  type Deployment, type DeploymentRequest, type DeploymentStatus, type Environment, type PagedResponse, type Project,
} from '../api/types'
import CompleteForm from '../components/CompleteForm'
import ConfirmDialog from '../components/ConfirmDialog'
import DeploymentForm from '../components/DeploymentForm'
import Modal from '../components/Modal'
import Pagination from '../components/Pagination'
import StatusBadge from '../components/StatusBadge'
import './EnvironmentPage.css'

const PAGE_SIZE = 10

// The actions a release manager or admin confirms in a dialog before they are sent.
type StatusAction = 'approve' | 'reject' | 'cancel'

const actionText: Record<StatusAction, { title: string; button: string; danger: boolean }> = {
  approve: { title: 'Approve deployment', button: 'Approve', danger: false },
  reject: { title: 'Reject deployment', button: 'Reject', danger: true },
  cancel: { title: 'Cancel deployment', button: 'Cancel deployment', danger: true },
}

// Only one dialog is open at a time; this says which one and for which deployment.
type Dialog =
  | { kind: 'create' }
  | { kind: 'edit'; deployment: Deployment }
  | { kind: 'details'; deployment: Deployment }
  | { kind: 'complete'; deployment: Deployment }
  | { kind: 'delete'; deployment: Deployment }
  | { kind: 'status'; action: StatusAction; deployment: Deployment }

export default function EnvironmentPage() {
  const { projectId, environmentId } = useParams()
  const basePath = `/api/projects/${projectId}/environments/${environmentId}`

  const [project, setProject] = useState<Project | null>(null)
  const [environment, setEnvironment] = useState<Environment | null>(null)
  const [result, setResult] = useState<PagedResponse<Deployment> | null>(null)
  const [error, setError] = useState('')

  const [status, setStatus] = useState<DeploymentStatus | ''>('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [page, setPage] = useState(1)

  const [dialog, setDialog] = useState<Dialog | null>(null)

  // The project and environment only give the page its title and breadcrumbs.
  useEffect(() => {
    Promise.all([
      api<Project>(`/api/projects/${projectId}`),
      api<Environment>(`/api/projects/${projectId}/environments/${environmentId}`),
    ])
      .then(([projectData, environmentData]) => {
        setProject(projectData)
        setEnvironment(environmentData)
      })
      .catch((err) => setError(err instanceof ApiError ? err.message : 'Could not reach the server.'))
  }, [projectId, environmentId])

  const loadDeployments = useCallback(async () => {
    // The filters are passed to the API, which does the filtering and paging.
    const query = new URLSearchParams({ page: String(page), pageSize: String(PAGE_SIZE) })
    if (status !== '') query.set('status', status)
    if (from !== '') query.set('from', from)
    if (to !== '') query.set('to', to)

    try {
      setResult(await api<PagedResponse<Deployment>>(`${basePath}/deployments?${query}`))
      setError('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
    }
  }, [basePath, page, status, from, to])

  useEffect(() => {
    loadDeployments()
  }, [loadDeployments])

  async function createDeployment(request: DeploymentRequest) {
    await api<Deployment>(`${basePath}/deployments`, 'POST', request)
    setDialog(null)
    loadDeployments()
  }

  async function updateDeployment(id: number, request: DeploymentRequest) {
    await api<Deployment>(`${basePath}/deployments/${id}`, 'PUT', request)
    setDialog(null)
    loadDeployments()
  }

  async function deleteDeployment(id: number) {
    await api<void>(`${basePath}/deployments/${id}`, 'DELETE')
    loadDeployments()
  }

  async function changeStatus(id: number, action: StatusAction) {
    await api<Deployment>(`${basePath}/deployments/${id}/${action}`, 'POST')
    loadDeployments()
  }

  async function completeDeployment(id: number, outcome: 'Succeeded' | 'Failed') {
    await api<Deployment>(`${basePath}/deployments/${id}/complete`, 'POST', { result: outcome })
    setDialog(null)
    loadDeployments()
  }

  function resetFilters() {
    setStatus('')
    setFrom('')
    setTo('')
    setPage(1)
  }

  if (environment == null || project == null) {
    return error ? <p className="form-error">{error}</p> : <p className="muted">Loading...</p>
  }

  return (
    <>
      <p className="breadcrumbs">
        <Link to="/projects">Projects</Link> / <Link to={`/projects/${projectId}`}>{project.name}</Link> / {environment.name}
      </p>
      <div className="page-header">
        <h1>{environment.name} deployments</h1>
        <button className="button button-primary" onClick={() => setDialog({ kind: 'create' })}>
          <Plus size={16} aria-hidden="true" /> Register deployment
        </button>
      </div>

      <div className="filters">
        <div className="field">
          <label htmlFor="filter-status">Status</label>
          <select id="filter-status" value={status}
            onChange={(e) => { setStatus(e.target.value as DeploymentStatus | ''); setPage(1) }}>
            <option value="">All statuses</option>
            {deploymentStatuses.map((s) => <option key={s} value={s}>{s}</option>)}
          </select>
        </div>
        <div className="field">
          <label htmlFor="filter-from">From</label>
          <input id="filter-from" type="date" value={from} onChange={(e) => { setFrom(e.target.value); setPage(1) }} />
        </div>
        <div className="field">
          <label htmlFor="filter-to">To</label>
          <input id="filter-to" type="date" value={to} onChange={(e) => { setTo(e.target.value); setPage(1) }} />
        </div>
        <button className="button" onClick={resetFilters}>Reset</button>
      </div>

      {error && <p className="form-error">{error}</p>}

      {/* On narrow screens the table keeps its width and scrolls sideways. */}
      <div className="table-wrap">
        <table className="table">
          <thead>
            <tr>
              <th>Version</th>
              <th>Commit</th>
              <th>Status</th>
              <th>Author</th>
              <th>Registered</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {result?.items.map((deployment) => (
              <tr key={deployment.id}>
                <td>
                  <button className="link-button" onClick={() => setDialog({ kind: 'details', deployment })}>
                    {deployment.version}
                  </button>
                </td>
                <td><code>{deployment.commitSha.slice(0, 7)}</code></td>
                <td><StatusBadge status={deployment.status} /></td>
                <td className="muted">{deployment.createdByEmail ?? 'Unknown'}</td>
                <td className="muted">{new Date(deployment.deployedAt).toLocaleString()}</td>
                <td>
                  {/* Each button appears only when the API sent the matching link. */}
                  <div className="row-actions">
                    {can(deployment, 'approve') && (
                      <button className="button button-small" onClick={() => setDialog({ kind: 'status', action: 'approve', deployment })}>Approve</button>
                    )}
                    {can(deployment, 'reject') && (
                      <button className="button button-small" onClick={() => setDialog({ kind: 'status', action: 'reject', deployment })}>Reject</button>
                    )}
                    {can(deployment, 'complete') && (
                      <button className="button button-small" onClick={() => setDialog({ kind: 'complete', deployment })}>Complete</button>
                    )}
                    {can(deployment, 'cancel') && (
                      <button className="button button-small" onClick={() => setDialog({ kind: 'status', action: 'cancel', deployment })}>Cancel</button>
                    )}
                    {can(deployment, 'update') && (
                      <button className="icon-button" onClick={() => setDialog({ kind: 'edit', deployment })} aria-label={`Edit ${deployment.version}`}>
                        <Pencil size={16} />
                      </button>
                    )}
                    {can(deployment, 'delete') && (
                      <button className="icon-button" onClick={() => setDialog({ kind: 'delete', deployment })} aria-label={`Delete ${deployment.version}`}>
                        <Trash2 size={16} />
                      </button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {result && result.items.length === 0 && <p className="muted empty">No deployments match these filters.</p>}
      {result && <Pagination page={result.page} totalPages={result.totalPages} onChange={setPage} />}

      {dialog?.kind === 'create' && (
        <Modal title="Register deployment" onClose={() => setDialog(null)}>
          <DeploymentForm requiresApproval={environment.requiresApproval}
            onSave={createDeployment} onCancel={() => setDialog(null)} />
        </Modal>
      )}

      {dialog?.kind === 'edit' && (
        <Modal title="Edit deployment" onClose={() => setDialog(null)}>
          <DeploymentForm deployment={dialog.deployment} requiresApproval={environment.requiresApproval}
            onSave={(request) => updateDeployment(dialog.deployment.id, request)} onCancel={() => setDialog(null)} />
        </Modal>
      )}

      {dialog?.kind === 'details' && (
        <Modal title={`Deployment ${dialog.deployment.version}`} onClose={() => setDialog(null)}>
          <dl className="details">
            <dt>Status</dt>
            <dd><StatusBadge status={dialog.deployment.status} /></dd>
            <dt>Commit</dt>
            <dd><code>{dialog.deployment.commitSha}</code></dd>
            <dt>Author</dt>
            <dd>{dialog.deployment.createdByEmail ?? 'Unknown'}</dd>
            <dt>Registered</dt>
            <dd>{new Date(dialog.deployment.deployedAt).toLocaleString()}</dd>
            <dt>Release notes</dt>
            <dd className="details-notes">{dialog.deployment.releaseNotes ?? 'No release notes.'}</dd>
          </dl>
        </Modal>
      )}

      {dialog?.kind === 'complete' && (
        <Modal title={`Report result of ${dialog.deployment.version}`} onClose={() => setDialog(null)}>
          <CompleteForm onSave={(outcome) => completeDeployment(dialog.deployment.id, outcome)}
            onCancel={() => setDialog(null)} />
        </Modal>
      )}

      {dialog?.kind === 'delete' && (
        <ConfirmDialog
          title="Delete deployment"
          message={`Delete deployment ${dialog.deployment.version}? This cannot be undone.`}
          confirmLabel="Delete"
          onConfirm={() => deleteDeployment(dialog.deployment.id)}
          onClose={() => setDialog(null)}
        />
      )}

      {dialog?.kind === 'status' && (
        <ConfirmDialog
          title={actionText[dialog.action].title}
          message={`${actionText[dialog.action].button} ${dialog.deployment.version} (${dialog.deployment.commitSha.slice(0, 7)}) by ${dialog.deployment.createdByEmail ?? 'unknown'}?`}
          confirmLabel={actionText[dialog.action].button}
          danger={actionText[dialog.action].danger}
          dismissLabel="Back"
          onConfirm={() => changeStatus(dialog.deployment.id, dialog.action)}
          onClose={() => setDialog(null)}
        />
      )}
    </>
  )
}
