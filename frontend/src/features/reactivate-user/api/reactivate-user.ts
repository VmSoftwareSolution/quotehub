import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantUsersPath, userQueryKeys, type TenantUserDetail } from '@/entities/user'
import { apiRequest } from '@/shared/api'

export interface ReactivateUserResponse {
  user_id: string
}

export function useReactivateUser(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (user: TenantUserDetail) =>
      apiRequest<ReactivateUserResponse>(tenantUsersPath(tenantId, user.id), {
        method: 'PUT',
        body: {
          document_number: user.document_number,
          full_name: user.full_name,
          role: user.role,
          is_active: true,
        },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: userQueryKeys.all(tenantId) }),
  })
}
