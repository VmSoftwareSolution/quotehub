import { UserManager, WebStorageStateStore, type User } from 'oidc-client-ts'
import type { ReactNode } from 'react'
import { AuthProvider as OidcAuthProvider } from 'react-oidc-context'
import { registerSignIn } from '@/entities/session'
import { setAccessTokenProvider } from '@/shared/api'
import { env } from '@/shared/config/env'
import { router } from '../routes/router'

export interface SigninState {
  returnTo: string
}

const userManager = new UserManager({
  authority: env.oidcAuthority,
  client_id: env.oidcClientId,
  redirect_uri: `${window.location.origin}/`,
  post_logout_redirect_uri: `${window.location.origin}/`,
  scope: 'openid profile email',
  userStore: new WebStorageStateStore({ store: window.sessionStorage }),
})

setAccessTokenProvider(async () => (await userManager.getUser())?.access_token)

function completeSignin(user: User | undefined) {
  void registerSignIn().catch(() => undefined)
  const state = user?.state as SigninState | undefined
  void router.navigate(state?.returnTo ?? '/', { replace: true })
}

export function AuthProvider({ children }: { children: ReactNode }) {
  return (
    <OidcAuthProvider userManager={userManager} onSigninCallback={completeSignin}>
      {children}
    </OidcAuthProvider>
  )
}
