import type { ReactNode } from 'react'
import type { Client } from '../model/types'
import { ClientCreatedAt, ClientDocument, ClientIdentity, ClientStatusBadge } from './ClientParts'

interface ClientCardListProps {
  clients: Client[]
  renderActions: (client: Client) => ReactNode
}

export function ClientCardList({ clients, renderActions }: ClientCardListProps) {
  return (
    <ul className="divide-y divide-slate-100">
      {clients.map((client) => (
        <li key={client.id} className="space-y-3 p-4">
          <div className="flex items-start gap-3">
            <div className="min-w-0 flex-1">
              <ClientIdentity client={client} />
            </div>
            <ClientStatusBadge isActive={client.is_active} />
          </div>
          <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-slate-600">
            <ClientDocument client={client} />
            <span>{client.city}</span>
          </div>
          <div className="flex items-center justify-between gap-2 border-t border-slate-100 pt-2 text-xs">
            <ClientCreatedAt createdAt={client.created_at} />
            <div className="flex items-center gap-1">{renderActions(client)}</div>
          </div>
        </li>
      ))}
    </ul>
  )
}
