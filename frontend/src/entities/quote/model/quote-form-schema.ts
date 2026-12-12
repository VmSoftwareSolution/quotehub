import { z } from 'zod'
import type { QuoteDetail } from './types'

export const quoteLimits = {
  issueCity: 100,
  description: 2000,
  contractReference: 50,
} as const

const isoDatePattern = /^\d{4}-\d{2}-\d{2}$/
const amountPattern = /^\d+(\.\d{1,2})?$/

export const quoteFormSchema = z
  .object({
    client_id: z.string().min(1, 'Elige el cliente.'),
    quote_reason_id: z.string().min(1, 'Elige el motivo.'),
    issue_city: z.string().trim().min(1, 'La ciudad de emisión es obligatoria.').max(quoteLimits.issueCity, `Máximo ${quoteLimits.issueCity} caracteres.`),
    issue_date: z.string().regex(isoDatePattern, 'Ingresa la fecha de emisión.'),
    amount: z
      .string()
      .trim()
      .min(1, 'El valor es obligatorio.')
      .regex(amountPattern, 'Ingresa un valor numérico con máximo 2 decimales, sin puntos de miles.')
      .refine((value) => Number(value) > 0, 'El valor debe ser mayor que cero.'),
    description: z
      .string()
      .trim()
      .min(1, 'La descripción del concepto es obligatoria.')
      .max(quoteLimits.description, `Máximo ${quoteLimits.description} caracteres.`),
    period_start: z.string(),
    period_end: z.string(),
    contract_reference: z.string().trim().max(quoteLimits.contractReference, `Máximo ${quoteLimits.contractReference} caracteres.`),
  })
  .superRefine(
    (values, ctx) => {
      const hasStart = values.period_start !== ''
      const hasEnd = values.period_end !== ''
      if (hasStart && !hasEnd) {
        ctx.addIssue({ code: 'custom', path: ['period_end'], message: 'Indica también la fecha final del periodo.' })
      }
      if (hasEnd && !hasStart) {
        ctx.addIssue({ code: 'custom', path: ['period_start'], message: 'Indica también la fecha inicial del periodo.' })
      }
      if (hasStart && hasEnd && values.period_end < values.period_start) {
        ctx.addIssue({ code: 'custom', path: ['period_end'], message: 'La fecha final no puede ser anterior a la inicial.' })
      }
    },
    { when: (payload) => typeof payload.value === 'object' && payload.value !== null },
  )

export type QuoteFormInput = z.input<typeof quoteFormSchema>
export type QuoteFormValues = z.output<typeof quoteFormSchema>

export const quoteFormFields = new Set<string>([
  'client_id',
  'quote_reason_id',
  'issue_city',
  'issue_date',
  'amount',
  'description',
  'period_start',
  'period_end',
  'contract_reference',
])

interface NewQuoteFormDefaults {
  clientId: string
  issueCity: string
  issueDate: string
}

export function toNewQuoteForm({ clientId, issueCity, issueDate }: NewQuoteFormDefaults): QuoteFormInput {
  return {
    client_id: clientId,
    quote_reason_id: '',
    issue_city: issueCity,
    issue_date: issueDate,
    amount: '',
    description: '',
    period_start: '',
    period_end: '',
    contract_reference: '',
  }
}

export function toQuoteForm(quote: QuoteDetail): QuoteFormInput {
  return {
    client_id: quote.client.id,
    quote_reason_id: quote.quote_reason.id,
    issue_city: quote.issue_city,
    issue_date: quote.issue_date,
    amount: String(quote.amount),
    description: quote.description,
    period_start: quote.period_start ?? '',
    period_end: quote.period_end ?? '',
    contract_reference: quote.contract_reference ?? '',
  }
}

export interface QuoteRequestFields {
  client_id: string
  quote_reason_id: string
  issue_city: string
  issue_date: string
  amount: number
  description: string
  period_start: string | null
  period_end: string | null
  contract_reference: string | null
}

function nullIfBlank(value: string): string | null {
  return value === '' ? null : value
}

export function toQuoteRequestFields(values: QuoteFormValues): QuoteRequestFields {
  return {
    client_id: values.client_id,
    quote_reason_id: values.quote_reason_id,
    issue_city: values.issue_city,
    issue_date: values.issue_date,
    amount: Number(values.amount),
    description: values.description,
    period_start: nullIfBlank(values.period_start),
    period_end: nullIfBlank(values.period_end),
    contract_reference: nullIfBlank(values.contract_reference),
  }
}

export const quoteConflictFieldByCode: Record<string, keyof QuoteFormInput> = {
  'client.inactive': 'client_id',
  'client.not_found': 'client_id',
  'quote_reason.inactive': 'quote_reason_id',
  'quote_reason.not_found': 'quote_reason_id',
}
