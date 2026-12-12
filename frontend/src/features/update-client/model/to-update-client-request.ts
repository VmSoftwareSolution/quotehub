import { toClientRequestFields, type ClientDetail, type ClientFormValues } from '@/entities/client'
import type { UpdateClientRequest } from '../api/update-client'

export function toUpdateClientRequest(values: ClientFormValues, client: ClientDetail): UpdateClientRequest {
  return { ...toClientRequestFields(values), is_active: client.is_active }
}
