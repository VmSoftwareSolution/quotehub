export type SortOrder = 'asc' | 'desc'

export interface Sort<TField extends string> {
  sortBy: TField
  sortOrder: SortOrder
}
