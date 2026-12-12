import { useMemo } from 'react'
import { useAuth } from 'react-oidc-context'
import { decodeJwtPayload } from '@/shared/lib/jwt'

export type Role = 'super_admin' | 'admin' | 'supervisor' | 'vendedor'

const knownRoles: readonly Role[] = ['super_admin', 'admin', 'supervisor', 'vendedor']

export const roleLabels: Record<Role, string> = {
  super_admin: 'Super administrador',
  admin: 'Administrador',
  supervisor: 'Supervisor',
  vendedor: 'Vendedor',
}

export interface Session {
  name: string
  email?: string
  roles: Role[]
}

export function useSession(): Session | null {
  const { user } = useAuth()

  return useMemo(() => {
    if (!user) {
      return null
    }

    const claims = decodeJwtPayload(user.access_token)
    const roles = Array.isArray(claims.roles) ? claims.roles.filter((role): role is Role => knownRoles.includes(role as Role)) : []

    return {
      name: user.profile.name ?? user.profile.preferred_username ?? user.profile.email ?? 'Usuario',
      email: user.profile.email,
      roles,
    }
  }, [user])
}

export function hasRole(session: Session | null, role: Role): boolean {
  return session?.roles.includes(role) ?? false
}

export function isSessionEmail(session: Session | null, email: string): boolean {
  return Boolean(session?.email) && session?.email?.toLowerCase() === email.toLowerCase()
}
