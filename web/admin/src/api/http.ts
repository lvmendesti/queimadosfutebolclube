import router from '../router'
import { somenteLeitura } from '../config'

let csrf = ''
export class HttpError extends Error { constructor(public status: number, message: string) { super(message) } }
export async function refreshCsrf() { const response = await fetch('/api/auth/csrf', { credentials: 'include' }); if (!response.ok) throw new HttpError(response.status, 'Não foi possível iniciar a sessão.'); csrf = (await response.json()).token }
export async function http<T>(path: string, init: RequestInit = {}): Promise<T> {
  const method = (init.method ?? 'GET').toUpperCase(); const mutante = ['POST', 'PATCH', 'PUT', 'DELETE'].includes(method); const authPermitida = path.startsWith('/api/auth/') && !path.includes('/trocar-senha')
  if (somenteLeitura && mutante && !authPermitida) throw new HttpError(405, 'Modo local somente leitura: alteração bloqueada.')
  if (mutante && !csrf) await refreshCsrf()
  const headers = new Headers(init.headers); headers.set('Content-Type', 'application/json'); if (mutante) headers.set('X-CSRF-TOKEN', csrf)
  const response = await fetch(path, { ...init, headers, credentials: 'include' })
  if (response.status === 401) {
    const rotaAtual = router.currentRoute.value.path
    const consultaDeSessao = path === '/api/auth/me'
    const rotaPublica = ['/login', '/codigo', '/trocar-senha'].includes(rotaAtual)
    if (!consultaDeSessao && !rotaPublica) await router.push('/login')
    throw new HttpError(401, consultaDeSessao ? 'Não autenticado.' : 'Sua sessão expirou.')
  }
  if (response.status === 403) throw new HttpError(403, 'Você não tem permissão para esta ação.')
  if (response.status === 429) throw new HttpError(429, 'Aguarde antes de tentar novamente.')
  if (!response.ok) { let mensagem = 'Não foi possível concluir a operação.'; try { const body = await response.json(); if (body?.mensagem) mensagem = body.mensagem } catch { /* sem corpo */ } throw new HttpError(response.status, mensagem) }
  if (response.status === 204) return undefined as T
  return await response.json() as T
}
export function setCsrf(token?: string) { if (token) csrf = token }
