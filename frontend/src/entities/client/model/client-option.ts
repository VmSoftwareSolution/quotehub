import { formatDocumentNumber } from '@/shared/lib/identity-document'
import type { Client } from './types'

export interface ClientOption {
  id: string
  label: string
}

export function toClientOption(client: Pick<Client, 'id' | 'name' | 'document_type' | 'document_number' | 'verification_digit'>): ClientOption {
  return {
    id: client.id,
    label: `${client.name} (${client.document_type.toUpperCase()} ${formatDocumentNumber(client.document_number, client.verification_digit)})`,
  }
}
