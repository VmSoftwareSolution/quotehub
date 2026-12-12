import type { TenantSummary } from '../model/types'

type TenantDocument = Pick<TenantSummary, 'document_type' | 'document_number' | 'verification_digit'>

const thousands = /\B(?=(\d{3})+(?!\d))/g

export function formatTenantDocumentNumber({ document_number, verification_digit }: TenantDocument): string {
  const grouped = document_number.replace(thousands, '.')
  return verification_digit === null ? grouped : `${grouped}-${verification_digit}`
}
