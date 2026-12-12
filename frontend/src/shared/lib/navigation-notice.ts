export interface NoticeState {
  notice: string
}

export function readNotice(state: unknown): string | null {
  return typeof state === 'object' && state !== null && 'notice' in state && typeof state.notice === 'string' ? state.notice : null
}
