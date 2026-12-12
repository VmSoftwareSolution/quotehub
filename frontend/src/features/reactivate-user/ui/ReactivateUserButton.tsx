import { useState } from 'react'
import type { TenantUserDetail } from '@/entities/user'
import { describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useReactivateUser } from '../api/reactivate-user'

interface ReactivateUserButtonProps {
  tenantId: string
  user: TenantUserDetail
}

export function ReactivateUserButton({ tenantId, user }: ReactivateUserButtonProps) {
  const reactivateUser = useReactivateUser(tenantId)
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    reactivateUser.reset()
    setIsConfirming(true)
  }

  function confirm() {
    reactivateUser.mutate(user, {
      onSuccess: (response) => {
        setIsConfirming(false)
        toast.success(response.message)
      },
    })
  }

  return (
    <>
      <Button onClick={open}>Reactivar usuario</Button>

      <ConfirmDialog
        open={isConfirming}
        tone="primary"
        title={`¿Reactivar a ${user.full_name}?`}
        confirmLabel="Sí, reactivar"
        pendingLabel="Reactivando…"
        isPending={reactivateUser.isPending}
        error={reactivateUser.isError ? describeApiError(reactivateUser.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>Podrá ingresar de nuevo a este espacio de trabajo con sus mismas credenciales.</p>
      </ConfirmDialog>
    </>
  )
}
