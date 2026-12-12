import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantQueryKeys, type DocumentType, type PersonType } from '@/entities/tenant'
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
  admin_has_existing_account: boolean
}

export function useCreateTenant() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CreateTenantRequest) =>
      apiRequest<CreateTenantResponse>('/api/admin/tenants', { method: 'POST', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: tenantQueryKeys.all }),
  })
}
