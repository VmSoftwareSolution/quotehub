import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteReasonQueryKeys, tenantQuoteReasonsPath } from '@/entities/quote-reason'
import { apiRequest } from '@/shared/api'

export interface DeleteQuoteReasonResponse {
  quote_reason_id: string
}

export function useDeleteQuoteReason(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (quoteReasonId: string) =>
      apiRequest<DeleteQuoteReasonResponse>(tenantQuoteReasonsPath(tenantId, quoteReasonId), { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteReasonQueryKeys.all(tenantId) }),
  })
}
