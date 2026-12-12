import { z } from 'zod'
import { addDuplicatedRutIssues, rutsSchema, type PersonType, type TenantDetail } from '@/entities/tenant'

export function createUpdateTenantSchema(personType: PersonType) {
  return z
    .object({
      display_name: z.string().trim().min(1, 'El nombre visible es obligatorio.').max(150, 'Máximo 150 caracteres.'),
      legal_name: z.string().trim().max(200, 'Máximo 200 caracteres.'),
      ruts: rutsSchema,
      require_approval_for_pdf: z.boolean(),
    })
    .superRefine((values, ctx) => {
      addDuplicatedRutIssues(values.ruts, ctx)

      if (personType === 'juridica' && values.legal_name.trim() === '') {
        ctx.addIssue({ code: 'custom', path: ['legal_name'], message: 'La razón social es obligatoria para una persona jurídica.' })
      }
    }, { when: (payload) => typeof payload.value === 'object' && payload.value !== null })
}

type UpdateTenantSchema = ReturnType<typeof createUpdateTenantSchema>

export type UpdateTenantFormInput = z.input<UpdateTenantSchema>
export type UpdateTenantFormValues = z.output<UpdateTenantSchema>

export function toUpdateTenantForm(tenant: TenantDetail): UpdateTenantFormInput {
  return {
    display_name: tenant.display_name,
    legal_name: tenant.legal_name ?? '',
    ruts: tenant.ruts.length > 0 ? tenant.ruts.map((value) => ({ value })) : [{ value: '' }],
    require_approval_for_pdf: tenant.require_approval_for_pdf,
  }
}
