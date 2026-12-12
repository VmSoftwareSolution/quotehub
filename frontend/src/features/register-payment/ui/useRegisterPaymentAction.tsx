import { useState } from 'react'
import type { QuoteDetail } from '@/entities/quote'
import { RegisterPaymentDialog } from './RegisterPaymentDialog'

interface UseRegisterPaymentActionOptions {
  tenantId: string
  quote: QuoteDetail
  onConcurrencyConflict: () => void
}

export function useRegisterPaymentAction({ tenantId, quote, onConcurrencyConflict }: UseRegisterPaymentActionOptions) {
  const [isOpen, setIsOpen] = useState(false)

  const action = quote.can_register_payment
    ? { id: 'register-payment', label: 'Registrar abono', tone: 'default' as const, isPending: false, onSelect: () => setIsOpen(true) }
    : null

  const dialog = isOpen ? (
    <RegisterPaymentDialog tenantId={tenantId} quote={quote} open onClose={() => setIsOpen(false)} onConcurrencyConflict={onConcurrencyConflict} />
  ) : null

  return { action, dialog }
}
