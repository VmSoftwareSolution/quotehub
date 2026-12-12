import { useState } from 'react'
import type { TenantDetail } from '@/entities/tenant'
import { describeApiError } from '@/shared/api'
import { Button } from '@/shared/ui/Button'
import { ConfirmDialog } from '@/shared/ui/ConfirmDialog'
import { useReactivateTenant } from '../api/reactivate-tenant'

interface ReactivateTenantButtonProps {
  tenant: TenantDetail
  onReactivated: (message: string) => void
}

export function ReactivateTenantButton({ tenant, onReactivated }: ReactivateTenantButtonProps) {
  const reactivateTenant = useReactivateTenant()
  const [isConfirming, setIsConfirming] = useState(false)

  function open() {
    reactivateTenant.reset()
    setIsConfirming(true)
  }

  function confirm() {
    reactivateTenant.mutate(tenant, {
      onSuccess: (response) => {
        setIsConfirming(false)
        onReactivated(response.message)
      },
    })
  }

  return (
    <>
      <Button onClick={open}>Reactivar espacio de trabajo</Button>

      <ConfirmDialog
        open={isConfirming}
        tone="primary"
        title={`¿Reactivar ${tenant.display_name}?`}
        confirmLabel="Sí, reactivar"
        pendingLabel="Reactivando…"
        isPending={reactivateTenant.isPending}
        error={reactivateTenant.isError ? describeApiError(reactivateTenant.error) : undefined}
        onConfirm={confirm}
        onClose={() => setIsConfirming(false)}
      >
        <p>El espacio de trabajo volverá a estar activo y sus usuarios podrán ingresar de nuevo.</p>
      </ConfirmDialog>
    </>
  )
}
