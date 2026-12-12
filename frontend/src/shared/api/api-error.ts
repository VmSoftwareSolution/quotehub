export interface ProblemDetails {
  title?: string
  status?: number
  code?: string
  trace_id?: string
  correlation_id?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number
  readonly problem: ProblemDetails
  readonly correlationId: string

  constructor(status: number, problem: ProblemDetails, correlationId: string) {
    super(problem.title ?? `HTTP ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
    this.correlationId = correlationId
  }

  get fieldErrors(): Record<string, string[]> {
    return this.status === 400 ? (this.problem.errors ?? {}) : {}
  }
}

export const networkErrorStatus = 0

export function describeApiError(error: unknown): string {
  if (!(error instanceof ApiError)) {
    return 'Ocurrió un error inesperado. Intenta de nuevo.'
  }
  if (error.status === networkErrorStatus) {
    return 'No fue posible conectar con el servidor. Revisa tu conexión e intenta de nuevo.'
  }
  if (error.status === 401) {
    return 'Tu sesión expiró. Vuelve a iniciar sesión.'
  }
  if (error.status === 403 && !error.problem.code) {
    return 'No tienes permiso para realizar esta acción.'
  }
  if (error.status === 404 && !error.problem.code) {
    return 'El recurso solicitado no existe o no está disponible.'
  }
  if (error.status >= 500) {
    return `Ocurrió un error inesperado. Si persiste, comunícate con soporte indicando el código ${error.correlationId}.`
  }
  return error.problem.title ?? 'No fue posible completar la solicitud.'
}

export function hasErrorCode(error: unknown, code: string): boolean {
  return error instanceof ApiError && error.problem.code === code
}

export function isRejectedByServer(error: unknown): boolean {
  return error instanceof ApiError && error.status >= 400 && error.status < 500
}
