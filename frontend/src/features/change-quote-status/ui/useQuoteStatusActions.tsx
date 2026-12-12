import { useState } from 'react'
import { formatQuoteNumber, quoteErrorCodes, type QuoteDetail, type QuoteStatus } from '@/entities/quote'
import { describeApiError, hasErrorCode } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { FormDialog } from '@/shared/ui/FormDialog'
import { TextAreaField } from '@/shared/ui/TextAreaField'
import { useChangeQuoteStatus } from '../api/change-quote-status'
import { maxStatusNoteLength, statusActionContent, type StatusConfirmation } from '../model/status-action-content'

export interface QuoteStatusAction {
  id: string
  status: QuoteStatus
  label: string
  tone: 'default' | 'danger'
  isPending: boolean
  onSelect: () => void
}

interface UseQuoteStatusActionsOptions {
  tenantId: string
  quote: QuoteDetail
  onConcurrencyConflict: () => void
}

interface PendingConfirmation {
  status: QuoteStatus
  confirmation: StatusConfirmation
}

export function useQuoteStatusActions({ tenantId, quote, onConcurrencyConflict }: UseQuoteStatusActionsOptions) {
  const changeStatus = useChangeQuoteStatus(tenantId, quote.id)
  const [pendingConfirmation, setPendingConfirmation] = useState<PendingConfirmation | null>(null)
  const [note, setNote] = useState('')

  function submit(status: QuoteStatus, noteText: string | null) {
    changeStatus.mutate(
      { status, version: quote.version, note: noteText },
      {
        onSuccess: (response) => {
          setPendingConfirmation(null)
          toast.success(response.message)
        },
        onError: (error) => {
          if (hasErrorCode(error, quoteErrorCodes.concurrencyConflict)) {
            setPendingConfirmation(null)
            onConcurrencyConflict()
            return
          }
          if (!pendingConfirmation) {
            toast.error('No se pudo cambiar el estado', describeApiError(error))
          }
        },
      },
    )
  }

  function select(status: QuoteStatus) {
    const { confirmation } = statusActionContent(status)
    if (!confirmation) {
      submit(status, null)
      return
    }
    changeStatus.reset()
    setNote('')
    setPendingConfirmation({ status, confirmation })
  }

  const actions: QuoteStatusAction[] = quote.allowed_transitions.map((status) => {
    const content = statusActionContent(status)
    return {
      id: `status-${status}`,
      status,
      label: content.label,
      tone: content.tone,
      isPending: changeStatus.isPending && changeStatus.variables?.status === status,
      onSelect: () => select(status),
    }
  })

  const dialog = (
    <FormDialog
      open={pendingConfirmation !== null}
      title={pendingConfirmation?.confirmation.title ?? ''}
      description={
        pendingConfirmation && (
          <>
            <span className="font-medium text-slate-700">Cuenta de cobro N.º {formatQuoteNumber(quote.number)}.</span>{' '}
            {pendingConfirmation.confirmation.description}
          </>
        )
      }
      submitLabel={pendingConfirmation?.confirmation.submitLabel ?? ''}
      submitVariant={pendingConfirmation?.confirmation.tone}
      pendingLabel={pendingConfirmation?.confirmation.pendingLabel ?? ''}
      isPending={changeStatus.isPending}
      error={changeStatus.isError ? describeApiError(changeStatus.error) : undefined}
      onSubmit={(event) => {
        event.preventDefault()
        if (pendingConfirmation) {
          const trimmed = note.trim()
          submit(pendingConfirmation.status, trimmed === '' ? null : trimmed)
        }
      }}
      onClose={() => setPendingConfirmation(null)}
    >
      <TextAreaField
        label="Nota"
        rows={3}
        maxLength={maxStatusNoteLength}
        hint={`Opcional. Queda en el historial de estados. Máximo ${maxStatusNoteLength} caracteres.`}
        value={note}
        onChange={(event) => setNote(event.target.value)}
      />
    </FormDialog>
  )

  return { actions, dialog }
}
