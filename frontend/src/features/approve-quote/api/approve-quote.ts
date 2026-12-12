import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath, type QuoteStatus } from '@/entities/quote'
import { apiRequest } from '@/shared/api'

export interface ApproveQuoteRequest {
  version: number
  note: string | null
}

export interface ApproveQuoteResponse {
  quote_id: string
  status: QuoteStatus
  version: number
}

export function useApproveQuote(tenantId: string, quoteId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: ApproveQuoteRequest) =>
      apiRequest<ApproveQuoteResponse>(`${tenantQuotesPath(tenantId, quoteId)}/approve`, { method: 'POST', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteQueryKeys.all(tenantId) }),
  })
}
