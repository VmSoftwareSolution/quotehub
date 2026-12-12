import { useParams } from 'react-router'
import { BillingIssuerCard, BillingProfileSummary, useBillingProfile } from '@/entities/billing-profile'
import { useMyWorkspace } from '@/entities/workspace'
import { UpdateBillingProfileForm } from '@/features/update-billing-profile'
import { describeApiError } from '@/shared/api'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Badge } from '@/shared/ui/Badge'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'

export function BillingProfilePage() {
  const { tenantId = '' } = useParams()
  const workspace = useMyWorkspace(tenantId)
  const billingProfile = useBillingProfile(tenantId)
  const isAdmin = workspace.data?.role === 'admin'
  useDocumentTitle(workspace.data ? `Perfil de cobro · ${workspace.data.display_name}` : 'Perfil de cobro')

  return (
    <div>
      <PageHeader
        title="Perfil de cobro"
        badges={billingProfile.data && !isAdmin ? <Badge tone="slate">Solo lectura</Badge> : undefined}
        description={
          isAdmin
            ? 'Datos del beneficiario, la cuenta bancaria y las declaraciones legales que aparecen en todas las cuentas de cobro.'
            : 'Datos que aparecen en todas las cuentas de cobro. Solo el administrador del espacio de trabajo puede modificarlos.'
        }
      />

      {(billingProfile.isPending || workspace.isPending) && <BillingProfileSkeleton />}

      {billingProfile.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title="No se pudo cargar el perfil de cobro"
            description={describeApiError(billingProfile.error)}
            action={
              <Button variant="secondary" onClick={() => void billingProfile.refetch()} isLoading={billingProfile.isFetching}>
                Reintentar
              </Button>
            }
          />
        </div>
      )}

      {billingProfile.data && workspace.data && isAdmin && (
        <UpdateBillingProfileForm key={billingProfile.data.profile?.updated_at ?? 'new'} tenantId={tenantId} billingProfile={billingProfile.data} />
      )}

      {billingProfile.data && workspace.data && !isAdmin && billingProfile.data.profile && (
        <BillingProfileSummary issuer={billingProfile.data.issuer} profile={billingProfile.data.profile} />
      )}

      {billingProfile.data && workspace.data && !isAdmin && !billingProfile.data.profile && (
        <div className="space-y-6">
          <section className="grid rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
            <BillingIssuerCard issuer={billingProfile.data.issuer} />
          </section>
          <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
            <EmptyState
              icon={documentIcon}
              title="El perfil de cobro aún no está configurado"
              description="Pídele al administrador del espacio de trabajo que lo configure. Mientras tanto no se podrán crear cuentas de cobro."
            />
          </div>
        </div>
      )}
    </div>
  )
}

function BillingProfileSkeleton() {
  return (
    <div role="status" aria-label="Cargando perfil de cobro" className="space-y-4 rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
      <Skeleton className="h-20 w-full rounded-xl" />
      {Array.from({ length: 5 }, (_, index) => (
        <Skeleton key={index} className="h-10 w-full" />
      ))}
    </div>
  )
}

const documentIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M4.5 2A1.5 1.5 0 0 0 3 3.5v13A1.5 1.5 0 0 0 4.5 18h11a1.5 1.5 0 0 0 1.5-1.5V7.621a1.5 1.5 0 0 0-.44-1.06l-4.12-4.122A1.5 1.5 0 0 0 11.378 2H4.5Zm2.25 8.5a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Zm0 3a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Z" clipRule="evenodd" />
  </svg>
)

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path fillRule="evenodd" d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)
