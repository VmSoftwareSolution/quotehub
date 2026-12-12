import { CreateTenantForm } from '@/features/create-tenant'

export function CreateTenantPage() {
  return (
    <div className="mx-auto max-w-5xl">
      <header className="mb-8">
        <p className="text-sm font-medium text-indigo-600">Administración</p>
        <h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">Nuevo espacio de trabajo</h1>
        <p className="mt-2 max-w-2xl text-sm text-slate-500">
          Registra un cliente en QuoteHub y su administrador inicial. El administrador recibirá acceso con una contraseña
          temporal.
        </p>
      </header>
      <CreateTenantForm />
    </div>
  )
}
