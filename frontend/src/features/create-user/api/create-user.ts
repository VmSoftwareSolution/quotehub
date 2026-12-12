import { useMutation, useQueryClient } from '@tanstack/react-query'
import { tenantUsersPath, userQueryKeys, type UserRole } from '@/entities/user'
import { apiRequest } from '@/shared/api'

export interface CreateUserRequest {
  document_number: string
  full_name: string
  email: string
  role: UserRole
  temporary_password: string
}

export interface CreateUserResponse {
  user_id: string
  has_existing_account: boolean
}

export function useCreateUser(tenantId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CreateUserRequest) =>
      apiRequest<CreateUserResponse>(tenantUsersPath(tenantId), { method: 'POST', body: request }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: userQueryKeys.all(tenantId) }),
  })
}
