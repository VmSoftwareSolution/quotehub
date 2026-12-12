import { toClientRequestFields, type ClientFormValues } from '@/entities/client'
import type { CreateClientRequest } from '../api/create-client'

export function toCreateClientRequest(values: ClientFormValues): CreateClientRequest {
  return toClientRequestFields(values)
}
