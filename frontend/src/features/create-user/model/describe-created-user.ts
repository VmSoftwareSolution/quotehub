import type { CreateUserResponse } from '../api/create-user'

export function describeCreatedUser(result: CreateUserResponse, email: string): string {
  return result.has_existing_account
    ? `${email} ya tenía cuenta en QuoteHub: ingresará con su contraseña actual y verá este espacio de trabajo en su lista.`
    : `${email} deberá cambiar la contraseña temporal en su primer ingreso. Compártela por un canal seguro.`
}
