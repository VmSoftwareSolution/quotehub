export type IssuerPersonType = 'natural' | 'juridica'

export type IssuerDocumentType = 'cc' | 'nit'

export type BankAccountType = 'ahorros' | 'corriente'

export const bankAccountTypes: readonly BankAccountType[] = ['ahorros', 'corriente']

export const bankAccountTypeLabels: Record<BankAccountType, string> = {
  ahorros: 'Ahorros',
  corriente: 'Corriente',
}

export interface BillingIssuer {
  person_type: IssuerPersonType
  display_name: string
  legal_name: string | null
  document_type: IssuerDocumentType
  document_number: string
  verification_digit: number | null
}

export interface BillingProfile {
  document_issue_place: string | null
  economic_activities: string
  tax_regime: string
  address: string
  city: string
  phone: string
  email: string
  bank_name: string
  bank_account_type: BankAccountType
  bank_account_number: string
  declarations: string
  updated_at: string
}

export interface BillingProfileView {
  issuer: BillingIssuer
  profile: BillingProfile | null
}
