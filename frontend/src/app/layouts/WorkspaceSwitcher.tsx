import { Link } from 'react-router'
import { memberRoleLabels, type Workspace } from '@/entities/workspace'
import { cn } from '@/shared/lib/cn'
import { Avatar } from '@/shared/ui/Avatar'
import { DropdownMenu, menuItemClassName } from '@/shared/ui/DropdownMenu'

interface WorkspaceSwitcherProps {
  workspace: Workspace
  otherWorkspaces: readonly Workspace[]
  className?: string
}

export function WorkspaceSwitcher({ workspace, otherWorkspaces, className }: WorkspaceSwitcherProps) {
  const current = (
    <>
      <Avatar name={workspace.display_name} seed={workspace.tenant_id} className="size-9 shrink-0 rounded-lg text-xs" />
      <span className="min-w-0 flex-1 text-left">
        <span className="block truncate text-sm font-semibold text-slate-900">{workspace.display_name}</span>
        <span className="block truncate text-xs text-slate-500">{memberRoleLabels[workspace.role]}</span>
      </span>
    </>
  )

  if (otherWorkspaces.length === 0) {
    return <div className={cn('flex items-center gap-3 rounded-xl p-2', className)}>{current}</div>
  }

  return (
    <DropdownMenu
      label="Cambiar de espacio de trabajo"
      align="start"
      triggerClassName={cn(
        'flex w-full items-center gap-3 rounded-xl p-2 transition-colors hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
        className,
      )}
      trigger={
        <>
          {current}
          <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4 shrink-0 text-slate-400">
            <path fillRule="evenodd" d="M10.53 3.47a.75.75 0 0 0-1.06 0L6.22 6.72a.75.75 0 0 0 1.06 1.06L10 5.06l2.72 2.72a.75.75 0 1 0 1.06-1.06l-3.25-3.25Zm-4.31 9.81 3.25 3.25a.75.75 0 0 0 1.06 0l3.25-3.25a.75.75 0 1 0-1.06-1.06L10 14.94l-2.72-2.72a.75.75 0 0 0-1.06 1.06Z" clipRule="evenodd" />
          </svg>
        </>
      }
    >
      {(close) => (
        <>
          <p className="px-4 pt-2 pb-1 text-xs font-medium uppercase tracking-wide text-slate-400">Cambiar a</p>
          {otherWorkspaces.map((candidate) => (
            <Link key={candidate.tenant_id} role="menuitem" to={`/workspaces/${candidate.tenant_id}`} className={menuItemClassName} onClick={close}>
              <Avatar name={candidate.display_name} seed={candidate.tenant_id} className="size-8 rounded-lg" />
              <span className="min-w-0 flex-1">
                <span className="block truncate font-medium text-slate-900">{candidate.display_name}</span>
                <span className="block text-xs text-slate-500">{memberRoleLabels[candidate.role]}</span>
              </span>
            </Link>
          ))}
          <div className="mt-1 border-t border-slate-100 pt-1">
            <Link role="menuitem" to="/workspaces" className={menuItemClassName} onClick={close}>
              Ver todos los espacios
            </Link>
          </div>
        </>
      )}
    </DropdownMenu>
  )
}
