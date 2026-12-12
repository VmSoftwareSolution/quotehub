import { useMutation, useQueryClient } from '@tanstack/react-query'
import { clientQueryKeys, tenantClientsPath, type ClientRequestFields } from '@/entities/client'
import { apiRequest } from '@/shared/api'

export interface UpdateClientRequest extends ClientRequestFields {
  is_active: boolean
}

export interface UpdateClientResponse {
  client_id: string
}

export function useUpdateClient(tenantId: string, clientId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateClientRequest) =>
      apiRequest<UpdateClientResponse>(tenantClientsPath(tenantId, clientId), { method: 'PUT', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: clientQueryKeys.all(tenantId) }),
  })
}
