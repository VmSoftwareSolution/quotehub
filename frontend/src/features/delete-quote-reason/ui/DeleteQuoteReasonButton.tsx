import { useState } from 'react'
import type { QuoteReason } from '@/entities/quote-reason'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useDeleteQuoteReason } from '../api/delete-quote-reason'

interface DeleteQuoteReasonButtonProps {
  tenantId: string
  quoteReason: Pick<QuoteReason, 'id' | 'name' | 'abbreviation'>
  appearance: 'row' | 'standalone'
  onDeleted?: () => void
}

export function DeleteQuoteReasonButton({ tenantId, quoteReason, appearance, onDeleted }: DeleteQuoteReasonButtonProps) {
  const deleteQuoteReason = useDeleteQuoteReason(tenantId)
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    deleteQuoteReason.reset()
    setIsConfirming(true)
  }

  function confirm() {
    deleteQuoteReason.mutate(quoteReason.id, {
      onSuccess: (response) => {
        setIsConfirming(false)
        toast.success(response.message)
        onDeleted?.()
      },
    })
  }

  return (
    <>
      {appearance === 'row' ? (
        <Button
          variant="ghost"
          size="sm"
          onClick={open}
          aria-label={`Eliminar el motivo ${quoteReason.name}`}
          className="text-red-600 hover:bg-red-50 hover:text-red-700"
        >
          Eliminar
        </Button>
      ) : (
        <Button variant="secondary" onClick={open} className="text-red-600 ring-red-200 hover:bg-red-50">
          Eliminar motivo
        </Button>
      )}

      <ConfirmDialog
        open={isConfirming}
        tone="danger"
        title={`¿Eliminar el motivo ${quoteReason.name}?`}
        confirmLabel="Sí, eliminar"
        pendingLabel="Eliminando…"
        isPending={deleteQuoteReason.isPending}
        error={deleteQuoteReason.isError ? describeApiError(deleteQuoteReason.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>Quedará inactivo y no se podrá usar en nuevas cotizaciones.</p>
        <p>No se borra información: la abreviación {quoteReason.abbreviation} queda reservada y podrás reactivarlo desde su edición.</p>
      </ConfirmDialog>
    </>
  )
}
