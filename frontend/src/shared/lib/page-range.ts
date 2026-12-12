export type PageRangeItem = number | 'gap'

export function pageRange(page: number, totalPages: number, siblings = 1): PageRangeItem[] {
  if (totalPages <= 5 + siblings * 2) {
    return Array.from({ length: totalPages }, (_, index) => index + 1)
  }
  const start = Math.max(2, page - siblings)
  const end = Math.min(totalPages - 1, page + siblings)
  const middle = Array.from({ length: end - start + 1 }, (_, index) => start + index)
  return [1, ...(start > 2 ? ['gap' as const] : []), ...middle, ...(end < totalPages - 1 ? ['gap' as const] : []), totalPages]
}
