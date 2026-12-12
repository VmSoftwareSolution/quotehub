import type { ReactNode } from 'react'
import { Link, useParams } from 'react-router'
import { useSession } from '@/entities/session'
import { useMyWorkspace } from '@/entities/workspace'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Badge } from '@/shared/ui/Badge'

export function WorkspacePage() {
  const { tenantId = '' } = useParams()
  const session = useSession()
  const workspace = useMyWorkspace(tenantId)
  useDocumentTitle(workspace.data?.display_name)

  if (!workspace.data) {
    return null
  }

  const basePath = `/workspaces/${workspace.data.tenant_id}`
  const isAdmin = workspace.data.role === 'admin'

  return (
    <div className="space-y-8">
      <section>
        <h2 className="text-lg font-semibold text-slate-900">Hola, {session?.name}</h2>
        <p className="mt-1 text-sm text-slate-500">¿Qué quieres hacer hoy en {workspace.data.display_name}?</p>
      </section>

      <section aria-label="Accesos rápidos" className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        <ShortcutCard
          icon={documentIcon}
          title="Cotizaciones"
          description="Crea, envía y da seguimiento a las cotizaciones de tus clientes."
          badge={<Badge tone="slate">Próximamente</Badge>}
        />
        <ShortcutCard
          to={`${basePath}/quote-reasons`}
          icon={tagIcon}
          title="Motivos de cotización"
          description="Define por qué se cotiza (repuestos, soporte, …) y la abreviación que identifica cada motivo."
        />
        {isAdmin && (
          <>
            <ShortcutCard
              to={`${basePath}/users`}
              icon={usersIcon}
              title="Usuarios"
              description="Consulta quién tiene acceso a este espacio de trabajo y con qué rol."
            />
            <ShortcutCard
              to={`${basePath}/users/new`}
              icon={userPlusIcon}
              title="Nuevo usuario"
              description="Da acceso a una persona de tu equipo y asígnale su rol."
            />
          </>
        )}
      </section>
    </div>
  )
}

interface ShortcutCardProps {
  to?: string
  icon: ReactNode
  title: string
  description: string
  badge?: ReactNode
}

function ShortcutCard({ to, icon, title, description, badge }: ShortcutCardProps) {
  const content = (
    <>
      <div className="flex items-start justify-between gap-3">
        <span
          className={
            to
              ? 'grid size-10 place-items-center rounded-xl bg-indigo-50 text-indigo-600'
              : 'grid size-10 place-items-center rounded-xl bg-slate-100 text-slate-400'
          }
          aria-hidden="true"
        >
          {icon}
        </span>
        {badge}
      </div>
      <h3 className={to ? 'mt-4 font-semibold text-slate-900 group-hover:text-indigo-700' : 'mt-4 font-semibold text-slate-500'}>{title}</h3>
      <p className="mt-1 text-sm text-slate-500">{description}</p>
    </>
  )

  if (!to) {
    return <div className="rounded-2xl border border-dashed border-slate-300 bg-white/60 p-6">{content}</div>
  }

  return (
    <Link
      to={to}
      className="group rounded-2xl border border-slate-200 bg-white p-6 shadow-sm transition hover:border-indigo-300 hover:shadow-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
    >
      {content}
    </Link>
  )
}

const documentIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path fillRule="evenodd" d="M4.5 2A1.5 1.5 0 0 0 3 3.5v13A1.5 1.5 0 0 0 4.5 18h11a1.5 1.5 0 0 0 1.5-1.5V7.621a1.5 1.5 0 0 0-.44-1.06l-4.12-4.122A1.5 1.5 0 0 0 11.378 2H4.5Zm2.25 8.5a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Zm0 3a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Z" clipRule="evenodd" />
  </svg>
)

const usersIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path d="M7 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6ZM14.5 9a2.5 2.5 0 1 0 0-5 2.5 2.5 0 0 0 0 5ZM1.615 16.428a1.224 1.224 0 0 1-.569-1.175 6.002 6.002 0 0 1 11.908 0c.058.467-.172.92-.57 1.174A9.953 9.953 0 0 1 7 18a9.953 9.953 0 0 1-5.385-1.572ZM14.5 16h-.106c.07-.297.088-.611.048-.933a7.47 7.47 0 0 0-1.588-3.755 4.502 4.502 0 0 1 5.874 2.636.818.818 0 0 1-.36.98A7.465 7.465 0 0 1 14.5 16Z" />
  </svg>
)

const userPlusIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path d="M10 5a3 3 0 1 1-6 0 3 3 0 0 1 6 0ZM1.615 16.428a1.224 1.224 0 0 1-.569-1.175 6.002 6.002 0 0 1 11.908 0c.058.467-.172.92-.57 1.174A9.953 9.953 0 0 1 7 18a9.953 9.953 0 0 1-5.385-1.572ZM16.25 5.75a.75.75 0 0 0-1.5 0v2h-2a.75.75 0 0 0 0 1.5h2v2a.75.75 0 0 0 1.5 0v-2h2a.75.75 0 0 0 0-1.5h-2v-2Z" />
  </svg>
)

const tagIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path fillRule="evenodd" d="M4.5 2A2.5 2.5 0 0 0 2 4.5v3.879a2.5 2.5 0 0 0 .732 1.767l7.5 7.5a2.5 2.5 0 0 0 3.536 0l3.878-3.878a2.5 2.5 0 0 0 0-3.536l-7.5-7.5A2.5 2.5 0 0 0 8.38 2H4.5ZM5 6a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)
