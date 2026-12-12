import { useMutation, useQueryClient } from '@tanstack/react-query'
import { quoteQueryKeys, tenantQuotesPath } from '@/entities/quote'
import { apiDownload } from '@/shared/api'

export function useDownloadQuotePdf(tenantId: string, quoteId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (version: number) => apiDownload(`${tenantQuotesPath(tenantId, quoteId)}/download`, { method: 'POST', body: { version } }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: quoteQueryKeys.all(tenantId) }),
  })
}
