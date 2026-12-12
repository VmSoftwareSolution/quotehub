import { useMutation, useQueryClient } from '@tanstack/react-query'
import { clientQueryKeys, tenantClientsPath } from '@/entities/client'
import { apiRequest } from '@/shared/api'

export interface DeleteClientResponse {
  client_id: string
}

export function useDeleteClient(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (clientId: string) => apiRequest<DeleteClientResponse>(tenantClientsPath(tenantId, clientId), { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: clientQueryKeys.all(tenantId) }),
  })
}
