import { useNavigate, useParams } from 'react-router'
import { useMyWorkspace } from '@/entities/workspace'
import { CreateQuoteReasonForm } from '@/features/create-quote-reason'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { PageHeader } from '@/shared/ui/PageHeader'

export function CreateQuoteReasonPage() {
  const { tenantId = '' } = useParams()
  const navigate = useNavigate()
  const workspace = useMyWorkspace(tenantId)
  const quoteReasonsPath = `/workspaces/${tenantId}/quote-reasons`
  useDocumentTitle(workspace.data ? `Nuevo motivo · ${workspace.data.display_name}` : 'Nuevo motivo')

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs items={[{ label: 'Motivos de cotización', to: quoteReasonsPath }, { label: 'Nuevo motivo' }]} />
      <PageHeader
        title="Nuevo motivo de cotización"
        description="Define por qué se cotiza (repuestos, soporte, …), la abreviación de 2 letras que lo identificará en la cotización y una descripción para que todo el equipo sepa cuándo usarlo."
      />
      <CreateQuoteReasonForm
        tenantId={tenantId}
        cancelTo={quoteReasonsPath}
        onCreated={() => void navigate(quoteReasonsPath, { state: leaveWithoutGuard })}
      />
    </div>
  )
}
