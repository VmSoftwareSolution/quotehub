import type { UseFormRegisterReturn } from 'react-hook-form'
import { RadioCard } from '@/shared/ui/RadioCard'
import { userRoleDescriptions, userRoleLabels, userRoles } from '../model/types'

interface UserRoleFieldProps {
  registration: UseFormRegisterReturn
  error?: string
  disabled?: boolean
  hint?: string
}

export function UserRoleField({ registration, error, disabled, hint }: UserRoleFieldProps) {
  return (
    <fieldset className="sm:col-span-6" aria-describedby={error ? 'user-role-error' : undefined} disabled={disabled}>
      <legend className="mb-1.5 block text-sm font-medium text-slate-700">
        Rol<span className="ml-0.5 text-red-500" aria-hidden="true">*</span>
      </legend>
      <div className="grid gap-3 sm:grid-cols-3">
        {userRoles.map((role) => (
          <RadioCard key={role} {...registration} value={role} title={userRoleLabels[role]} description={userRoleDescriptions[role]} />
        ))}
      </div>
      {error && (
        <p id="user-role-error" className="mt-1.5 text-xs text-red-600">
          {error}
        </p>
      )}
      {hint && <p className="mt-1 text-xs text-slate-500">{hint}</p>}
    </fieldset>
  )
}
