import { Link, Navigate } from 'react-router'
import { hasRole, roleLabels, useSession } from '@/entities/session'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { PageHeader } from '@/shared/ui/PageHeader'

export function HomePage() {
  const session = useSession()
  const isSuperAdmin = hasRole(session, 'super_admin')
  useDocumentTitle('Inicio')

  if (!isSuperAdmin) {
    return <Navigate to="/workspaces" replace />
  }

  return (
    <div className="mx-auto max-w-5xl">
      <PageHeader title={`Hola, ${session?.name ?? ''}`} description={`Ingresaste como ${roleLabels.super_admin.toLowerCase()}. ¿Qué quieres hacer hoy?`} />

      <div className="grid gap-4 sm:grid-cols-2">
        <Link
          to="/admin/tenants"
          className="group rounded-2xl border border-slate-200 bg-white p-6 shadow-sm transition hover:border-indigo-300 hover:shadow-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
        >
          <span className="grid size-10 place-items-center rounded-xl bg-indigo-50 text-indigo-600" aria-hidden="true">
            <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
              <path d="M3 4.5A1.5 1.5 0 0 1 4.5 3h11A1.5 1.5 0 0 1 17 4.5v1A1.5 1.5 0 0 1 15.5 7h-11A1.5 1.5 0 0 1 3 5.5v-1Zm0 5A1.5 1.5 0 0 1 4.5 8h11A1.5 1.5 0 0 1 17 9.5v1a1.5 1.5 0 0 1-1.5 1.5h-11A1.5 1.5 0 0 1 3 10.5v-1Zm1.5 3.5A1.5 1.5 0 0 0 3 14.5v1A1.5 1.5 0 0 0 4.5 17h11a1.5 1.5 0 0 0 1.5-1.5v-1a1.5 1.5 0 0 0-1.5-1.5h-11Z" />
            </svg>
          </span>
          <h2 className="mt-4 font-semibold text-slate-900 group-hover:text-indigo-700">Espacios de trabajo</h2>
          <p className="mt-1 text-sm text-slate-500">Consulta los clientes registrados y su estado.</p>
        </Link>
        <Link
          to="/admin/tenants/new"
          className="group rounded-2xl border border-slate-200 bg-white p-6 shadow-sm transition hover:border-indigo-300 hover:shadow-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
        >
          <span className="grid size-10 place-items-center rounded-xl bg-indigo-50 text-indigo-600" aria-hidden="true">
            <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
              <path d="M10 3a1 1 0 0 1 1 1v5h5a1 1 0 1 1 0 2h-5v5a1 1 0 1 1-2 0v-5H4a1 1 0 1 1 0-2h5V4a1 1 0 0 1 1-1Z" />
            </svg>
          </span>
          <h2 className="mt-4 font-semibold text-slate-900 group-hover:text-indigo-700">Crear espacio de trabajo</h2>
          <p className="mt-1 text-sm text-slate-500">Registra un cliente nuevo y su administrador inicial.</p>
        </Link>
      </div>
    </div>
  )
}
