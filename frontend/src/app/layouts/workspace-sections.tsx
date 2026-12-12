import type { ReactNode } from 'react'
import type { MemberRole } from '@/entities/workspace'

export interface WorkspaceSection {
  path: string
  label: string
  shortLabel: string
  icon: ReactNode
  end?: boolean
  group: 'work' | 'settings'
  roles?: readonly MemberRole[]
}

const iconClassName = 'size-5 shrink-0'

export const workspaceSections: readonly WorkspaceSection[] = [
  {
    path: '',
    label: 'Inicio',
    shortLabel: 'Inicio',
    end: true,
    group: 'work',
    icon: (
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className={iconClassName}>
        <path fillRule="evenodd" d="M9.293 2.293a1 1 0 0 1 1.414 0l7 7A1 1 0 0 1 17 11h-1v6a1 1 0 0 1-1 1h-2a1 1 0 0 1-1-1v-3a1 1 0 0 0-1-1H9a1 1 0 0 0-1 1v3a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1v-6H3a1 1 0 0 1-.707-1.707l7-7Z" clipRule="evenodd" />
      </svg>
    ),
  },
  {
    path: 'quotes',
    label: 'Cuentas de cobro',
    shortLabel: 'Cuentas',
    group: 'work',
    icon: (
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className={iconClassName}>
        <path fillRule="evenodd" d="M4.5 2A1.5 1.5 0 0 0 3 3.5v13A1.5 1.5 0 0 0 4.5 18h11a1.5 1.5 0 0 0 1.5-1.5V7.621a1.5 1.5 0 0 0-.44-1.06l-4.12-4.122A1.5 1.5 0 0 0 11.378 2H4.5Zm2.25 8.5a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Zm0 3a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Z" clipRule="evenodd" />
      </svg>
    ),
  },
  {
    path: 'clients',
    label: 'Clientes',
    shortLabel: 'Clientes',
    group: 'work',
    icon: (
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className={iconClassName}>
        <path fillRule="evenodd" d="M4 16.5v-13h-.25a.75.75 0 0 1 0-1.5h12.5a.75.75 0 0 1 0 1.5H16v13h.25a.75.75 0 0 1 0 1.5h-3.5a.75.75 0 0 1-.75-.75v-2.5a.75.75 0 0 0-.75-.75h-2.5a.75.75 0 0 0-.75.75v2.5a.75.75 0 0 1-.75.75h-3.5a.75.75 0 0 1 0-1.5H4Zm3-11a.5.5 0 0 1 .5-.5h1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-1a.5.5 0 0 1-.5-.5v-1ZM7.5 9a.5.5 0 0 0-.5.5v1a.5.5 0 0 0 .5.5h1a.5.5 0 0 0 .5-.5v-1a.5.5 0 0 0-.5-.5h-1ZM11 5.5a.5.5 0 0 1 .5-.5h1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-1a.5.5 0 0 1-.5-.5v-1Zm.5 3.5a.5.5 0 0 0-.5.5v1a.5.5 0 0 0 .5.5h1a.5.5 0 0 0 .5-.5v-1a.5.5 0 0 0-.5-.5h-1Z" clipRule="evenodd" />
      </svg>
    ),
  },
  {
    path: 'quote-reasons',
    label: 'Motivos de cotización',
    shortLabel: 'Motivos',
    group: 'settings',
    icon: (
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className={iconClassName}>
        <path fillRule="evenodd" d="M5.5 3A2.5 2.5 0 0 0 3 5.5v2.879a2.5 2.5 0 0 0 .732 1.767l6.5 6.5a2.5 2.5 0 0 0 3.536 0l2.878-2.878a2.5 2.5 0 0 0 0-3.536l-6.5-6.5A2.5 2.5 0 0 0 8.38 3H5.5ZM6 7a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
      </svg>
    ),
  },
  {
    path: 'billing-profile',
    label: 'Perfil de cobro',
    shortLabel: 'Perfil',
    group: 'settings',
    icon: (
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className={iconClassName}>
        <path fillRule="evenodd" d="M2.5 4A1.5 1.5 0 0 0 1 5.5V6h18v-.5A1.5 1.5 0 0 0 17.5 4h-15ZM19 8.5H1v6A1.5 1.5 0 0 0 2.5 16h15a1.5 1.5 0 0 0 1.5-1.5v-6ZM3 13.25a.75.75 0 0 1 .75-.75h1.5a.75.75 0 0 1 0 1.5h-1.5a.75.75 0 0 1-.75-.75Zm4.75-.75a.75.75 0 0 0 0 1.5h3.5a.75.75 0 0 0 0-1.5h-3.5Z" clipRule="evenodd" />
      </svg>
    ),
  },
  {
    path: 'users',
    label: 'Usuarios',
    shortLabel: 'Usuarios',
    group: 'settings',
    roles: ['admin'],
    icon: (
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className={iconClassName}>
        <path d="M7 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6ZM14.5 9a2.5 2.5 0 1 0 0-5 2.5 2.5 0 0 0 0 5ZM1.615 16.428a1.224 1.224 0 0 1-.569-1.175 6.002 6.002 0 0 1 11.908 0c.058.467-.172.92-.57 1.174A9.953 9.953 0 0 1 7 18a9.953 9.953 0 0 1-5.385-1.572ZM14.5 16h-.106c.07-.297.088-.611.048-.933a7.47 7.47 0 0 0-1.588-3.755 4.502 4.502 0 0 1 5.874 2.636.818.818 0 0 1-.36.98A7.465 7.465 0 0 1 14.5 16Z" />
      </svg>
    ),
  },
]

export const sectionGroupLabels: Record<WorkspaceSection['group'], string> = {
  work: 'Operación',
  settings: 'Configuración',
}

export function visibleSections(role: MemberRole): WorkspaceSection[] {
  return workspaceSections.filter((section) => !section.roles || section.roles.includes(role))
}

export function sectionPath(basePath: string, section: WorkspaceSection): string {
  return section.path ? `${basePath}/${section.path}` : basePath
}
