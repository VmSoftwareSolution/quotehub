import { useEffect } from 'react'
import { useBlocker } from 'react-router'
import { skipsUnsavedChangesGuard } from '@/shared/lib/navigation-state'
import { ConfirmDialog } from './ConfirmDialog'

export function useUnsavedChangesGuard(hasUnsavedChanges: boolean) {
  const blocker = useBlocker(
    ({ currentLocation, nextLocation }) =>
      hasUnsavedChanges && currentLocation.pathname !== nextLocation.pathname && !skipsUnsavedChangesGuard(nextLocation.state),
  )

  useEffect(() => {
    if (!hasUnsavedChanges) {
      return
    }
    const warn = (event: BeforeUnloadEvent) => event.preventDefault()
    window.addEventListener('beforeunload', warn)
    return () => window.removeEventListener('beforeunload', warn)
  }, [hasUnsavedChanges])

  return (
    <ConfirmDialog
      open={blocker.state === 'blocked'}
      tone="danger"
      title="¿Salir sin guardar?"
      confirmLabel="Salir sin guardar"
      cancelLabel="Seguir editando"
      pendingLabel="Saliendo…"
      isPending={false}
      onConfirm={() => blocker.proceed?.()}
      onClose={() => blocker.reset?.()}
    >
      <p>Tienes cambios que no has guardado. Si sales ahora, se perderán.</p>
    </ConfirmDialog>
  )
}
