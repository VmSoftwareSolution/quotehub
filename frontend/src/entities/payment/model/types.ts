export interface PaymentAttachment {
  id: string
  file_name: string
  content_type: string
  size_bytes: number
}

export interface Payment {
  id: string
  amount: number
  paid_on: string
  note: string | null
  registered_by: string
  attachments: PaymentAttachment[]
  created_at: string
}
