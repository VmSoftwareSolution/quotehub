import { Link } from 'react-router'
import type { Client } from '@/entities/client'
import { DeleteClientButton } from '@/features/delete-client'

const editLinkClassName =
  'inline-flex h-8 items-center rounded-lg px-2.5 text-xs font-medium text-indigo-600 transition-colors hover:bg-indigo-50 hover:text-indigo-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

interface ClientRowActionsProps {
  tenantId: string
  client: Client
}

export function ClientRowActions({ tenantId, client }: ClientRowActionsProps) {
  return (
    <>
      <Link
        to={`/workspaces/${tenantId}/clients/${client.id}/edit`}
        className={editLinkClassName}
        aria-label={`Editar el cliente ${client.name}`}
      >
        Editar
      </Link>
      {client.is_active && <DeleteClientButton tenantId={tenantId} client={client} appearance="row" />}
    </>
  )
}
