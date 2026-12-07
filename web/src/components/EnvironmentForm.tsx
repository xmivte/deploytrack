import { useState, type FormEvent } from 'react'
import { ApiError, emptyToNull, fieldMessages } from '../api/client'
import { environmentTypes, type Environment, type EnvironmentRequest, type EnvironmentType } from '../api/types'
import Field from './Field'

interface EnvironmentFormProps {
  environment?: Environment
  onSave: (request: EnvironmentRequest) => Promise<void>
  onCancel: () => void
}

export default function EnvironmentForm({ environment, onSave, onCancel }: EnvironmentFormProps) {
  const [name, setName] = useState(environment?.name ?? '')
  const [type, setType] = useState<EnvironmentType>(environment?.type ?? 'Development')
  const [url, setUrl] = useState(environment?.url ?? '')
  const [region, setRegion] = useState(environment?.region ?? '')
  const [color, setColor] = useState(environment?.color ?? '#1f5f8b')
  const [requiresApproval, setRequiresApproval] = useState(environment?.requiresApproval ?? false)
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
        type,
        url: emptyToNull(url),
        region: emptyToNull(region),
        color,
        requiresApproval,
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
      <Field label="Name" htmlFor="env-name" error={errors.name}>
        <input id="env-name" required minLength={2} maxLength={50}
          value={name} onChange={(e) => setName(e.target.value)} />
      </Field>
      <Field label="Type" htmlFor="env-type" error={errors.type}>
        <select id="env-type" value={type} onChange={(e) => setType(e.target.value as EnvironmentType)}>
          {environmentTypes.map((t) => <option key={t} value={t}>{t}</option>)}
        </select>
      </Field>
      <Field label="URL" htmlFor="env-url" error={errors.url}>
        <input id="env-url" type="url" placeholder="https://staging.example.com"
          value={url} onChange={(e) => setUrl(e.target.value)} />
      </Field>
      <div className="form-row">
        <Field label="Region" htmlFor="env-region" error={errors.region}>
          <input id="env-region" maxLength={50} placeholder="eu-central-1"
            value={region} onChange={(e) => setRegion(e.target.value)} />
        </Field>
        <Field label="Colour" htmlFor="env-color" error={errors.color}>
          <input id="env-color" type="color" value={color} onChange={(e) => setColor(e.target.value)} />
        </Field>
      </div>
      <label className="checkbox">
        <input type="checkbox" checked={requiresApproval}
          onChange={(e) => setRequiresApproval(e.target.checked)} />
        Deployments need approval from a release manager
      </label>

      {error && <p className="form-error">{error}</p>}

      <div className="modal-actions">
        <button type="button" className="button" onClick={onCancel}>Cancel</button>
        <button type="submit" className="button button-primary" disabled={saving}>
          {environment ? 'Save' : 'Create'}
        </button>
      </div>
    </form>
  )
}
