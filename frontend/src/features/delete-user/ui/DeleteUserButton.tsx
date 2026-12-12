import { useState } from 'react'
import type { TenantUser } from '@/entities/user'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useDeleteUser } from '../api/delete-user'

interface DeleteUserButtonProps {
  tenantId: string
  user: Pick<TenantUser, 'id' | 'full_name'>
  appearance: 'row' | 'standalone'
  onDeleted?: () => void
}

export function DeleteUserButton({ tenantId, user, appearance, onDeleted }: DeleteUserButtonProps) {
  const deleteUser = useDeleteUser(tenantId)
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    deleteUser.reset()
    setIsConfirming(true)
  }

  function confirm() {
    deleteUser.mutate(user.id, {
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
          aria-label={`Eliminar a ${user.full_name}`}
          className="text-red-600 hover:bg-red-50 hover:text-red-700"
        >
          Eliminar
        </Button>
      ) : (
        <Button variant="secondary" onClick={open} className="text-red-600 ring-red-200 hover:bg-red-50">
          Eliminar usuario
        </Button>
      )}

      <ConfirmDialog
        open={isConfirming}
        tone="danger"
        title={`¿Eliminar a ${user.full_name}?`}
        confirmLabel="Sí, eliminar"
        pendingLabel="Eliminando…"
        isPending={deleteUser.isPending}
        error={deleteUser.isError ? describeApiError(deleteUser.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>Quedará inactivo y perderá el acceso a este espacio de trabajo de inmediato.</p>
        <p>No se borra información: podrás reactivarlo más adelante desde su edición.</p>
      </ConfirmDialog>
    </>
  )
}
