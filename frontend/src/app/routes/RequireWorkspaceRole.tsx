import type { ReactNode } from 'react'
import { useParams } from 'react-router'
import { useMyWorkspace, type MemberRole } from '@/entities/workspace'
import { NotFoundPage } from '@/pages/NotFoundPage'

export function RequireWorkspaceRole({ role, children }: { role: MemberRole; children: ReactNode }) {
  const { tenantId = '' } = useParams()
  const workspace = useMyWorkspace(tenantId)

  if (workspace.isPending) {
    return null
  }

  if (workspace.data?.role !== role) {
    return <NotFoundPage variant="forbidden" description="Tu rol en este espacio de trabajo no tiene permiso para ver esta sección." />
  }
  return children
}
