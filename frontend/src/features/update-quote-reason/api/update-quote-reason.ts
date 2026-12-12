import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteReasonQueryKeys, tenantQuoteReasonsPath } from '@/entities/quote-reason'
import { apiRequest } from '@/shared/api'

export interface UpdateQuoteReasonRequest {
  name: string
  abbreviation: string
  description: string
  is_active: boolean
}

export interface UpdateQuoteReasonResponse {
  quote_reason_id: string
}

export function useUpdateQuoteReason(tenantId: string, quoteReasonId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateQuoteReasonRequest) =>
      apiRequest<UpdateQuoteReasonResponse>(tenantQuoteReasonsPath(tenantId, quoteReasonId), { method: 'PUT', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteReasonQueryKeys.all(tenantId) }),
  })
}
