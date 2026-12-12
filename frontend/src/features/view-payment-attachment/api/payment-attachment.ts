import { useQuery } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath } from '@/entities/quote'
import { apiDownload } from '@/shared/api'

export function usePaymentAttachmentFile(tenantId: string, quoteId: string, paymentId: string, attachmentId: string) {
  return useQuery({
    queryKey: [...quoteQueryKeys.all(tenantId), 'payment-attachment', quoteId, paymentId, attachmentId],
    queryFn: ({ signal }) =>
      apiDownload(
        `${tenantQuotesPath(tenantId, quoteId)}/payments/${encodeURIComponent(paymentId)}/attachments/${encodeURIComponent(attachmentId)}`,
        { method: 'GET', signal },
      ),
    staleTime: Infinity,
    retry: 1,
  })
}
