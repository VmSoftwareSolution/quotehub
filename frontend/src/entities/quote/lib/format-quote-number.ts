const minimumDigits = 3

export function formatQuoteNumber(number: number): string {
  return String(number).padStart(minimumDigits, '0')
}

export function quotePdfFileName(number: number): string {
  return `cuenta-de-cobro-${formatQuoteNumber(number)}.pdf`
}
