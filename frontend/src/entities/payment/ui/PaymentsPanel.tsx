import type { ReactNode } from 'react'
import { formatCurrency } from '@/shared/lib/format-currency'
import { formatDateTime, formatIsoDate } from '@/shared/lib/local-date'
import { formatFileSize } from '@/shared/lib/format-file-size'
import type { Payment, PaymentAttachment } from '../model/types'

interface PaymentsPanelProps {
  amount: number
  paidAmount: number
  balance: number
  payments: readonly Payment[]
  action?: ReactNode
  onOpenAttachment: (payment: Payment, attachment: PaymentAttachment) => void
}

export function PaymentsPanel({ amount, paidAmount, balance, payments, action, onOpenAttachment }: PaymentsPanelProps) {
  const progress = amount > 0 ? Math.min(100, Math.round((paidAmount / amount) * 100)) : 0

  return (
    <div className="space-y-5">
      <div>
        <div className="flex items-end justify-between gap-3 text-sm">
          <div>
            <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Pagado</p>
            <p className="font-semibold tabular-nums text-emerald-700">{formatCurrency(paidAmount)}</p>
          </div>
          <div className="text-right">
            <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Saldo</p>
            <p className="font-semibold tabular-nums text-slate-900">{formatCurrency(balance)}</p>
          </div>
        </div>
        <div
          role="progressbar"
          aria-label="Avance del pago"
          aria-valuemin={0}
          aria-valuemax={100}
          aria-valuenow={progress}
          aria-valuetext={`${progress}% pagado`}
          className="mt-2 h-2 overflow-hidden rounded-full bg-slate-100"
        >
          <div className="h-full rounded-full bg-emerald-500 transition-[width]" style={{ width: `${progress}%` }} />
        </div>
        <p className="mt-1 text-xs text-slate-500">{progress}% de {formatCurrency(amount)}</p>
      </div>

      {action}

      {payments.length === 0 ? (
        <p className="text-sm text-slate-500">Aún no se han registrado abonos.</p>
      ) : (
        <ul className="divide-y divide-slate-100 rounded-xl ring-1 ring-slate-200">
          {payments.map((payment) => (
            <li key={payment.id} className="px-4 py-3 text-sm">
              <div className="flex items-center justify-between gap-3">
                <span className="font-semibold tabular-nums text-slate-900">{formatCurrency(payment.amount)}</span>
                <time dateTime={payment.paid_on} className="text-slate-600">
                  {formatIsoDate(payment.paid_on)}
                </time>
              </div>
              {payment.note && <p className="mt-1 text-slate-600">{payment.note}</p>}
              {payment.attachments.length > 0 && (
                <ul aria-label="Comprobantes" className="mt-2 flex flex-wrap gap-2">
                  {payment.attachments.map((attachment) => (
                    <li key={attachment.id}>
                      <button
                        type="button"
                        onClick={() => onOpenAttachment(payment, attachment)}
                        title={`${attachment.file_name} · ${formatFileSize(attachment.size_bytes)}`}
                        className="inline-flex max-w-48 items-center gap-1.5 rounded-md bg-slate-50 px-2 py-1 text-xs font-medium text-indigo-700 ring-1 ring-inset ring-slate-200 hover:bg-indigo-50"
                      >
                        <span aria-hidden="true">{attachment.content_type === 'application/pdf' ? '📄' : '🖼️'}</span>
                        <span className="truncate">{attachment.file_name}</span>
                      </button>
                    </li>
                  ))}
                </ul>
              )}
              <p className="mt-1 text-xs text-slate-500">
                Registrado por {payment.registered_by} · <time dateTime={payment.created_at}>{formatDateTime(payment.created_at)}</time>
              </p>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
