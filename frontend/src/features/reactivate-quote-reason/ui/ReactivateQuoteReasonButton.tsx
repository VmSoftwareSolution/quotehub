import { useState } from 'react'
import type { QuoteReasonDetail } from '@/entities/quote-reason'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useReactivateQuoteReason } from '../api/reactivate-quote-reason'

interface ReactivateQuoteReasonButtonProps {
  tenantId: string
  quoteReason: QuoteReasonDetail
}

export function ReactivateQuoteReasonButton({ tenantId, quoteReason }: ReactivateQuoteReasonButtonProps) {
  const reactivateQuoteReason = useReactivateQuoteReason(tenantId)
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    reactivateQuoteReason.reset()
    setIsConfirming(true)
  }

  function confirm() {
    reactivateQuoteReason.mutate(quoteReason, {
      onSuccess: (response) => {
        setIsConfirming(false)
        toast.success(response.message)
      },
    })
  }

  return (
    <>
      <Button onClick={open}>Reactivar motivo</Button>

      <ConfirmDialog
        open={isConfirming}
        tone="primary"
        title={`¿Reactivar el motivo ${quoteReason.name}?`}
        confirmLabel="Sí, reactivar"
        pendingLabel="Reactivando…"
        isPending={reactivateQuoteReason.isPending}
        error={reactivateQuoteReason.isError ? describeApiError(reactivateQuoteReason.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>Volverá a estar disponible para nuevas cotizaciones con la abreviación {quoteReason.abbreviation}.</p>
      </ConfirmDialog>
    </>
  )
}
