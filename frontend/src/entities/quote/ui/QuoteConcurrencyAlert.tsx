import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'

interface QuoteConcurrencyAlertProps {
  onReload: () => void
  isReloading: boolean
  className?: string
}

export function QuoteConcurrencyAlert({ onReload, isReloading, className }: QuoteConcurrencyAlertProps) {
  return (
    <Alert tone="warning" title="Otra persona modificó esta cuenta de cobro" className={className}>
      <p>Recarga para ver los cambios antes de continuar. Lo que no hayas guardado se perderá.</p>
      <Button variant="secondary" size="sm" className="mt-3" onClick={onReload} isLoading={isReloading}>
        Recargar
      </Button>
    </Alert>
  )
}
