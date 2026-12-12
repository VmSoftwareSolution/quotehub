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

export interface DownloadedFile {
  blob: Blob
  fileName: string | null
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
  headers?: Record<string, string>
}

interface SentRequest {
  response: Response
  correlationId: string
}

async function send(path: string, accept: string, { method, body, signal, headers: extraHeaders }: RequestOptions): Promise<SentRequest> {
  const correlationId = crypto.randomUUID()
  const headers = new Headers({ ...extraHeaders, Accept: accept, [correlationHeader]: correlationId })
  const token = await getAccessToken()
  if (token) {
    headers.set('Authorization', `Bearer ${token}`)
  }
  const isFormData = body instanceof FormData
  if (body !== undefined && !isFormData) {
    headers.set('Content-Type', 'application/json')
  }

  let response: Response
  try {
    response = await fetch(`${env.apiUrl}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : isFormData ? body : JSON.stringify(body),
      signal,
    })
  } catch {
    throw new ApiError(networkErrorStatus, {}, correlationId)
  }

  const responseCorrelationId = response.headers.get(correlationHeader) ?? correlationId
  if (!response.ok) {
    throw new ApiError(response.status, await readProblem(response), responseCorrelationId)
  }
  return { response, correlationId: responseCorrelationId }
}

export async function apiRequest<T>(path: string, options: RequestOptions): Promise<ApiResponse<T>> {
  const { response } = await send(path, 'application/json', options)
  return (await response.json()) as ApiResponse<T>
}

export async function apiDownload(path: string, options: RequestOptions): Promise<DownloadedFile> {
  const { response } = await send(path, '*/*', options)
  return {
    blob: await response.blob(),
    fileName: readFileName(response.headers.get('Content-Disposition')),
  }
}

async function readProblem(response: Response): Promise<ProblemDetails> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return {}
  }
}

const encodedFileNamePattern = /filename\*=UTF-8''([^;]+)/i
const plainFileNamePattern = /filename="?([^";]+)"?/i

function readFileName(contentDisposition: string | null): string | null {
  if (!contentDisposition) {
    return null
  }
  const encoded = encodedFileNamePattern.exec(contentDisposition)
  if (encoded) {
    return decodeURIComponent(encoded[1])
  }
  return plainFileNamePattern.exec(contentDisposition)?.[1] ?? null
}
