import type { ReactNode } from 'react'
import { hasRole, useSession, type Role } from '@/entities/session'
import { NotFoundPage } from '@/pages/NotFoundPage'

export function RequireRole({ role, children }: { role: Role; children: ReactNode }) {
  const session = useSession()

  if (!hasRole(session, role)) {
    return <NotFoundPage title="Acceso restringido" description="Tu rol no tiene permiso para ver esta sección." />
  }
  return children
}
