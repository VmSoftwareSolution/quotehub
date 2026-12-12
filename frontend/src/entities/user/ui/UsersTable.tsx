import type { ReactNode } from 'react'
import type { Sort } from '@/shared/api'
import { SortableHeader } from '@/shared/ui/SortableHeader'
import type { TenantUser, UserSortField } from '../model/types'
import { UserCreatedAt, UserDocument, UserIdentity, UserRoleBadge, UserStatusBadge } from './UserParts'

interface UsersTableProps {
  users: TenantUser[]
  sort: Sort<UserSortField>
  onSort: (field: UserSortField) => void
  isSelf: (user: TenantUser) => boolean
  renderActions: (user: TenantUser) => ReactNode
}

export function UsersTable({ users, sort, onSort, isSelf, renderActions }: UsersTableProps) {
  const header = (field: UserSortField, label: string) => (
    <SortableHeader label={label} isActive={sort.sortBy === field} sortOrder={sort.sortOrder} onSort={() => onSort(field)} />
  )

  return (
    <table className="w-full table-fixed text-sm">
      <colgroup>
        <col className="w-[34%]" />
        <col className="w-[16%]" />
        <col className="w-[13%]" />
        <col className="w-[13%]" />
        <col className="w-[11%]" />
        <col className="w-[13%]" />
      </colgroup>
      <thead className="border-b border-slate-200 bg-slate-50/80 text-left text-xs font-medium uppercase tracking-wide text-slate-500">
        <tr>
          {header('name', 'Usuario')}
          <th scope="col" className="px-4 py-3">
            Cédula
          </th>
          {header('role', 'Rol')}
          {header('status', 'Estado')}
          {header('created_at', 'Creado')}
          <th scope="col" className="px-4 py-3">
            <span className="sr-only">Acciones</span>
          </th>
        </tr>
      </thead>
      <tbody className="divide-y divide-slate-100">
        {users.map((user) => (
          <tr key={user.id} className="transition-colors hover:bg-slate-50/70">
            <td className="px-4 py-3">
              <UserIdentity user={user} isSelf={isSelf(user)} />
            </td>
            <td className="px-4 py-3">
              <UserDocument documentNumber={user.document_number} />
            </td>
            <td className="px-4 py-3">
              <UserRoleBadge role={user.role} />
            </td>
            <td className="px-4 py-3">
              <UserStatusBadge user={user} />
            </td>
            <td className="px-4 py-3">
              <UserCreatedAt createdAt={user.created_at} />
            </td>
            <td className="px-4 py-3">
              <div className="flex items-center justify-end gap-1">{renderActions(user)}</div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
