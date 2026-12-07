import type { AuthResponse } from './types'

export const API_URL: string = import.meta.env.VITE_API_URL ?? 'http://localhost:5233'

const REFRESH_TOKEN_KEY = 'deploytrack.refreshToken'

// The access token lives only in this variable, so it is gone when the tab closes and
// is never written to disk. The refresh token is kept in localStorage, so a page reload
// can get a new access token without asking for the password again.
let accessToken: string | null = null

export function saveTokens(tokens: AuthResponse) {
  accessToken = tokens.accessToken
  localStorage.setItem(REFRESH_TOKEN_KEY, tokens.refreshToken)
}

export function clearTokens() {
  accessToken = null
  localStorage.removeItem(REFRESH_TOKEN_KEY)
}

export function getRefreshToken(): string | null {
  return localStorage.getItem(REFRESH_TOKEN_KEY)
}

// An error response from the API in ProblemDetails form. fieldErrors holds the
// validation messages of a 422, keyed by field name.
export class ApiError extends Error {
  status: number
  fieldErrors: Record<string, string[]>

  constructor(status: number, message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

async function toApiError(response: Response): Promise<ApiError> {
  try {
    const problem = await response.json()
    return new ApiError(response.status, problem.detail ?? problem.title ?? 'Request failed.', problem.errors)
  } catch {
    return new ApiError(response.status, `Request failed with status ${response.status}.`)
  }
}

// Only one refresh may run at a time. The server accepts each refresh token once, so two
// parallel refreshes with the same token would look like a stolen token and log the user out.
let refreshInProgress: Promise<AuthResponse> | null = null

export function refreshTokens(): Promise<AuthResponse> {
  if (refreshInProgress == null) {
    refreshInProgress = sendRefresh().finally(() => {
      refreshInProgress = null
    })
  }
  return refreshInProgress
}

async function sendRefresh(): Promise<AuthResponse> {
  const refreshToken = getRefreshToken()
  if (refreshToken == null) {
    throw new ApiError(401, 'Not logged in.')
  }

  const response = await fetch(`${API_URL}/api/auth/refresh`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken }),
  })

  if (!response.ok) {
    clearTokens()
    throw await toApiError(response)
  }

  const tokens: AuthResponse = await response.json()
  saveTokens(tokens)
  return tokens
}

// Called when the session cannot be renewed, so the app can send the user to the login page.
let onSessionExpired: () => void = () => {}

export function setSessionExpiredHandler(handler: () => void) {
  onSessionExpired = handler
}

function send(path: string, method: string, body: unknown): Promise<Response> {
  const headers: Record<string, string> = {}
  if (body !== undefined) {
    headers['Content-Type'] = 'application/json'
  }
  if (accessToken != null) {
    headers['Authorization'] = `Bearer ${accessToken}`
  }

  return fetch(`${API_URL}${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  })
}

// Every API call goes through here. It sends the access token, and when the token has
// expired (401) it refreshes once and repeats the request.
export async function api<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  let response = await send(path, method, body)

  if (response.status === 401 && getRefreshToken() != null) {
    try {
      await refreshTokens()
    } catch {
      onSessionExpired()
      throw new ApiError(401, 'Your session has expired. Please log in again.')
    }
    response = await send(path, method, body)
  }

  if (!response.ok) {
    throw await toApiError(response)
  }

  // 204 No Content has no body to read.
  if (response.status === 204) {
    return undefined as T
  }
  return response.json()
}

// Turns the validation messages of a 422 into one message per field, for showing under
// each input. Field names are the JSON names, for example "repositoryUrl".
export function fieldMessages(error: ApiError): Record<string, string> {
  const messages: Record<string, string> = {}
  for (const [field, list] of Object.entries(error.fieldErrors ?? {})) {
    messages[field] = list[0]
  }
  return messages
}

// Empty text inputs are sent as null, so optional fields are cleared instead of saved as "".
export function emptyToNull(value: string): string | null {
  const trimmed = value.trim()
  return trimmed === '' ? null : trimmed
}
