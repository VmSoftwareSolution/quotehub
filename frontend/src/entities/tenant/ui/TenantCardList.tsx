import type { ReactNode } from 'react'
import type { TenantSummary } from '../model/types'
import { TenantCreatedAt, TenantDocument, TenantIdentity, TenantPdfApproval, TenantStatusBadge } from './TenantParts'

interface TenantCardListProps {
  tenants: TenantSummary[]
  renderActions: (tenant: TenantSummary) => ReactNode
}

export function TenantCardList({ tenants, renderActions }: TenantCardListProps) {
  return (
    <ul className="divide-y divide-slate-100">
      {tenants.map((tenant) => (
        <li key={tenant.id} className="space-y-3 p-4">
          <div className="flex items-start justify-between gap-3">
            <TenantIdentity tenant={tenant} />
            <TenantStatusBadge isActive={tenant.is_active} />
          </div>
          <div className="flex flex-wrap items-center justify-between gap-x-4 gap-y-2 pl-12 text-xs">
            <TenantDocument tenant={tenant} />
            <TenantPdfApproval required={tenant.require_approval_for_pdf} />
            <TenantCreatedAt createdAt={tenant.created_at} />
          </div>
          <div className="flex items-center justify-end gap-1 border-t border-slate-100 pt-2">{renderActions(tenant)}</div>
        </li>
      ))}
    </ul>
  )
}
