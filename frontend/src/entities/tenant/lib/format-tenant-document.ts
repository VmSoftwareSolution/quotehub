import { formatDocumentNumber } from '@/shared/lib/identity-document'
import type { TenantSummary } from '../model/types'

type TenantDocument = Pick<TenantSummary, 'document_type' | 'document_number' | 'verification_digit'>

export function formatTenantDocumentNumber({ document_number, verification_digit }: TenantDocument): string {
  return formatDocumentNumber(document_number, verification_digit)
}
