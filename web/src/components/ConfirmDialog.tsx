import { useState } from 'react'
import { ApiError } from '../api/client'
import Modal from './Modal'

interface ConfirmDialogProps {
  title: string
  message: string
  confirmLabel: string
  // Red button for destructive actions such as delete, blue for the rest.
  danger?: boolean
  // Text of the button that closes the dialog without doing anything.
  dismissLabel?: string
  onConfirm: () => Promise<void>
  onClose: () => void
}

// Asks before a destructive action. If the API refuses, for example 409 because the
// project still has environments, the reason is shown in the dialog.
export default function ConfirmDialog({ title, message, confirmLabel, danger = true, dismissLabel = 'Cancel', onConfirm, onClose }: ConfirmDialogProps) {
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
          <button className="button" onClick={onClose}>{dismissLabel}</button>
          <button className={danger ? 'button button-danger' : 'button button-primary'}
            onClick={handleConfirm} disabled={working}>
            {confirmLabel}
          </button>
        </div>
      </div>
    </Modal>
  )
}
