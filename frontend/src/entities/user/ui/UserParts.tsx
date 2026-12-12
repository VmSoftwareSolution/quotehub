import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import { userRoleLabels, type TenantUser, type UserRole } from '../model/types'

const dateFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'medium' })
const dateTimeFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'full', timeStyle: 'short' })

export function UserIdentity({ user, isSelf }: { user: TenantUser; isSelf: boolean }) {
  return (
    <div className="flex min-w-0 items-center gap-3">
      <Avatar name={user.full_name} seed={user.id} className="rounded-full" />
      <div className="min-w-0">
        <p className="truncate font-medium text-slate-900" title={user.full_name}>
          {user.full_name}
          {isSelf && <span className="ml-1.5 text-xs font-normal text-slate-500">(tú)</span>}
        </p>
        <p className="truncate text-xs text-slate-500" title={user.email}>
          {user.email}
        </p>
      </div>
    </div>
  )
}

export function UserDocument({ documentNumber }: { documentNumber: string }) {
  return (
    <span className="inline-flex items-center gap-2 whitespace-nowrap">
      <span className="rounded bg-slate-100 px-1.5 py-0.5 text-[10px] font-semibold tracking-wide text-slate-500">CC</span>
      <span className="font-mono text-xs tabular-nums text-slate-700">{documentNumber}</span>
    </span>
  )
}

export function UserRoleBadge({ role }: { role: UserRole }) {
  return <Badge tone={role === 'admin' ? 'indigo' : 'slate'}>{userRoleLabels[role]}</Badge>
}

export function UserStatusBadge({ user }: { user: Pick<TenantUser, 'is_active' | 'must_change_password'> }) {
  if (!user.is_active) {
    return (
      <Badge tone="slate" withDot>
        Inactivo
      </Badge>
    )
  }
  return (
    <span className="inline-flex flex-col items-start gap-1">
      <Badge tone="emerald" withDot>
        Activo
      </Badge>
      {user.must_change_password && <span className="text-[11px] text-amber-700">Sin primer ingreso</span>}
    </span>
  )
}

export function UserCreatedAt({ createdAt }: { createdAt: string }) {
  const date = new Date(createdAt)
  return (
    <time dateTime={createdAt} title={dateTimeFormat.format(date)} className="whitespace-nowrap text-slate-500">
      {dateFormat.format(date)}
    </time>
  )
}
