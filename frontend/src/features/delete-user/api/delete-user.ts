import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantUsersPath, userQueryKeys } from '@/entities/user'
import { apiRequest } from '@/shared/api'

export interface DeleteUserResponse {
  user_id: string
}

export function useDeleteUser(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (userId: string) => apiRequest<DeleteUserResponse>(tenantUsersPath(tenantId, userId), { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: userQueryKeys.all(tenantId) }),
  })
}
