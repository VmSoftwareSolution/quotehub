import { useNavigate, useParams, useSearchParams } from 'react-router'
import { useMyWorkspace } from '@/entities/workspace'
import { CreateQuoteForm } from '@/features/create-quote'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { PageHeader } from '@/shared/ui/PageHeader'

export function CreateQuotePage() {
  const { tenantId = '' } = useParams()
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const workspace = useMyWorkspace(tenantId)
  const basePath = `/workspaces/${tenantId}`
  const quotesPath = `${basePath}/quotes`
  useDocumentTitle(workspace.data ? `Nueva cuenta de cobro · ${workspace.data.display_name}` : 'Nueva cuenta de cobro')

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs items={[{ label: 'Cuentas de cobro', to: quotesPath }, { label: 'Nueva cuenta de cobro' }]} />
      <PageHeader
        title="Nueva cuenta de cobro"
        description="Se crea en estado Creada. Podrás revisarla, enviarla a revisión y descargar el PDF desde su detalle."
      />
      <CreateQuoteForm
        tenantId={tenantId}
        initialClientId={searchParams.get('client_id') ?? ''}
        canConfigureBillingProfile={workspace.data?.role === 'admin'}
        paths={{
          cancel: quotesPath,
          newClient: `${basePath}/clients/new?from=new-quote`,
          newQuoteReason: `${basePath}/quote-reasons/new`,
          billingProfile: `${basePath}/billing-profile`,
        }}
        onCreated={(quoteId) => void navigate(`${quotesPath}/${quoteId}`, { state: leaveWithoutGuard })}
      />
    </div>
  )
}
