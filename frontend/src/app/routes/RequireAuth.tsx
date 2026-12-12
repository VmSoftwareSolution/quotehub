import { useEffect, type ReactNode } from 'react'
import { useAuth } from 'react-oidc-context'
import { useLocation } from 'react-router'
import { Button } from '@/shared/ui/Button'
import { FullPageMessage } from '@/shared/ui/FullPageMessage'
import type { SigninState } from '../providers/AuthProvider'

export function RequireAuth({ children }: { children: ReactNode }) {
  const auth = useAuth()
  const location = useLocation()
  const returnTo = `${location.pathname}${location.search}`
  const mustSignIn = !auth.isLoading && !auth.isAuthenticated && !auth.activeNavigator && !auth.error

  useEffect(() => {
    if (mustSignIn) {
      void auth.signinRedirect({ state: { returnTo } satisfies SigninState })
    }
  }, [auth, mustSignIn, returnTo])

  if (auth.error) {
    return (
      <FullPageMessage
        title="No pudimos iniciar sesión"
        description="El servidor de identidad no respondió como esperábamos. Intenta de nuevo en unos segundos."
        action={<Button onClick={() => void auth.signinRedirect({ state: { returnTo } satisfies SigninState })}>Reintentar</Button>}
      />
    )
  }

  if (!auth.isAuthenticated) {
    return <FullPageMessage title="Iniciando sesión…" isLoading />
  }

  return children
}
