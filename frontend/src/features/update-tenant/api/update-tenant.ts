import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantQueryKeys } from '@/entities/tenant'
import { apiRequest } from '@/shared/api'

export interface UpdateTenantRequest {
  display_name: string
  legal_name: string | null
  ruts: string[]
  require_approval_for_pdf: boolean
  is_active: boolean
}

export interface UpdateTenantResponse {
  tenant_id: string
}

export function useUpdateTenant(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateTenantRequest) =>
      apiRequest<UpdateTenantResponse>(`/api/admin/tenants/${encodeURIComponent(tenantId)}`, { method: 'PUT', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: tenantQueryKeys.all }),
  })
}
