// @vitest-environment jsdom
import { describe, expect, it, vi } from 'vitest'
import { podeAcessarRota } from './router'
import { http } from './api/http'
describe('guardas do painel admin', () => {
  it('impede Diretoria no detalhe e em áreas administrativas', () => {
    expect(podeAcessarRota('Diretoria', { secretaria: true })).toBe(false)
    expect(podeAcessarRota('Diretoria', { administrador: true })).toBe(false)
  })
  it('permite Secretaria no detalhe e Administrador em tudo', () => {
    expect(podeAcessarRota('Secretaria', { secretaria: true })).toBe(true)
    expect(podeAcessarRota('Administrador', { administrador: true })).toBe(true)
  })
  it('converte respostas 429 do cliente HTTP em erro de limite', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('', { status: 429 })))
    await expect(http('/api/teste')).rejects.toMatchObject({ status: 429 })
    vi.unstubAllGlobals()
  })
})
