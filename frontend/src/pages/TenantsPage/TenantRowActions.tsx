import { Link } from 'react-router'
import type { TenantSummary } from '@/entities/tenant'
import { DeleteTenantButton } from '@/features/delete-tenant'

const editLinkClassName =
  'inline-flex h-8 items-center rounded-lg px-2.5 text-xs font-medium text-indigo-600 transition-colors hover:bg-indigo-50 hover:text-indigo-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

interface TenantRowActionsProps {
  tenant: TenantSummary
  onDeleted: (message: string) => void
}

export function TenantRowActions({ tenant, onDeleted }: TenantRowActionsProps) {
  return (
    <>
      <Link to={`/admin/tenants/${tenant.id}/edit`} className={editLinkClassName} aria-label={`Editar ${tenant.display_name}`}>
        Editar
      </Link>
      {tenant.is_active && <DeleteTenantButton tenant={tenant} appearance="row" onDeleted={onDeleted} />}
    </>
  )
}
