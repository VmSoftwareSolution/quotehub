import { apiRequest } from '@/shared/api'

export interface RegisterSignInResponse {
  password_change_registered: boolean
}

export function registerSignIn() {
  return apiRequest<RegisterSignInResponse>('/api/me/sign-ins', { method: 'POST' })
}
