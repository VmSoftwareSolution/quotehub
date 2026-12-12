export const maxPaymentAttachments = 5
export const maxPaymentAttachmentBytes = 5 * 1024 * 1024
export const paymentAttachmentTypes = ['image/jpeg', 'image/png', 'image/webp', 'application/pdf'] as const
export const paymentAttachmentAccept = paymentAttachmentTypes.join(',')

export function validatePaymentAttachments(files: readonly File[]): string | null {
  if (files.length === 0) {
    return 'Adjunta al menos un comprobante del pago (imagen o PDF).'
  }
  if (files.length > maxPaymentAttachments) {
    return `Puedes adjuntar máximo ${maxPaymentAttachments} archivos por abono.`
  }
  if (files.some((file) => !(paymentAttachmentTypes as readonly string[]).includes(file.type))) {
    return 'Los adjuntos deben ser imágenes JPG, PNG o WEBP, o archivos PDF.'
  }
  if (files.some((file) => file.size === 0)) {
    return 'Uno de los archivos está vacío.'
  }
  if (files.some((file) => file.size > maxPaymentAttachmentBytes)) {
    return 'Cada archivo adjunto puede pesar máximo 5 MB.'
  }
  return null
}
