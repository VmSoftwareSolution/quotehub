import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteReasonQueryKeys, tenantQuoteReasonsPath, type QuoteReasonDetail } from '@/entities/quote-reason'
import { apiRequest } from '@/shared/api'

export interface ReactivateQuoteReasonResponse {
  quote_reason_id: string
}

export function useReactivateQuoteReason(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (quoteReason: QuoteReasonDetail) =>
      apiRequest<ReactivateQuoteReasonResponse>(tenantQuoteReasonsPath(tenantId, quoteReason.id), {
        method: 'PUT',
        body: {
          name: quoteReason.name,
          abbreviation: quoteReason.abbreviation,
          description: quoteReason.description,
          is_active: true,
        },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteReasonQueryKeys.all(tenantId) }),
  })
}
