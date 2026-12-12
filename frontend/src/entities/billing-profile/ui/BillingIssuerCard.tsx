import { formatDocumentNumber } from '@/shared/lib/identity-document'
import type { BillingIssuer } from '../model/types'

const documentLabels: Record<BillingIssuer['document_type'], string> = {
  cc: 'Cédula de ciudadanía',
  nit: 'NIT',
}

export function BillingIssuerCard({ issuer }: { issuer: BillingIssuer }) {
  const name = issuer.legal_name ?? issuer.display_name
  return (
    <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 text-sm sm:col-span-6">
      <dl className="grid gap-4 sm:grid-cols-2">
        <div className="min-w-0">
          <dt className="text-xs font-medium uppercase tracking-wide text-slate-500">Beneficiario</dt>
          <dd className="mt-1 truncate font-medium text-slate-900" title={name}>
            {name}
          </dd>
        </div>
        <div className="min-w-0">
          <dt className="text-xs font-medium uppercase tracking-wide text-slate-500">{documentLabels[issuer.document_type]}</dt>
          <dd className="mt-1 font-mono tabular-nums text-slate-900">{formatDocumentNumber(issuer.document_number, issuer.verification_digit)}</dd>
        </div>
      </dl>
      <p className="mt-3 text-xs text-slate-500">Estos datos salen del espacio de trabajo. Si hay un error, pide al equipo de QuoteHub que lo corrija.</p>
    </div>
  )
}
