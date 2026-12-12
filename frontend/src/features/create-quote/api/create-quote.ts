import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath, type QuoteRequestFields } from '@/entities/quote'
import { apiRequest, idempotencyKeyHeader } from '@/shared/api'

export type CreateQuoteRequest = QuoteRequestFields

export interface CreateQuoteResponse {
  quote_id: string
  number: number
}

export interface CreateQuoteVariables {
  request: CreateQuoteRequest
  idempotencyKey: string
}

export function useCreateQuote(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ request, idempotencyKey }: CreateQuoteVariables) =>
      apiRequest<CreateQuoteResponse>(tenantQuotesPath(tenantId), {
        method: 'POST',
        body: request,
        headers: { [idempotencyKeyHeader]: idempotencyKey },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteQueryKeys.all(tenantId) }),
  })
}
