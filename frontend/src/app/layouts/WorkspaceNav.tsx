import { useEffect, useRef } from 'react'
import { Link, NavLink, useLocation } from 'react-router'
import type { MemberRole } from '@/entities/workspace'
import { cn } from '@/shared/lib/cn'
import { sectionGroupLabels, sectionPath, visibleSections, type WorkspaceSection } from './workspace-sections'

interface WorkspaceNavProps {
  basePath: string
  role: MemberRole
}

const sidebarLinkClassName = ({ isActive }: { isActive: boolean }) =>
  cn(
    'flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
    isActive ? 'bg-indigo-50 text-indigo-700' : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900',
  )

const pillLinkClassName = ({ isActive }: { isActive: boolean }) =>
  cn(
    'inline-flex shrink-0 items-center gap-1.5 rounded-full px-3 py-1.5 text-sm font-medium whitespace-nowrap transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
    isActive ? 'bg-indigo-600 text-white' : 'bg-white text-slate-600 ring-1 ring-inset ring-slate-200 hover:bg-slate-50',
  )

export function WorkspaceSidebarNav({ basePath, role }: WorkspaceNavProps) {
  const sections = visibleSections(role)
  const groups = (['work', 'settings'] as const).map((group) => ({ group, items: sections.filter((section) => section.group === group) }))

  return (
    <nav aria-label="Secciones del espacio de trabajo" className="space-y-6">
      <Link
        to={`${basePath}/quotes/new`}
        className="flex h-10 items-center justify-center gap-2 rounded-lg bg-indigo-600 px-4 text-sm font-medium text-white shadow-sm transition-colors hover:bg-indigo-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
      >
        <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4">
          <path d="M10.75 4.75a.75.75 0 0 0-1.5 0v4.5h-4.5a.75.75 0 0 0 0 1.5h4.5v4.5a.75.75 0 0 0 1.5 0v-4.5h4.5a.75.75 0 0 0 0-1.5h-4.5v-4.5Z" />
        </svg>
        Nueva cuenta de cobro
      </Link>
      {groups.map(({ group, items }) => (
        <div key={group}>
          <p className="mb-1 px-3 text-xs font-semibold uppercase tracking-wide text-slate-400">{sectionGroupLabels[group]}</p>
          <ul className="space-y-0.5">
            {items.map((section) => (
              <li key={section.path}>
                <NavLink to={sectionPath(basePath, section)} end={section.end} className={sidebarLinkClassName}>
                  {section.icon}
                  {section.label}
                </NavLink>
              </li>
            ))}
          </ul>
        </div>
      ))}
    </nav>
  )
}

export function WorkspacePillNav({ basePath, role }: WorkspaceNavProps) {
  const sections = visibleSections(role)
  const listRef = useRef<HTMLUListElement>(null)
  const { pathname } = useLocation()

  useEffect(() => {
    listRef.current?.querySelector('[aria-current="page"]')?.scrollIntoView({ block: 'nearest', inline: 'center' })
  }, [pathname])

  return (
    <nav aria-label="Secciones del espacio de trabajo">
      <ul ref={listRef} className="flex gap-2 overflow-x-auto px-4 py-2.5 [scrollbar-width:none] sm:px-6">
        {sections.map((section: WorkspaceSection) => (
          <li key={section.path}>
            <NavLink to={sectionPath(basePath, section)} end={section.end} className={pillLinkClassName}>
              {section.shortLabel}
            </NavLink>
          </li>
        ))}
      </ul>
    </nav>
  )
}
