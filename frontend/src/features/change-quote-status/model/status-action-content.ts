import { quoteStatusLabels, type QuoteStatus } from '@/entities/quote'

export interface StatusConfirmation {
  title: string
  description: string
  submitLabel: string
  pendingLabel: string
  tone: 'primary' | 'danger'
}

export interface StatusActionContent {
  label: string
  tone: 'default' | 'danger'
  confirmation: StatusConfirmation | null
}

const contentByStatus: Partial<Record<QuoteStatus, StatusActionContent>> = {
  in_review: { label: 'Enviar a revisión', tone: 'default', confirmation: null },
  created: {
    label: 'Devolver para corregir',
    tone: 'default',
    confirmation: {
      title: '¿Devolver la cuenta de cobro para corregir?',
      description: 'Vuelve al estado Creada y se podrá editar de nuevo. Cuenta en la nota qué hay que corregir.',
      submitLabel: 'Sí, devolver',
      pendingLabel: 'Devolviendo…',
      tone: 'primary',
    },
  },
  sent: { label: 'Marcar como enviada', tone: 'default', confirmation: null },
  pending_payment: { label: 'Marcar pendiente de pago', tone: 'default', confirmation: null },
  cancelled: {
    label: 'Anular',
    tone: 'danger',
    confirmation: {
      title: '¿Anular la cuenta de cobro?',
      description: 'La anulación es definitiva: la cuenta de cobro deja de estar vigente y no se puede deshacer.',
      submitLabel: 'Sí, anular',
      pendingLabel: 'Anulando…',
      tone: 'danger',
    },
  },
}

export function statusActionContent(status: QuoteStatus): StatusActionContent {
  return contentByStatus[status] ?? { label: `Cambiar a ${quoteStatusLabels[status]}`, tone: 'default', confirmation: null }
}

export const maxStatusNoteLength = 500
