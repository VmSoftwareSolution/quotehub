import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantUsersPath, userQueryKeys, type UserRole } from '@/entities/user'
import { apiRequest } from '@/shared/api'

export interface UpdateUserRequest {
  document_number: string
  full_name: string
  role: UserRole
  is_active: boolean
}

export interface UpdateUserResponse {
  user_id: string
}

export function useUpdateUser(tenantId: string, userId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateUserRequest) =>
      apiRequest<UpdateUserResponse>(tenantUsersPath(tenantId, userId), { method: 'PUT', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: userQueryKeys.all(tenantId) }),
  })
}
