import { useEffect, useMemo } from 'react'
import type { Payment, PaymentAttachment } from '@/entities/payment'
import { describeApiError } from '@/shared/api'
import { formatCurrency } from '@/shared/lib/format-currency'
import { formatFileSize } from '@/shared/lib/format-file-size'
import { formatIsoDate } from '@/shared/lib/local-date'
import { saveFile } from '@/shared/lib/save-file'
import { Button } from '@/shared/ui/Button'
import { Modal } from '@/shared/ui/Modal'
import { Spinner } from '@/shared/ui/Spinner'
import { usePaymentAttachmentFile } from '../api/payment-attachment'

interface AttachmentViewerProps {
  tenantId: string
  quoteId: string
  payment: Payment
  attachment: PaymentAttachment
  onClose: () => void
}

export function AttachmentViewer({ tenantId, quoteId, payment, attachment, onClose }: AttachmentViewerProps) {
  const file = usePaymentAttachmentFile(tenantId, quoteId, payment.id, attachment.id)
  const url = useMemo(() => (file.data ? URL.createObjectURL(file.data.blob) : null), [file.data])
  const isPdf = attachment.content_type === 'application/pdf'

  useEffect(() => () => {
    if (url) {
      URL.revokeObjectURL(url)
    }
  }, [url])

  return (
    <Modal
      open
      title={attachment.file_name}
      description={`Abono de ${formatCurrency(payment.amount)} del ${formatIsoDate(payment.paid_on)} · ${formatFileSize(attachment.size_bytes)}`}
      onClose={onClose}
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>
            Cerrar
          </Button>
          <Button disabled={!file.data} onClick={() => file.data && saveFile(file.data.blob, attachment.file_name)}>
            Descargar
          </Button>
        </>
      }
    >
      {file.isPending && (
        <p role="status" className="flex items-center justify-center gap-2 py-16 text-sm text-slate-500">
          <Spinner />
          Cargando comprobante…
        </p>
      )}
      {file.isError && <p className="py-16 text-center text-sm text-red-600">No se pudo cargar el comprobante. {describeApiError(file.error)}</p>}
      {url &&
        (isPdf ? (
          <iframe src={url} title={attachment.file_name} className="h-[70vh] w-full rounded-lg ring-1 ring-slate-200" />
        ) : (
          <img src={url} alt={attachment.file_name} className="mx-auto max-h-[70vh] rounded-lg object-contain" />
        ))}
    </Modal>
  )
}
