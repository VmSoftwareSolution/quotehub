export type QuoteReasonSortField = 'name' | 'abbreviation' | 'status' | 'created_at'

export interface QuoteReason {
  id: string
  name: string
  abbreviation: string
  description: string
  is_active: boolean
  created_at: string
}

export interface QuoteReasonDetail extends QuoteReason {
  tenant_id: string
}
