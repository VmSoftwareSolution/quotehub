import { useMutation, useQueryClient } from '@tanstack/react-query'
import { billingProfileQueryKeys, tenantBillingProfilePath, type BankAccountType } from '@/entities/billing-profile'
import { apiRequest } from '@/shared/api'

export interface UpdateBillingProfileRequest {
  document_issue_place: string | null
  economic_activities: string
  tax_regime: string
  address: string
  city: string
  phone: string
  email: string
  bank_name: string
  bank_account_type: BankAccountType
  bank_account_number: string
  declarations: string
}

export interface UpdateBillingProfileResponse {
  tenant_id: string
}

export function useUpdateBillingProfile(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateBillingProfileRequest) =>
      apiRequest<UpdateBillingProfileResponse>(tenantBillingProfilePath(tenantId), { method: 'PUT', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: billingProfileQueryKeys.detail(tenantId) }),
  })
}
