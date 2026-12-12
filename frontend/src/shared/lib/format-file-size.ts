const kilobyte = 1024
const megabyte = kilobyte * 1024

export function formatFileSize(bytes: number): string {
  if (bytes >= megabyte) {
    return `${(bytes / megabyte).toLocaleString('es-CO', { maximumFractionDigits: 1 })} MB`
  }
  return `${Math.max(1, Math.round(bytes / kilobyte)).toLocaleString('es-CO')} KB`
}
