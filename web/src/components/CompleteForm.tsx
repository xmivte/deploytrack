import { useState, type FormEvent } from 'react'
import { ApiError } from '../api/client'

interface CompleteFormProps {
  onSave: (result: 'Succeeded' | 'Failed') => Promise<void>
  onCancel: () => void
}

// Reports how a deployment ended. Two radio buttons, because there are exactly two outcomes.
export default function CompleteForm({ onSave, onCancel }: CompleteFormProps) {
  const [result, setResult] = useState<'Succeeded' | 'Failed'>('Succeeded')
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError('')
    setSaving(true)
    try {
      await onSave(result)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <fieldset className="radio-group">
        <legend className="muted">Result</legend>
        <label className="checkbox">
          <input type="radio" name="result" value="Succeeded"
            checked={result === 'Succeeded'} onChange={() => setResult('Succeeded')} />
          Succeeded
        </label>
        <label className="checkbox">
          <input type="radio" name="result" value="Failed"
            checked={result === 'Failed'} onChange={() => setResult('Failed')} />
          Failed
        </label>
      </fieldset>

      {error && <p className="form-error">{error}</p>}

      <div className="modal-actions">
        <button type="button" className="button" onClick={onCancel}>Cancel</button>
        <button type="submit" className="button button-primary" disabled={saving}>Save result</button>
      </div>
    </form>
  )
}
