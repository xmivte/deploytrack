import { useState, type FormEvent } from 'react'
import { ApiError, emptyToNull, fieldMessages } from '../api/client'
import type { Deployment, DeploymentRequest } from '../api/types'
import Field from './Field'

interface DeploymentFormProps {
  deployment?: Deployment
  requiresApproval: boolean
  onSave: (request: DeploymentRequest) => Promise<void>
  onCancel: () => void
}

export default function DeploymentForm({ deployment, requiresApproval, onSave, onCancel }: DeploymentFormProps) {
  const [version, setVersion] = useState(deployment?.version ?? '')
  const [commitSha, setCommitSha] = useState(deployment?.commitSha ?? '')
  const [releaseNotes, setReleaseNotes] = useState(deployment?.releaseNotes ?? '')
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setErrors({})
    setError('')
    setSaving(true)

    try {
      await onSave({ version: version.trim(), commitSha: commitSha.trim(), releaseNotes: emptyToNull(releaseNotes) })
    } catch (err) {
      if (err instanceof ApiError && err.status === 422) {
        setErrors(fieldMessages(err))
      } else {
        setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
      }
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <div className="form-row">
        <Field label="Version" htmlFor="dep-version" error={errors.version}>
          <input id="dep-version" required placeholder="v1.2.3"
            value={version} onChange={(e) => setVersion(e.target.value)} />
        </Field>
        <Field label="Commit SHA" htmlFor="dep-sha" error={errors.commitSha}>
          <input id="dep-sha" required pattern="[0-9a-fA-F]{7,40}" title="7 to 40 hexadecimal characters"
            placeholder="a1b2c3d" value={commitSha} onChange={(e) => setCommitSha(e.target.value)} />
        </Field>
      </div>
      <Field label="Release notes" htmlFor="dep-notes" error={errors.releaseNotes}>
        <textarea id="dep-notes" rows={4} maxLength={2000}
          value={releaseNotes} onChange={(e) => setReleaseNotes(e.target.value)} />
      </Field>

      {/* The status is decided by the server, so the form only explains what will happen. */}
      <p className="muted form-note">
        {requiresApproval
          ? 'This environment requires approval. The deployment will wait for a release manager.'
          : 'This environment does not require approval. The deployment is approved straight away.'}
      </p>

      {error && <p className="form-error">{error}</p>}

      <div className="modal-actions">
        <button type="button" className="button" onClick={onCancel}>Cancel</button>
        <button type="submit" className="button button-primary" disabled={saving}>
          {deployment ? 'Save' : 'Register'}
        </button>
      </div>
    </form>
  )
}
