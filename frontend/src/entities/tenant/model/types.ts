export type PersonType = 'natural' | 'juridica'

export type DocumentType = 'cc' | 'nit'

export const documentTypeByPersonType: Record<PersonType, DocumentType> = {
  natural: 'cc',
  juridica: 'nit',
}

export const personTypeLabels: Record<PersonType, string> = {
  natural: 'Persona natural',
  juridica: 'Persona jurídica',
}

export interface TenantSummary {
  id: string
  person_type: PersonType
  display_name: string
  legal_name: string | null
  document_type: DocumentType
  document_number: string
  verification_digit: number | null
  require_approval_for_pdf: boolean
  is_active: boolean
  created_at: string
}

export interface TenantDetail extends TenantSummary {
  ruts: string[]
}

export type TenantSortField = 'name' | 'document_number' | 'status' | 'created_at'
