import { useState } from 'react'
import type { TenantSummary } from '@/entities/tenant'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useDeleteTenant } from '../api/delete-tenant'

interface DeleteTenantButtonProps {
  tenant: Pick<TenantSummary, 'id' | 'display_name'>
  appearance: 'row' | 'standalone'
  onDeleted?: () => void
}

export function DeleteTenantButton({ tenant, appearance, onDeleted }: DeleteTenantButtonProps) {
  const deleteTenant = useDeleteTenant()
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    deleteTenant.reset()
    setIsConfirming(true)
  }

  function confirm() {
    deleteTenant.mutate(tenant.id, {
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
          aria-label={`Eliminar ${tenant.display_name}`}
          className="text-red-600 hover:bg-red-50 hover:text-red-700"
        >
          Eliminar
        </Button>
      ) : (
        <Button variant="secondary" onClick={open} className="text-red-600 ring-red-200 hover:bg-red-50">
          Eliminar espacio de trabajo
        </Button>
      )}

      <ConfirmDialog
        open={isConfirming}
        tone="danger"
        title={`¿Eliminar ${tenant.display_name}?`}
        confirmLabel="Sí, eliminar"
        pendingLabel="Eliminando…"
        isPending={deleteTenant.isPending}
        error={deleteTenant.isError ? describeApiError(deleteTenant.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>El espacio de trabajo quedará inactivo y todos sus usuarios perderán el acceso de inmediato.</p>
        <p>No se borra información: podrás reactivarlo más adelante desde su edición.</p>
      </ConfirmDialog>
    </>
  )
}
