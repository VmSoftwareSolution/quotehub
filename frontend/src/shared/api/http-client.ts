import { env } from '@/shared/config/env'
import { ApiError, networkErrorStatus, type ProblemDetails } from './api-error'

export interface ApiResponse<T> {
  message: string
  results: T
}

export interface PagedResult<T> {
  items: T[]
  page: number
  page_size: number
  total_count: number
  total_pages: number
}

type AccessTokenProvider = () => Promise<string | undefined>

const correlationHeader = 'X-Correlation-ID'

let getAccessToken: AccessTokenProvider = async () => undefined

export function setAccessTokenProvider(provider: AccessTokenProvider) {
  getAccessToken = provider
}

interface RequestOptions {
  method: 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE'
  body?: unknown
  signal?: AbortSignal
}

export async function apiRequest<T>(path: string, { method, body, signal }: RequestOptions): Promise<ApiResponse<T>> {
  const correlationId = crypto.randomUUID()
  const headers = new Headers({ Accept: 'application/json', [correlationHeader]: correlationId })
  const token = await getAccessToken()
  if (token) {
    headers.set('Authorization', `Bearer ${token}`)
  }
  if (body !== undefined) {
    headers.set('Content-Type', 'application/json')
  }

  let response: Response
  try {
    response = await fetch(`${env.apiUrl}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
      signal,
    })
  } catch {
    throw new ApiError(networkErrorStatus, {}, correlationId)
  }

  const responseCorrelationId = response.headers.get(correlationHeader) ?? correlationId
  if (!response.ok) {
    throw new ApiError(response.status, await readProblem(response), responseCorrelationId)
  }
  return (await response.json()) as ApiResponse<T>
}

async function readProblem(response: Response): Promise<ProblemDetails> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return {}
  }
}
