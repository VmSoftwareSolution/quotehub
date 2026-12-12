import { Link } from 'react-router'
import { hasRole, roleLabels, useSession } from '@/entities/session'

export function HomePage() {
  const session = useSession()
  const isSuperAdmin = hasRole(session, 'super_admin')

  return (
    <div className="mx-auto max-w-5xl">
      <header className="mb-8">
        <h1 className="text-2xl font-semibold tracking-tight text-slate-900">Hola, {session?.name}</h1>
        <p className="mt-2 text-sm text-slate-500">
          {session && session.roles.length > 0
            ? `Ingresaste como ${session.roles.map((role) => roleLabels[role].toLowerCase()).join(', ')}.`
            : 'Tu usuario aún no tiene un rol asignado. Comunícate con el administrador.'}
        </p>
      </header>

      {isSuperAdmin ? (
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
      ) : (
        <div className="rounded-2xl border border-dashed border-slate-300 bg-white p-10 text-center">
          <h2 className="font-semibold text-slate-900">Pronto verás aquí tus cotizaciones</h2>
          <p className="mt-1 text-sm text-slate-500">Estamos habilitando los módulos de tu espacio de trabajo.</p>
        </div>
      )}
    </div>
  )
}
