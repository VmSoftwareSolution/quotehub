import type { BadgeTone } from '@/shared/ui/Badge'

export type QuoteStatus = 'created' | 'in_review' | 'approved' | 'downloaded' | 'sent' | 'pending_payment' | 'partially_paid' | 'paid' | 'cancelled'

export const quoteStatuses: readonly QuoteStatus[] = [
  'created',
  'in_review',
  'approved',
  'downloaded',
  'sent',
  'pending_payment',
  'partially_paid',
  'paid',
  'cancelled',
]

export const quoteStatusLabels: Record<QuoteStatus, string> = {
  created: 'Creada',
  in_review: 'En revisión',
  approved: 'Aprobada',
  downloaded: 'Descargada',
  sent: 'Enviada',
  pending_payment: 'Pendiente de pago',
  partially_paid: 'Abonada',
  paid: 'Pagada',
  cancelled: 'Anulada',
}

export const quoteStatusTones: Record<QuoteStatus, BadgeTone> = {
  created: 'slate',
  in_review: 'amber',
  approved: 'cyan',
  downloaded: 'sky',
  sent: 'indigo',
  pending_payment: 'violet',
  partially_paid: 'teal',
  paid: 'emerald',
  cancelled: 'red',
}

export type QuoteSortField = 'number' | 'issue_date' | 'client' | 'amount' | 'status' | 'created_at'

export interface Quote {
  id: string
  number: number
  client_id: string
  client_name: string
  quote_reason_name: string
  quote_reason_abbreviation: string
  issue_date: string
  amount: number
  paid_amount: number
  balance: number
  status: QuoteStatus
  created_at: string
}

export interface QuoteClient {
  id: string
  name: string
  document_type: 'cc' | 'nit'
  document_number: string
  verification_digit: number | null
  city: string
  is_active: boolean
}

export interface QuoteReasonReference {
  id: string
  name: string
  abbreviation: string
  is_active: boolean
}

export interface QuotePaymentAttachment {
  id: string
  file_name: string
  content_type: string
  size_bytes: number
}

export interface QuotePayment {
  id: string
  amount: number
  paid_on: string
  note: string | null
  registered_by: string
  attachments: QuotePaymentAttachment[]
  created_at: string
}

export interface QuoteStatusChange {
  from_status: QuoteStatus | null
  to_status: QuoteStatus
  note: string | null
  changed_by: string
  changed_at: string
}

export interface QuoteDetail {
  id: string
  tenant_id: string
  number: number
  version: number
  status: QuoteStatus
  client: QuoteClient
  quote_reason: QuoteReasonReference
  issue_city: string
  issue_date: string
  amount: number
  amount_in_words: string
  description: string
  period_start: string | null
  period_end: string | null
  contract_reference: string | null
  paid_amount: number
  balance: number
  payments: QuotePayment[]
  status_history: QuoteStatusChange[]
  allowed_transitions: QuoteStatus[]
  can_edit: boolean
  can_preview: boolean
  can_approve: boolean
  can_download: boolean
  can_register_payment: boolean
  created_at: string
  updated_at: string
}

export interface QuotePreview {
  content_type: string
  pages: string[]
}
