import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantQueryKeys, type TenantDetail } from '@/entities/tenant'
import { apiRequest } from '@/shared/api'

export interface ReactivateTenantResponse {
  tenant_id: string
}

export function useReactivateTenant() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (tenant: TenantDetail) =>
      apiRequest<ReactivateTenantResponse>(`/api/admin/tenants/${encodeURIComponent(tenant.id)}`, {
        method: 'PUT',
        body: {
          display_name: tenant.display_name,
          legal_name: tenant.legal_name,
          ruts: tenant.ruts,
          require_approval_for_pdf: tenant.require_approval_for_pdf,
          is_active: true,
        },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: tenantQueryKeys.all }),
  })
}
