import { useQuery } from '@tanstack/react-query'
import { apiRequest } from '@/shared/api'
import type { BillingProfileView } from '../model/types'

export const billingProfileQueryKeys = {
  detail: (tenantId: string) => ['tenants', tenantId, 'billing-profile'] as const,
}

export function tenantBillingProfilePath(tenantId: string): string {
  return `/api/tenants/${encodeURIComponent(tenantId)}/billing-profile`
}

export function useBillingProfile(tenantId: string) {
  return useQuery({
    queryKey: billingProfileQueryKeys.detail(tenantId),
    queryFn: ({ signal }) => apiRequest<BillingProfileView>(tenantBillingProfilePath(tenantId), { method: 'GET', signal }),
    select: (response) => response.results,
  })
}
