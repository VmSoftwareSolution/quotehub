export type MemberRole = 'admin' | 'supervisor' | 'vendedor'

export const memberRoleLabels: Record<MemberRole, string> = {
  admin: 'Administrador',
  supervisor: 'Supervisor',
  vendedor: 'Vendedor',
}

export interface Workspace {
  tenant_id: string
  display_name: string
  legal_name: string | null
  role: MemberRole
}
