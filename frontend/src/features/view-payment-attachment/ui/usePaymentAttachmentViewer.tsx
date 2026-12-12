import { useState } from 'react'
import type { Payment, PaymentAttachment } from '@/entities/payment'
import { AttachmentViewer } from './AttachmentViewer'

interface OpenAttachment {
  payment: Payment
  attachment: PaymentAttachment
}

export function usePaymentAttachmentViewer(tenantId: string, quoteId: string) {
  const [opened, setOpened] = useState<OpenAttachment | null>(null)

  const dialog = opened ? (
    <AttachmentViewer tenantId={tenantId} quoteId={quoteId} payment={opened.payment} attachment={opened.attachment} onClose={() => setOpened(null)} />
  ) : null

  return { open: (payment: Payment, attachment: PaymentAttachment) => setOpened({ payment, attachment }), dialog }
}
