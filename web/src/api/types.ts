// Shapes of the JSON the API returns. They mirror the C# response DTOs.

export type UserRole = 'Developer' | 'ReleaseManager' | 'Admin'

export interface User {
  id: number
  email: string
  role: UserRole
  createdAt: string
}

export interface AuthResponse {
  accessToken: string
  accessTokenExpiresAt: string
  refreshToken: string
  refreshTokenExpiresAt: string
  user: User
}

export interface Link {
  rel: string
  href: string
  method: string
}

export interface PagedResponse<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  _links: Link[]
}

export type EnvironmentType = 'Development' | 'Testing' | 'Staging' | 'Production'

export const environmentTypes: EnvironmentType[] = ['Development', 'Testing', 'Staging', 'Production']

export interface Project {
  id: number
  name: string
  description: string | null
  repositoryUrl: string | null
  logoUrl: string | null
  createdAt: string
  _links: Link[]
}

// What the create and edit forms send. The API uses the same body for POST and PUT.
export interface ProjectRequest {
  name: string
  description: string | null
  repositoryUrl: string | null
  logoUrl: string | null
}

export interface Environment {
  id: number
  projectId: number
  name: string
  type: EnvironmentType
  url: string | null
  region: string | null
  color: string | null
  requiresApproval: boolean
  _links: Link[]
}

export interface EnvironmentRequest {
  name: string
  type: EnvironmentType
  url: string | null
  region: string | null
  color: string | null
  requiresApproval: boolean
}

export interface EnvironmentOverview {
  environmentId: number
  name: string
  type: EnvironmentType
  requiresApproval: boolean
  currentVersion: string | null
  currentCommitSha: string | null
  deployedAt: string | null
}

export interface ProjectOverview {
  projectId: number
  projectName: string
  environments: EnvironmentOverview[]
}

export type DeploymentStatus =
  | 'PendingApproval' | 'Approved' | 'Rejected' | 'InProgress' | 'Succeeded' | 'Failed' | 'Cancelled'

export const deploymentStatuses: DeploymentStatus[] =
  ['PendingApproval', 'Approved', 'Rejected', 'InProgress', 'Succeeded', 'Failed', 'Cancelled']

export interface Deployment {
  id: number
  projectId: number
  environmentId: number
  version: string
  commitSha: string
  status: DeploymentStatus
  releaseNotes: string | null
  deployedAt: string
  createdByUserId: number | null
  createdByEmail: string | null
  _links: Link[]
}

export interface DeploymentRequest {
  version: string
  commitSha: string
  releaseNotes: string | null
}

// True when the API says this user may do the action right now, for example "approve".
export function can(item: { _links: Link[] }, rel: string): boolean {
  return item._links.some((link) => link.rel === rel)
}
