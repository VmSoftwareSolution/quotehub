import type { ReactNode } from 'react'
import { formatDateTime } from '@/shared/lib/local-date'
import { bankAccountTypeLabels, type BillingIssuer, type BillingProfile } from '../model/types'
import { BillingIssuerCard } from './BillingIssuerCard'

interface BillingProfileSummaryProps {
  issuer: BillingIssuer
  profile: BillingProfile
}

export function BillingProfileSummary({ issuer, profile }: BillingProfileSummaryProps) {
  return (
    <div className="space-y-6">
      <SummarySection title="Datos del beneficiario">
        <BillingIssuerCard issuer={issuer} />
        <SummaryItem label="Lugar de expedición del documento" value={profile.document_issue_place ?? 'No indicado'} />
        <SummaryItem label="Actividades económicas (RUT)" value={profile.economic_activities} />
        <SummaryItem label="Calidad tributaria" value={profile.tax_regime} wide />
        <SummaryItem label="Dirección" value={profile.address} />
        <SummaryItem label="Ciudad" value={profile.city} />
        <SummaryItem label="Teléfono" value={profile.phone} />
        <SummaryItem label="Correo electrónico" value={profile.email} />
      </SummarySection>
      <SummarySection title="Datos bancarios">
        <SummaryItem label="Banco" value={profile.bank_name} />
        <SummaryItem label="Tipo de cuenta" value={bankAccountTypeLabels[profile.bank_account_type]} />
        <SummaryItem label="Número de cuenta" value={<span className="font-mono tabular-nums">{profile.bank_account_number}</span>} />
      </SummarySection>
      <SummarySection title="Declaraciones legales">
        <div className="space-y-3 text-sm text-slate-700 sm:col-span-6">
          {profile.declarations.split(/\n\s*\n/).map((paragraph) => (
            <p key={paragraph}>{paragraph}</p>
          ))}
        </div>
      </SummarySection>
      <p className="text-xs text-slate-500">Última actualización: {formatDateTime(profile.updated_at)}</p>
    </div>
  )
}

function SummarySection({ title, children }: { title: string; children: ReactNode }) {
  return (
    <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
      <h2 className="text-base font-semibold text-slate-900">{title}</h2>
      <div className="mt-4 grid gap-5 sm:grid-cols-6">{children}</div>
    </section>
  )
}

function SummaryItem({ label, value, wide = false }: { label: string; value: ReactNode; wide?: boolean }) {
  return (
    <dl className={wide ? 'sm:col-span-6' : 'sm:col-span-3'}>
      <dt className="text-xs font-medium uppercase tracking-wide text-slate-500">{label}</dt>
      <dd className="mt-1 text-sm break-words text-slate-900">{value}</dd>
    </dl>
  )
}
