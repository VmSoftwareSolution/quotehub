import { Link } from 'react-router'
import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import { memberRoleLabels, type Workspace } from '../model/types'

interface WorkspaceCardProps {
  workspace: Workspace
  to: string
}

export function WorkspaceCard({ workspace, to }: WorkspaceCardProps) {
  return (
    <Link
      to={to}
      className="group flex items-center gap-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm transition hover:border-indigo-300 hover:shadow-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
    >
      <Avatar name={workspace.display_name} seed={workspace.tenant_id} className="size-11 rounded-xl text-sm" />
      <div className="min-w-0 flex-1">
        <h2 className="truncate font-semibold text-slate-900 group-hover:text-indigo-700">{workspace.display_name}</h2>
        {workspace.legal_name && <p className="truncate text-sm text-slate-500">{workspace.legal_name}</p>}
      </div>
      <Badge tone="slate">{memberRoleLabels[workspace.role]}</Badge>
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-5 shrink-0 text-slate-400 group-hover:text-indigo-600">
        <path fillRule="evenodd" d="M7.2 14.8a.75.75 0 0 1 0-1.06L10.94 10 7.2 6.26a.75.75 0 1 1 1.06-1.06l4.27 4.27a.75.75 0 0 1 0 1.06L8.26 14.8a.75.75 0 0 1-1.06 0Z" clipRule="evenodd" />
      </svg>
    </Link>
  )
}
