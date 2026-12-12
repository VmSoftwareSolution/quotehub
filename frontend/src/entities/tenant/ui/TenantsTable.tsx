import type { ReactNode } from 'react'
import type { Sort } from '@/shared/api'
import { SortableHeader } from '@/shared/ui/SortableHeader'
import type { TenantSortField, TenantSummary } from '../model/types'
import { TenantCreatedAt, TenantDocument, TenantIdentity, TenantPdfApproval, TenantStatusBadge } from './TenantParts'

interface TenantsTableProps {
  tenants: TenantSummary[]
  sort: Sort<TenantSortField>
  onSort: (field: TenantSortField) => void
  renderActions: (tenant: TenantSummary) => ReactNode
}

export function TenantsTable({ tenants, sort, onSort, renderActions }: TenantsTableProps) {
  const header = (field: TenantSortField, label: string) => (
    <SortableHeader label={label} isActive={sort.sortBy === field} sortOrder={sort.sortOrder} onSort={() => onSort(field)} />
  )

  return (
    <table className="w-full table-fixed text-sm">
      <colgroup>
        <col className="w-[32%]" />
        <col className="w-[18%]" />
        <col className="w-[14%]" />
        <col className="w-[11%]" />
        <col className="w-[12%]" />
        <col className="w-[13%]" />
      </colgroup>
      <thead className="border-b border-slate-200 bg-slate-50/80 text-left text-xs font-medium uppercase tracking-wide text-slate-500">
        <tr>
          {header('name', 'Espacio de trabajo')}
          {header('document_number', 'Identificación')}
          <th scope="col" className="px-4 py-3">
            PDF
          </th>
          {header('status', 'Estado')}
          {header('created_at', 'Creado')}
          <th scope="col" className="px-4 py-3">
            <span className="sr-only">Acciones</span>
          </th>
        </tr>
      </thead>
      <tbody className="divide-y divide-slate-100">
        {tenants.map((tenant) => (
          <tr key={tenant.id} className="transition-colors hover:bg-slate-50/70">
            <td className="px-4 py-3">
              <TenantIdentity tenant={tenant} />
            </td>
            <td className="px-4 py-3">
              <TenantDocument tenant={tenant} />
            </td>
            <td className="px-4 py-3">
              <TenantPdfApproval required={tenant.require_approval_for_pdf} />
            </td>
            <td className="px-4 py-3">
              <TenantStatusBadge isActive={tenant.is_active} />
            </td>
            <td className="px-4 py-3">
              <TenantCreatedAt createdAt={tenant.created_at} />
            </td>
            <td className="px-4 py-3">
              <div className="flex items-center justify-end gap-1">{renderActions(tenant)}</div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
