/** 格式化日期: 2026-06-22 */
export function fmtDate(d: string): string {
  if (!d) return ''
  const t = new Date(d)
  if (isNaN(t.getTime())) return d
  return `${t.getFullYear()}-${String(t.getMonth() + 1).padStart(2, '0')}-${String(t.getDate()).padStart(2, '0')}`
}

/** 格式化日期+时间: 2026-06-22 14:30 */
export function fmtDateTime(d: string): string {
  if (!d) return ''
  const t = new Date(d)
  if (isNaN(t.getTime())) return d
  return `${t.getFullYear()}-${String(t.getMonth() + 1).padStart(2, '0')}-${String(t.getDate()).padStart(2, '0')} ${String(t.getHours()).padStart(2, '0')}:${String(t.getMinutes()).padStart(2, '0')}`
}
