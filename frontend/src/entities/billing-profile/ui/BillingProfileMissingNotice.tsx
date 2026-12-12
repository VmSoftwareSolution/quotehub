import { Link } from 'react-router'

interface BillingProfileMissingNoticeProps {
  configurePath: string
  canConfigure: boolean
}

export function BillingProfileMissingNotice({ configurePath, canConfigure }: BillingProfileMissingNoticeProps) {
  return (
    <div className="flex flex-col items-center rounded-2xl border border-amber-200 bg-white px-6 py-14 text-center shadow-sm">
      <span className="grid size-12 place-items-center rounded-full bg-amber-50 text-amber-600" aria-hidden="true">
        <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
          <path
            fillRule="evenodd"
            d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z"
            clipRule="evenodd"
          />
        </svg>
      </span>
      <h2 className="mt-4 font-semibold text-slate-900">Falta configurar el perfil de cobro</h2>
      <p className="mt-1 max-w-md text-sm text-slate-500">
        {canConfigure
          ? 'Antes de crear cuentas de cobro, registra los datos del beneficiario, la cuenta bancaria y las declaraciones legales.'
          : 'Antes de crear cuentas de cobro, el administrador del espacio de trabajo debe configurar el perfil de cobro. Pídele que lo haga.'}
      </p>
      <Link
        to={configurePath}
        className="mt-6 inline-flex h-10 items-center rounded-lg bg-indigo-600 px-4 text-sm font-medium text-white shadow-sm transition-colors hover:bg-indigo-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
      >
        {canConfigure ? 'Configurar perfil de cobro' : 'Ver perfil de cobro'}
      </Link>
    </div>
  )
}
