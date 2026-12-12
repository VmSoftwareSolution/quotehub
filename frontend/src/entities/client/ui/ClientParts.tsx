import { formatDocumentNumber } from '@/shared/lib/identity-document'
import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import type { Client } from '../model/types'

const dateFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'medium' })
const dateTimeFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'full', timeStyle: 'short' })

export function ClientIdentity({ client }: { client: Pick<Client, 'id' | 'name' | 'contact_name'> }) {
  return (
    <div className="flex min-w-0 items-center gap-3">
      <Avatar name={client.name} seed={client.id} />
      <div className="min-w-0">
        <p className="truncate font-medium text-slate-900" title={client.name}>
          {client.name}
        </p>
        <p className="truncate text-xs text-slate-500">{client.contact_name ? `Contacto: ${client.contact_name}` : 'Sin contacto registrado'}</p>
      </div>
    </div>
  )
}

export function ClientDocument({ client }: { client: Pick<Client, 'document_type' | 'document_number' | 'verification_digit'> }) {
  return (
    <span className="inline-flex items-center gap-2 whitespace-nowrap">
      <span className="rounded bg-slate-100 px-1.5 py-0.5 text-[10px] font-semibold tracking-wide text-slate-500">{client.document_type.toUpperCase()}</span>
      <span className="font-mono text-xs tabular-nums text-slate-700">{formatDocumentNumber(client.document_number, client.verification_digit)}</span>
    </span>
  )
}

export function ClientStatusBadge({ isActive }: { isActive: boolean }) {
  return (
    <Badge tone={isActive ? 'emerald' : 'slate'} withDot>
      {isActive ? 'Activo' : 'Inactivo'}
    </Badge>
  )
}

export function ClientCreatedAt({ createdAt }: { createdAt: string }) {
  const date = new Date(createdAt)
  return (
    <time dateTime={createdAt} title={dateTimeFormat.format(date)} className="whitespace-nowrap text-slate-500">
      {dateFormat.format(date)}
    </time>
  )
}
