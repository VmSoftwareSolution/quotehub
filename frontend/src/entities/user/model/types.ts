export type UserRole = 'admin' | 'supervisor' | 'vendedor'

export const userRoles: readonly UserRole[] = ['admin', 'supervisor', 'vendedor']

export const userRoleLabels: Record<UserRole, string> = {
  admin: 'Administrador',
  supervisor: 'Supervisor',
  vendedor: 'Vendedor',
}

export const userRoleDescriptions: Record<UserRole, string> = {
  admin: 'Gestiona los usuarios y la configuración del espacio de trabajo.',
  supervisor: 'Revisa y aprueba las cotizaciones del equipo.',
  vendedor: 'Crea cotizaciones y hace seguimiento a sus clientes.',
}

export type UserSortField = 'name' | 'email' | 'role' | 'status' | 'created_at'

export interface TenantUser {
  id: string
  document_number: string
  full_name: string
  email: string
  role: UserRole
  must_change_password: boolean
  is_active: boolean
  created_at: string
}

export interface TenantUserDetail extends TenantUser {
  tenant_id: string
}
