import { useMutation } from '@tanstack/react-query'
import type { DocumentType, PersonType } from '@/entities/tenant'
import { apiRequest } from '@/shared/api'

export interface CreateTenantRequest {
  person_type: PersonType
  display_name: string
  legal_name: string | null
  document_type: DocumentType
  document_number: string
  verification_digit: number | null
  ruts: string[]
  require_approval_for_pdf: boolean
  admin: {
    document_number: string | null
    full_name: string | null
    email: string
    temporary_password: string
  }
}

export interface CreateTenantResponse {
  tenant_id: string
  admin_user_id: string
}

export function useCreateTenant() {
  return useMutation({
    mutationFn: (request: CreateTenantRequest) =>
      apiRequest<CreateTenantResponse>('/api/admin/tenants', { method: 'POST', body: request }),
  })
}
