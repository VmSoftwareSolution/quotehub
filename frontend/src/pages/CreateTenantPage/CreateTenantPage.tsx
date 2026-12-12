import { CreateTenantForm } from '@/features/create-tenant'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { PageHeader } from '@/shared/ui/PageHeader'

export function CreateTenantPage() {
  useDocumentTitle('Nuevo espacio de trabajo')

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs items={[{ label: 'Espacios de trabajo', to: '/admin/tenants' }, { label: 'Nuevo espacio de trabajo' }]} />
      <PageHeader
        eyebrow="Administración"
        title="Nuevo espacio de trabajo"
        description="Registra un cliente en QuoteHub y su administrador inicial. El administrador recibirá acceso con una contraseña temporal."
      />
      <CreateTenantForm />
    </div>
  )
}
