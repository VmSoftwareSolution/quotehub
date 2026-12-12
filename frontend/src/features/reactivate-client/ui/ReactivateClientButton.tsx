import { useState } from 'react'
import type { ClientDetail } from '@/entities/client'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useReactivateClient } from '../api/reactivate-client'

interface ReactivateClientButtonProps {
  tenantId: string
  client: ClientDetail
}

export function ReactivateClientButton({ tenantId, client }: ReactivateClientButtonProps) {
  const reactivateClient = useReactivateClient(tenantId)
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    reactivateClient.reset()
    setIsConfirming(true)
  }

  function confirm() {
    reactivateClient.mutate(client, {
      onSuccess: (response) => {
        setIsConfirming(false)
        toast.success(response.message)
      },
    })
  }

  return (
    <>
      <Button onClick={open}>Reactivar cliente</Button>

      <ConfirmDialog
        open={isConfirming}
        tone="primary"
        title={`¿Reactivar el cliente ${client.name}?`}
        confirmLabel="Sí, reactivar"
        pendingLabel="Reactivando…"
        isPending={reactivateClient.isPending}
        error={reactivateClient.isError ? describeApiError(reactivateClient.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>Volverá a estar disponible para nuevas cuentas de cobro.</p>
      </ConfirmDialog>
    </>
  )
}
