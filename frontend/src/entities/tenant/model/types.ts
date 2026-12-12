export type PersonType = 'natural' | 'juridica'

export type DocumentType = 'cc' | 'nit'

export const documentTypeByPersonType: Record<PersonType, DocumentType> = {
  natural: 'cc',
  juridica: 'nit',
}
