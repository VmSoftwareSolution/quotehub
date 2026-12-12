const objectUrlLifetimeMs = 5 * 60_000

function revokeLater(url: string) {
  setTimeout(() => URL.revokeObjectURL(url), objectUrlLifetimeMs)
}

export function saveFile(blob: Blob, fileName: string) {
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = url
  link.download = fileName
  document.body.append(link)
  link.click()
  link.remove()
  revokeLater(url)
}
