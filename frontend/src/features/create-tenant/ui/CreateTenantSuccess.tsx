import { Link } from 'react-router'
import type { CreateTenantResponse } from '../api/create-tenant'
import { Button } from '@/shared/ui/Button'
import { CopyButton } from '@/shared/ui/CopyButton'

interface CreateTenantSuccessProps {
  message: string
  result: CreateTenantResponse
  displayName: string
  adminEmail: string
  onCreateAnother: () => void
}

export function CreateTenantSuccess({ message, result, displayName, adminEmail, onCreateAnother }: CreateTenantSuccessProps) {
  return (
    <div role="status" className="rounded-2xl border border-emerald-200 bg-white p-6 shadow-sm sm:p-8">
      <div className="flex items-start gap-4">
        <div className="grid size-10 shrink-0 place-items-center rounded-full bg-emerald-100 text-emerald-700" aria-hidden="true">
          <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
            <path fillRule="evenodd" d="M16.7 5.3a1 1 0 0 1 0 1.4l-8 8a1 1 0 0 1-1.4 0l-4-4a1 1 0 1 1 1.4-1.4L8 12.6l7.3-7.3a1 1 0 0 1 1.4 0Z" clipRule="evenodd" />
          </svg>
        </div>
        <div className="min-w-0 flex-1">
          <h2 className="text-lg font-semibold text-slate-900">{message}</h2>
          <p className="mt-1 text-sm text-slate-600">
            <span className="font-medium text-slate-900">{displayName}</span> ya está disponible.{' '}
            {result.admin_has_existing_account ? (
              <>
                <span className="font-medium text-slate-900">{adminEmail}</span> ya tenía cuenta en QuoteHub: ingresará con su
                contraseña actual y verá este espacio de trabajo en su lista. La contraseña temporal no se usó.
              </>
            ) : (
              <>
                El administrador <span className="font-medium text-slate-900">{adminEmail}</span> deberá cambiar la contraseña
                temporal en su primer ingreso. Compártela por un canal seguro.
              </>
            )}
          </p>

          <dl className="mt-6 divide-y divide-slate-100 rounded-xl border border-slate-200 text-sm">
            <IdRow label="ID del espacio de trabajo" value={result.tenant_id} />
            <IdRow label="ID del administrador" value={result.admin_user_id} />
          </dl>

          <div className="mt-6 flex flex-wrap items-center gap-3">
            <Button onClick={onCreateAnother}>Crear otro espacio de trabajo</Button>
            <Link to="/admin/tenants" className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
              Ver espacios de trabajo
            </Link>
          </div>
        </div>
      </div>
    </div>
  )
}

function IdRow({ label, value }: { label: string; value: string }) {
  return (
    <div className="flex flex-wrap items-center justify-between gap-2 px-4 py-3">
      <dt className="text-slate-500">{label}</dt>
      <dd className="flex items-center gap-2 font-mono text-xs text-slate-800">
        <span className="break-all">{value}</span>
        <CopyButton value={value} />
      </dd>
    </div>
  )
}
