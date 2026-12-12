import { useNavigate, useParams } from 'react-router'
import { useMyWorkspace } from '@/entities/workspace'
import { CreateUserForm } from '@/features/create-user'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { PageHeader } from '@/shared/ui/PageHeader'

export function CreateUserPage() {
  const { tenantId = '' } = useParams()
  const navigate = useNavigate()
  const workspace = useMyWorkspace(tenantId)
  const usersPath = `/workspaces/${tenantId}/users`
  useDocumentTitle(workspace.data ? `Nuevo usuario · ${workspace.data.display_name}` : 'Nuevo usuario')

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs items={[{ label: 'Usuarios', to: usersPath }, { label: 'Nuevo usuario' }]} />
      <PageHeader
        title="Nuevo usuario"
        description="Da acceso a una persona de tu equipo con el rol que le corresponde. Si es nueva en QuoteHub, recibirá una contraseña temporal que deberá cambiar en su primer ingreso."
      />
      <CreateUserForm tenantId={tenantId} cancelTo={usersPath} onCreated={() => void navigate(usersPath, { state: leaveWithoutGuard })} />
    </div>
  )
}
