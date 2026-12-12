import { useState } from 'react'
import { formatQuoteNumber, quoteErrorCodes, type QuoteDetail } from '@/entities/quote'
import { describeApiError, hasErrorCode } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { FormDialog } from '@/shared/ui/FormDialog'
import { TextAreaField } from '@/shared/ui/TextAreaField'
import { useApproveQuote } from '../api/approve-quote'

const maxApprovalNoteLength = 500

export interface ApproveQuoteAction {
  id: string
  label: string
  tone: 'default'
  isPending: boolean
  onSelect: () => void
}

interface UseApproveQuoteActionOptions {
  tenantId: string
  quote: QuoteDetail
  onConcurrencyConflict: () => void
}

export function useApproveQuoteAction({ tenantId, quote, onConcurrencyConflict }: UseApproveQuoteActionOptions) {
  const approve = useApproveQuote(tenantId, quote.id)
  const [isConfirming, setIsConfirming] = useState(false)
  const [note, setNote] = useState('')

  function open() {
    approve.reset()
    setNote('')
    setIsConfirming(true)
  }

  function submit() {
    const trimmed = note.trim()
    approve.mutate(
      { version: quote.version, note: trimmed === '' ? null : trimmed },
      {
        onSuccess: (response) => {
          setIsConfirming(false)
          toast.success(response.message, 'Ya se puede descargar el PDF definitivo.')
        },
        onError: (error) => {
          if (hasErrorCode(error, quoteErrorCodes.concurrencyConflict)) {
            setIsConfirming(false)
            onConcurrencyConflict()
          }
        },
      },
    )
  }

  const action: ApproveQuoteAction | null = quote.can_approve
    ? { id: 'approve-quote', label: 'Aprobar', tone: 'default', isPending: approve.isPending, onSelect: open }
    : null

  const dialog = (
    <FormDialog
      open={isConfirming}
      title="¿Aprobar la cuenta de cobro?"
      description={
        <>
          <span className="font-medium text-slate-700">Cuenta de cobro N.º {formatQuoteNumber(quote.number)}.</span> Se genera el PDF
          definitivo y la cuenta queda congelada: ya no se podrá editar.
        </>
      }
      submitLabel="Sí, aprobar"
      submitVariant="primary"
      pendingLabel="Aprobando…"
      isPending={approve.isPending}
      error={approve.isError ? describeApiError(approve.error) : undefined}
      onSubmit={(event) => {
        event.preventDefault()
        submit()
      }}
      onClose={() => setIsConfirming(false)}
    >
      <TextAreaField
        label="Nota"
        rows={3}
        maxLength={maxApprovalNoteLength}
        hint={`Opcional. Queda en el historial de estados. Máximo ${maxApprovalNoteLength} caracteres.`}
        value={note}
        onChange={(event) => setNote(event.target.value)}
      />
    </FormDialog>
  )

  return { action, dialog }
}
