import { useMutation, useQueryClient } from '@tanstack/react-query'
import { clientQueryKeys, tenantClientsPath, type ClientRequestFields } from '@/entities/client'
import { apiRequest } from '@/shared/api'

export type CreateClientRequest = ClientRequestFields

export interface CreateClientResponse {
  client_id: string
}

export function useCreateClient(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CreateClientRequest) => apiRequest<CreateClientResponse>(tenantClientsPath(tenantId), { method: 'POST', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: clientQueryKeys.all(tenantId) }),
  })
}
