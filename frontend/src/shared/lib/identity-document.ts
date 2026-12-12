export const nitLength = 9

export const minCcLength = 6

export const maxCcLength = 10

export const nitLengthMessage = `El NIT debe tener exactamente ${nitLength} dígitos, sin el dígito de verificación.`

export const ccLengthMessage = `La cédula debe tener entre ${minCcLength} y ${maxCcLength} dígitos.`

export function isValidCcLength(value: string): boolean {
  return value.length >= minCcLength && value.length <= maxCcLength
}

const thousands = /\B(?=(\d{3})+(?!\d))/g

export function formatDocumentNumber(documentNumber: string, verificationDigit: number | null): string {
  const grouped = documentNumber.replace(thousands, '.')
  return verificationDigit === null ? grouped : `${grouped}-${verificationDigit}`
}
