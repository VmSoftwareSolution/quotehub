import { quoteErrorCodes, quotePdfFileName, type QuoteDetail } from '@/entities/quote'
import { describeApiError, hasErrorCode } from '@/shared/api'
import { saveFile } from '@/shared/lib/save-file'
import { toast } from '@/shared/lib/toast'
import { useDownloadQuotePdf } from '../api/quote-pdf'

export interface QuotePdfAction {
  id: string
  label: string
  tone: 'default'
  isPending: boolean
  onSelect: () => void
}

interface UseQuotePdfActionsOptions {
  tenantId: string
  quote: QuoteDetail
  onConcurrencyConflict: () => void
}

export function useQuotePdfActions({ tenantId, quote, onConcurrencyConflict }: UseQuotePdfActionsOptions) {
  const download = useDownloadQuotePdf(tenantId, quote.id)

  function runDownload() {
    download.mutate(quote.version, {
      onSuccess: (file) => {
        saveFile(file.blob, file.fileName ?? quotePdfFileName(quote.number))
        toast.success('PDF descargado', quote.status === 'approved' ? 'La cuenta de cobro quedó en estado Descargada.' : undefined)
      },
      onError: (error) => {
        if (hasErrorCode(error, quoteErrorCodes.concurrencyConflict)) {
          onConcurrencyConflict()
          return
        }
        toast.error('No se pudo descargar el PDF', describeApiError(error))
      },
    })
  }

  const actions: QuotePdfAction[] = quote.can_download
    ? [{ id: 'download-pdf', label: 'Descargar PDF', tone: 'default', isPending: download.isPending, onSelect: runDownload }]
    : []

  return { actions }
}
