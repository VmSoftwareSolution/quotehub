import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath, type QuoteRequestFields } from '@/entities/quote'
import { apiRequest } from '@/shared/api'

export interface UpdateQuoteRequest extends QuoteRequestFields {
  version: number
}

export interface UpdateQuoteResponse {
  quote_id: string
}

export function useUpdateQuote(tenantId: string, quoteId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateQuoteRequest) => apiRequest<UpdateQuoteResponse>(tenantQuotesPath(tenantId, quoteId), { method: 'PUT', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteQueryKeys.all(tenantId) }),
  })
}
