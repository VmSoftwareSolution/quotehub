import type { ReactNode } from 'react'
import type { TenantUser } from '../model/types'
import { UserCreatedAt, UserDocument, UserIdentity, UserRoleBadge, UserStatusBadge } from './UserParts'

interface UserCardListProps {
  users: TenantUser[]
  isSelf: (user: TenantUser) => boolean
  renderActions: (user: TenantUser) => ReactNode
}

export function UserCardList({ users, isSelf, renderActions }: UserCardListProps) {
  return (
    <ul className="divide-y divide-slate-100">
      {users.map((user) => (
        <li key={user.id} className="space-y-3 p-4">
          <div className="flex items-start justify-between gap-3">
            <UserIdentity user={user} isSelf={isSelf(user)} />
            <UserStatusBadge user={user} />
          </div>
          <div className="flex flex-wrap items-center justify-between gap-x-4 gap-y-2 pl-12 text-xs">
            <UserRoleBadge role={user.role} />
            <UserDocument documentNumber={user.document_number} />
            <UserCreatedAt createdAt={user.created_at} />
          </div>
          <div className="flex items-center justify-end gap-1 border-t border-slate-100 pt-2">{renderActions(user)}</div>
        </li>
      ))}
    </ul>
  )
}
