import { useNavigate, useParams, useSearchParams } from 'react-router'
import { useMyWorkspace } from '@/entities/workspace'
import { CreateClientForm } from '@/features/create-client'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { PageHeader } from '@/shared/ui/PageHeader'

const newQuoteOrigin = 'new-quote'

export function CreateClientPage() {
  const { tenantId = '' } = useParams()
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const workspace = useMyWorkspace(tenantId)
  const clientsPath = `/workspaces/${tenantId}/clients`
  const newQuotePath = `/workspaces/${tenantId}/quotes/new`
  const comesFromNewQuote = searchParams.get('from') === newQuoteOrigin
  const backPath = comesFromNewQuote ? newQuotePath : clientsPath
  useDocumentTitle(workspace.data ? `Nuevo cliente · ${workspace.data.display_name}` : 'Nuevo cliente')

  function goAfterCreate(clientId: string) {
    const target = comesFromNewQuote ? `${newQuotePath}?client_id=${encodeURIComponent(clientId)}` : clientsPath
    void navigate(target, { state: leaveWithoutGuard })
  }

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs
        items={
          comesFromNewQuote
            ? [{ label: 'Nueva cuenta de cobro', to: newQuotePath }, { label: 'Nuevo cliente' }]
            : [{ label: 'Clientes', to: clientsPath }, { label: 'Nuevo cliente' }]
        }
      />
      <PageHeader
        title="Nuevo cliente"
        description={
          comesFromNewQuote
            ? 'Al crearlo volverás a la cuenta de cobro con este cliente ya seleccionado.'
            : 'Registra a quién le cobras: la persona o empresa que contrata y paga tus servicios. Sus datos aparecerán en cada cuenta de cobro.'
        }
      />
      <CreateClientForm tenantId={tenantId} cancelTo={backPath} onCreated={goAfterCreate} />
    </div>
  )
}
