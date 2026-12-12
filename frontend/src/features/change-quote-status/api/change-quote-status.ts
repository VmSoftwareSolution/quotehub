import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath, type QuoteStatus } from '@/entities/quote'
import { apiRequest } from '@/shared/api'

export interface ChangeQuoteStatusRequest {
  status: QuoteStatus
  version: number
  note: string | null
}

export interface ChangeQuoteStatusResponse {
  quote_id: string
  status: QuoteStatus
}

export function useChangeQuoteStatus(tenantId: string, quoteId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: ChangeQuoteStatusRequest) =>
      apiRequest<ChangeQuoteStatusResponse>(`${tenantQuotesPath(tenantId, quoteId)}/status`, { method: 'POST', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteQueryKeys.all(tenantId) }),
  })
}
