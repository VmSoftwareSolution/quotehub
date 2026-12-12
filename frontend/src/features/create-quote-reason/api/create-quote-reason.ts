import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteReasonQueryKeys, tenantQuoteReasonsPath } from '@/entities/quote-reason'
import { apiRequest } from '@/shared/api'

export interface CreateQuoteReasonRequest {
  name: string
  abbreviation: string
  description: string
}

export interface CreateQuoteReasonResponse {
  quote_reason_id: string
}

export function useCreateQuoteReason(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CreateQuoteReasonRequest) =>
      apiRequest<CreateQuoteReasonResponse>(tenantQuoteReasonsPath(tenantId), { method: 'POST', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteReasonQueryKeys.all(tenantId) }),
  })
}
