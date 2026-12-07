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
