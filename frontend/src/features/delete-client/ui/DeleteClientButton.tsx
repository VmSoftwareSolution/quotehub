import { useState } from 'react'
import type { Client } from '@/entities/client'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useDeleteClient } from '../api/delete-client'

interface DeleteClientButtonProps {
  tenantId: string
  client: Pick<Client, 'id' | 'name'>
  appearance: 'row' | 'standalone'
  onDeleted?: () => void
}

export function DeleteClientButton({ tenantId, client, appearance, onDeleted }: DeleteClientButtonProps) {
  const deleteClient = useDeleteClient(tenantId)
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    deleteClient.reset()
    setIsConfirming(true)
  }

  function confirm() {
    deleteClient.mutate(client.id, {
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
          aria-label={`Eliminar el cliente ${client.name}`}
          className="text-red-600 hover:bg-red-50 hover:text-red-700"
        >
          Eliminar
        </Button>
      ) : (
        <Button variant="secondary" onClick={open} className="text-red-600 ring-red-200 hover:bg-red-50">
          Eliminar cliente
        </Button>
      )}

      <ConfirmDialog
        open={isConfirming}
        tone="danger"
        title={`¿Eliminar el cliente ${client.name}?`}
        confirmLabel="Sí, eliminar"
        pendingLabel="Eliminando…"
        isPending={deleteClient.isPending}
        error={deleteClient.isError ? describeApiError(deleteClient.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>Quedará inactivo y no se podrá elegir en nuevas cuentas de cobro.</p>
        <p>Sus cuentas de cobro existentes no cambian. Podrás reactivarlo desde su edición.</p>
      </ConfirmDialog>
    </>
  )
}
