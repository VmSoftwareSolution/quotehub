import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantQueryKeys } from '@/entities/tenant'
import { apiRequest } from '@/shared/api'

export interface DeleteTenantResponse {
  tenant_id: string
}

export function useDeleteTenant() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (tenantId: string) =>
      apiRequest<DeleteTenantResponse>(`/api/admin/tenants/${encodeURIComponent(tenantId)}`, { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: tenantQueryKeys.all }),
  })
}
