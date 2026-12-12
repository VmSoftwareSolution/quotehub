import type { ReactNode } from 'react'
import type { Sort } from '@/shared/api'
import { SortableHeader } from '@/shared/ui/SortableHeader'
import type { Client, ClientSortField } from '../model/types'
import { ClientCreatedAt, ClientDocument, ClientIdentity, ClientStatusBadge } from './ClientParts'

interface ClientsTableProps {
  clients: Client[]
  sort: Sort<ClientSortField>
  onSort: (field: ClientSortField) => void
  renderActions: (client: Client) => ReactNode
}

export function ClientsTable({ clients, sort, onSort, renderActions }: ClientsTableProps) {
  const header = (field: ClientSortField, label: string) => (
    <SortableHeader label={label} isActive={sort.sortBy === field} sortOrder={sort.sortOrder} onSort={() => onSort(field)} />
  )

  return (
    <table className="w-full table-fixed text-sm">
      <colgroup>
        <col className="w-[32%]" />
        <col className="w-[18%]" />
        <col className="w-[14%]" />
        <col className="w-[11%]" />
        <col className="w-[11%]" />
        <col className="w-[14%]" />
      </colgroup>
      <thead className="border-b border-slate-200 bg-slate-50/80 text-left text-xs font-medium uppercase tracking-wide text-slate-500">
        <tr>
          {header('name', 'Cliente')}
          <th scope="col" className="px-4 py-3">
            Documento
          </th>
          {header('city', 'Ciudad')}
          {header('status', 'Estado')}
          {header('created_at', 'Creado')}
          <th scope="col" className="px-4 py-3">
            <span className="sr-only">Acciones</span>
          </th>
        </tr>
      </thead>
      <tbody className="divide-y divide-slate-100">
        {clients.map((client) => (
          <tr key={client.id} className="transition-colors hover:bg-slate-50/70">
            <td className="px-4 py-3">
              <ClientIdentity client={client} />
            </td>
            <td className="px-4 py-3">
              <ClientDocument client={client} />
            </td>
            <td className="truncate px-4 py-3 text-slate-700" title={client.city}>
              {client.city}
            </td>
            <td className="px-4 py-3">
              <ClientStatusBadge isActive={client.is_active} />
            </td>
            <td className="px-4 py-3">
              <ClientCreatedAt createdAt={client.created_at} />
            </td>
            <td className="px-4 py-3">
              <div className="flex items-center justify-end gap-1">{renderActions(client)}</div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
