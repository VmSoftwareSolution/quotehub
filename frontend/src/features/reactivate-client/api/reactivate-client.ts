import { useMutation, useQueryClient } from '@tanstack/react-query'
import { clientQueryKeys, tenantClientsPath, type ClientDetail } from '@/entities/client'
import { apiRequest } from '@/shared/api'

export interface ReactivateClientResponse {
  client_id: string
}

export function useReactivateClient(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (client: ClientDetail) =>
      apiRequest<ReactivateClientResponse>(tenantClientsPath(tenantId, client.id), {
        method: 'PUT',
        body: {
          name: client.name,
          document_type: client.document_type,
          document_number: client.document_number,
          verification_digit: client.verification_digit,
          address: client.address,
          city: client.city,
          contact_name: client.contact_name,
          contact_email: client.contact_email,
          contact_phone: client.contact_phone,
          is_active: true,
        },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: clientQueryKeys.all(tenantId) }),
  })
}
