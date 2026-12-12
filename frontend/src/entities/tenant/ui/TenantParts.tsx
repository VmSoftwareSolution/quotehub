import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import { formatTenantDocumentNumber } from '../lib/format-tenant-document'
import { personTypeLabels, type TenantSummary } from '../model/types'

const dateFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'medium' })
const dateTimeFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'full', timeStyle: 'short' })

export function TenantIdentity({ tenant }: { tenant: TenantSummary }) {
  return (
    <div className="flex min-w-0 items-center gap-3">
      <Avatar name={tenant.display_name} seed={tenant.id} />
      <div className="min-w-0">
        <p className="truncate font-medium text-slate-900" title={tenant.display_name}>
          {tenant.display_name}
        </p>
        <p className="truncate text-xs text-slate-500" title={tenant.legal_name ?? undefined}>
          {tenant.legal_name ?? personTypeLabels[tenant.person_type]}
        </p>
      </div>
    </div>
  )
}

export function TenantDocument({ tenant }: { tenant: TenantSummary }) {
  return (
    <span className="inline-flex items-center gap-2 whitespace-nowrap">
      <span className="rounded bg-slate-100 px-1.5 py-0.5 text-[10px] font-semibold tracking-wide text-slate-500">
        {tenant.document_type.toUpperCase()}
      </span>
      <span className="font-mono text-xs tabular-nums text-slate-700">{formatTenantDocumentNumber(tenant)}</span>
    </span>
  )
}

export function TenantStatusBadge({ isActive }: { isActive: boolean }) {
  return (
    <Badge tone={isActive ? 'emerald' : 'slate'} withDot>
      {isActive ? 'Activo' : 'Inactivo'}
    </Badge>
  )
}

export function TenantPdfApproval({ required }: { required: boolean }) {
  return required ? (
    <span className="inline-flex items-center gap-1.5 text-slate-700">
      <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4 text-amber-500">
        <path
          fillRule="evenodd"
          d="M10 1.94 3.5 4.6v4.65c0 4.04 2.74 7.47 6.5 8.81 3.76-1.34 6.5-4.77 6.5-8.8V4.6L10 1.94Zm3.03 6.09a.75.75 0 0 0-1.06-1.06L9.25 9.69 8.03 8.47a.75.75 0 0 0-1.06 1.06l1.75 1.75a.75.75 0 0 0 1.06 0l3.25-3.25Z"
          clipRule="evenodd"
        />
      </svg>
      Exige aprobación
    </span>
  ) : (
    <span className="text-slate-400">Libre</span>
  )
}

export function TenantCreatedAt({ createdAt }: { createdAt: string }) {
  const date = new Date(createdAt)
  return (
    <time dateTime={createdAt} title={dateTimeFormat.format(date)} className="whitespace-nowrap text-slate-500">
      {dateFormat.format(date)}
    </time>
  )
}
