import { useQuery } from '@tanstack/react-query'
import { apiRequest } from '@/shared/api'
import type { Workspace } from '../model/types'

export const workspaceQueryKeys = {
  all: ['workspaces'] as const,
  mine: () => [...workspaceQueryKeys.all, 'mine'] as const,
}

export function useMyWorkspaces() {
  return useQuery({
    queryKey: workspaceQueryKeys.mine(),
    queryFn: ({ signal }) => apiRequest<Workspace[]>('/api/me/workspaces', { method: 'GET', signal }),
    select: (response) => response.results,
  })
}
