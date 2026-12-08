import type { DeploymentStatus } from '../api/types'

// "PendingApproval" is shown as "Pending approval".
function label(status: DeploymentStatus): string {
  return status.replace(/([a-z])([A-Z])/g, '$1 $2').replace(/ [A-Z]/g, (s) => s.toLowerCase())
}

export default function StatusBadge({ status }: { status: DeploymentStatus }) {
  return <span className={`badge badge-${status}`}>{label(status)}</span>
}
