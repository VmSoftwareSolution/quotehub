import { Link } from 'react-router'
import type { TenantUser } from '@/entities/user'
import { DeleteUserButton } from '@/features/delete-user'

const editLinkClassName =
  'inline-flex h-8 items-center rounded-lg px-2.5 text-xs font-medium text-indigo-600 transition-colors hover:bg-indigo-50 hover:text-indigo-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

interface UserRowActionsProps {
  tenantId: string
  user: TenantUser
  isSelf: boolean
}

export function UserRowActions({ tenantId, user, isSelf }: UserRowActionsProps) {
  return (
    <>
      <Link to={`/workspaces/${tenantId}/users/${user.id}/edit`} className={editLinkClassName} aria-label={`Editar a ${user.full_name}`}>
        Editar
      </Link>
      {user.is_active && !isSelf && <DeleteUserButton tenantId={tenantId} user={user} appearance="row" />}
    </>
  )
}
