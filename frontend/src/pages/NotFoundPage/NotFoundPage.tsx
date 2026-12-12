import { Link, useNavigate } from 'react-router'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Button } from '@/shared/ui/Button'

type NotFoundVariant = 'not-found' | 'forbidden'

const contentByVariant: Record<NotFoundVariant, { code: string; title: string; description: string }> = {
  'not-found': {
    code: '404',
    title: 'Página no encontrada',
    description: 'La dirección que buscas no existe o fue movida. Revisa el enlace o vuelve a una sección conocida.',
  },
  forbidden: {
    code: '403',
    title: 'Acceso restringido',
    description: 'Tu rol no tiene permiso para ver esta sección. Si crees que es un error, comunícate con el administrador.',
  },
}

interface NotFoundPageProps {
  variant?: NotFoundVariant
  description?: string
}

export function NotFoundPage({ variant = 'not-found', description }: NotFoundPageProps) {
  const navigate = useNavigate()
  const content = contentByVariant[variant]
  useDocumentTitle(content.title)

  return (
    <div className="mx-auto flex max-w-lg flex-col items-center py-16 text-center sm:py-24">
      <span className="grid size-14 place-items-center rounded-2xl bg-indigo-50 text-indigo-600" aria-hidden="true">
        {variant === 'forbidden' ? lockIcon : compassIcon}
      </span>
      <p className="mt-6 text-sm font-semibold tracking-wide text-indigo-600">{content.code}</p>
      <h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">{content.title}</h1>
      <p className="mt-3 text-sm text-slate-500">{description ?? content.description}</p>
      <div className="mt-8 flex flex-wrap justify-center gap-3">
        <Button variant="secondary" onClick={() => void navigate(-1)}>
          Volver atrás
        </Button>
        <Link
          to="/"
          className="inline-flex h-10 items-center rounded-lg bg-indigo-600 px-4 text-sm font-medium text-white shadow-sm transition-colors hover:bg-indigo-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
        >
          Ir al inicio
        </Link>
      </div>
    </div>
  )
}

const compassIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-7">
    <path fillRule="evenodd" d="M18 10a8 8 0 1 1-16 0 8 8 0 0 1 16 0Zm-4.5-4.5-5.25 2.75L5.5 13.5l5.25-2.75L13.5 5.5ZM10 11a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)

const lockIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-7">
    <path fillRule="evenodd" d="M10 1a4.5 4.5 0 0 0-4.5 4.5V9H5a2 2 0 0 0-2 2v6a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-6a2 2 0 0 0-2-2h-.5V5.5A4.5 4.5 0 0 0 10 1Zm3 8V5.5a3 3 0 1 0-6 0V9h6Z" clipRule="evenodd" />
  </svg>
)
