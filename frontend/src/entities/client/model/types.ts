export type ClientDocumentType = 'cc' | 'nit'

export const clientDocumentTypeLabels: Record<ClientDocumentType, string> = {
  cc: 'Cédula de ciudadanía',
  nit: 'NIT',
}

export type ClientSortField = 'name' | 'city' | 'status' | 'created_at'

export interface Client {
  id: string
  name: string
  document_type: ClientDocumentType
  document_number: string
  verification_digit: number | null
  city: string
  contact_name: string | null
  is_active: boolean
  created_at: string
}

export interface ClientDetail extends Client {
  tenant_id: string
  address: string
  contact_email: string | null
  contact_phone: string | null
}
