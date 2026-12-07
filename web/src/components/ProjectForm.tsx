import { useState, type FormEvent } from 'react'
import { ApiError, emptyToNull, fieldMessages } from '../api/client'
import type { Project, ProjectRequest } from '../api/types'
import Field from './Field'

interface ProjectFormProps {
  // The project being edited, or undefined when creating a new one.
  project?: Project
  onSave: (request: ProjectRequest) => Promise<void>
  onCancel: () => void
}

export default function ProjectForm({ project, onSave, onCancel }: ProjectFormProps) {
  const [name, setName] = useState(project?.name ?? '')
  const [description, setDescription] = useState(project?.description ?? '')
  const [repositoryUrl, setRepositoryUrl] = useState(project?.repositoryUrl ?? '')
  const [logoUrl, setLogoUrl] = useState(project?.logoUrl ?? '')
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setErrors({})
    setError('')
    setSaving(true)

    try {
      await onSave({
        name: name.trim(),
        description: emptyToNull(description),
        repositoryUrl: emptyToNull(repositoryUrl),
        logoUrl: emptyToNull(logoUrl),
      })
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
      <Field label="Name" htmlFor="project-name" error={errors.name}>
        <input id="project-name" required minLength={2} maxLength={100}
          value={name} onChange={(e) => setName(e.target.value)} />
      </Field>
      <Field label="Description" htmlFor="project-description" error={errors.description}>
        <textarea id="project-description" rows={3} maxLength={1000}
          value={description} onChange={(e) => setDescription(e.target.value)} />
      </Field>
      <Field label="Repository URL" htmlFor="project-repository" error={errors.repositoryUrl}>
        <input id="project-repository" type="url" placeholder="https://github.com/..."
          value={repositoryUrl} onChange={(e) => setRepositoryUrl(e.target.value)} />
      </Field>
      <Field label="Logo URL" htmlFor="project-logo" error={errors.logoUrl}>
        <input id="project-logo" type="url" placeholder="https://.../logo.png"
          value={logoUrl} onChange={(e) => setLogoUrl(e.target.value)} />
      </Field>

      {error && <p className="form-error">{error}</p>}

      <div className="modal-actions">
        <button type="button" className="button" onClick={onCancel}>Cancel</button>
        <button type="submit" className="button button-primary" disabled={saving}>
          {project ? 'Save' : 'Create'}
        </button>
      </div>
    </form>
  )
}
