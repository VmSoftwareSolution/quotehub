import type { ReactNode } from 'react'
import { Link, useParams } from 'react-router'
import { useSession } from '@/entities/session'
import { useMyWorkspace } from '@/entities/workspace'
import { useDocumentTitle } from '@/shared/lib/use-document-title'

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
          to={`${basePath}/quotes`}
          icon={documentIcon}
          title="Cuentas de cobro"
          description="Emite, descarga y da seguimiento al pago de tus cuentas de cobro."
        />
        <ShortcutCard
          to={`${basePath}/clients`}
          icon={buildingIcon}
          title="Clientes"
          description="Personas y empresas a las que les cobras, con su documento y datos de contacto."
        />
        <ShortcutCard
          to={`${basePath}/quote-reasons`}
          icon={tagIcon}
          title="Motivos de cotización"
          description="Define por qué se cotiza (repuestos, soporte, …) y la abreviación que identifica cada motivo."
        />
        <ShortcutCard
          to={`${basePath}/billing-profile`}
          icon={bankIcon}
          title="Perfil de cobro"
          description={
            isAdmin
              ? 'Configura el beneficiario, la cuenta bancaria y las declaraciones legales de tus cuentas de cobro.'
              : 'Consulta el beneficiario, la cuenta bancaria y las declaraciones legales de las cuentas de cobro.'
          }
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
  to: string
  icon: ReactNode
  title: string
  description: string
}

function ShortcutCard({ to, icon, title, description }: ShortcutCardProps) {
  return (
    <Link
      to={to}
      className="group rounded-2xl border border-slate-200 bg-white p-6 shadow-sm transition hover:border-indigo-300 hover:shadow-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
    >
      <span className="grid size-10 place-items-center rounded-xl bg-indigo-50 text-indigo-600" aria-hidden="true">
        {icon}
      </span>
      <h3 className="mt-4 font-semibold text-slate-900 group-hover:text-indigo-700">{title}</h3>
      <p className="mt-1 text-sm text-slate-500">{description}</p>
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

const buildingIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path fillRule="evenodd" d="M4 16.5v-13h-.25a.75.75 0 0 1 0-1.5h12.5a.75.75 0 0 1 0 1.5H16v13h.25a.75.75 0 0 1 0 1.5h-3.5a.75.75 0 0 1-.75-.75v-2.5a.75.75 0 0 0-.75-.75h-2.5a.75.75 0 0 0-.75.75v2.5a.75.75 0 0 1-.75.75h-3.5a.75.75 0 0 1 0-1.5H4Zm3-11a.5.5 0 0 1 .5-.5h1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-1a.5.5 0 0 1-.5-.5v-1ZM7.5 9a.5.5 0 0 0-.5.5v1a.5.5 0 0 0 .5.5h1a.5.5 0 0 0 .5-.5v-1a.5.5 0 0 0-.5-.5h-1ZM11 5.5a.5.5 0 0 1 .5-.5h1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-1a.5.5 0 0 1-.5-.5v-1Zm.5 3.5a.5.5 0 0 0-.5.5v1a.5.5 0 0 0 .5.5h1a.5.5 0 0 0 .5-.5v-1a.5.5 0 0 0-.5-.5h-1Z" clipRule="evenodd" />
  </svg>
)

const bankIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path fillRule="evenodd" d="M9.674 2.075a.75.75 0 0 1 .652 0l7.25 3.5A.75.75 0 0 1 17 6.957V16.5h.25a.75.75 0 0 1 0 1.5H2.75a.75.75 0 0 1 0-1.5H3V6.957a.75.75 0 0 1-.576-1.382l7.25-3.5ZM11 6a1 1 0 1 1-2 0 1 1 0 0 1 2 0ZM7.5 9.75a.75.75 0 0 0-1.5 0v5.5a.75.75 0 0 0 1.5 0v-5.5Zm3.25 0a.75.75 0 0 0-1.5 0v5.5a.75.75 0 0 0 1.5 0v-5.5Zm3.25 0a.75.75 0 0 0-1.5 0v5.5a.75.75 0 0 0 1.5 0v-5.5Z" clipRule="evenodd" />
  </svg>
)

const tagIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
    <path fillRule="evenodd" d="M4.5 2A2.5 2.5 0 0 0 2 4.5v3.879a2.5 2.5 0 0 0 .732 1.767l7.5 7.5a2.5 2.5 0 0 0 3.536 0l3.878-3.878a2.5 2.5 0 0 0 0-3.536l-7.5-7.5A2.5 2.5 0 0 0 8.38 2H4.5ZM5 6a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)
