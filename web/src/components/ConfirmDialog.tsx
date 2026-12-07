import { useState } from 'react'
import { ApiError } from '../api/client'
import Modal from './Modal'

interface ConfirmDialogProps {
  title: string
  message: string
  confirmLabel: string
  onConfirm: () => Promise<void>
  onClose: () => void
}

// Asks before a destructive action. If the API refuses, for example 409 because the
// project still has environments, the reason is shown in the dialog.
export default function ConfirmDialog({ title, message, confirmLabel, onConfirm, onClose }: ConfirmDialogProps) {
  const [error, setError] = useState('')
  const [working, setWorking] = useState(false)

  async function handleConfirm() {
    setError('')
    setWorking(true)
    try {
      await onConfirm()
      onClose()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not reach the server.')
    } finally {
      setWorking(false)
    }
  }

  return (
    <Modal title={title} onClose={onClose}>
      <div className="form">
        <p>{message}</p>
        {error && <p className="form-error">{error}</p>}
        <div className="modal-actions">
          <button className="button" onClick={onClose}>Cancel</button>
          <button className="button button-danger" onClick={handleConfirm} disabled={working}>
            {confirmLabel}
          </button>
        </div>
      </div>
    </Modal>
  )
}
