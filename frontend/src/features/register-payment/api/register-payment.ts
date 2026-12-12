import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath, type QuoteStatus } from '@/entities/quote'
import { apiRequest, idempotencyKeyHeader } from '@/shared/api'

export interface RegisterPaymentResponse {
  quote_id: string
  payment_id: string
  status: QuoteStatus
}

export interface RegisterPaymentVariables {
  formData: FormData
  idempotencyKey: string
}

export function useRegisterPayment(tenantId: string, quoteId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ formData, idempotencyKey }: RegisterPaymentVariables) =>
      apiRequest<RegisterPaymentResponse>(`${tenantQuotesPath(tenantId, quoteId)}/payments`, {
        method: 'POST',
        body: formData,
        headers: { [idempotencyKeyHeader]: idempotencyKey },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteQueryKeys.all(tenantId) }),
  })
}
