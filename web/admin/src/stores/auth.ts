import { defineStore } from 'pinia'
import router from '../router'
import { http, refreshCsrf, setCsrf } from '../api/http'

let inicializacao: Promise<void> | null = null
export type Perfil = 'Administrador' | 'Secretaria' | 'Diretoria'
export type Sessao = { id: string; nome: string; perfil: Perfil; deveTrocarSenha: boolean }
export const useAuthStore = defineStore('auth', {
  state: () => ({ sessao: null as Sessao | null, pronto: false, ultimaAtividade: Date.now() }),
  getters: { autenticado: state => !!state.sessao, administrador: state => state.sessao?.perfil === 'Administrador', podeDetalhar: state => state.sessao?.perfil === 'Administrador' || state.sessao?.perfil === 'Secretaria' },
  actions: {
    async iniciar() {
      if (this.pronto) return
      if (inicializacao) return inicializacao
      inicializacao = (async () => { await refreshCsrf(); try { this.sessao = await http<Sessao>('/api/auth/me') } catch { this.sessao = null } finally { this.pronto = true } })()
      try { await inicializacao } finally { inicializacao = null }
    },
    async login(email: string, senha: string) { const response = await http<{ requerCodigo?: boolean; sessao?: Sessao; csrfToken?: string }>('/api/auth/login', { method: 'POST', body: JSON.stringify({ email, senha }) }); if (response.requerCodigo === false && response.sessao) { setCsrf(response.csrfToken); await refreshCsrf(); this.sessao = response.sessao; await router.push(response.sessao.deveTrocarSenha ? '/trocar-senha' : '/') } else await router.push('/codigo') },
    async verificar(codigo: string) { const response = await http<{ sessao: Sessao; csrfToken?: string }>('/api/auth/verificar', { method: 'POST', body: JSON.stringify({ codigo }) }); setCsrf(response.csrfToken); await refreshCsrf(); this.sessao = response.sessao; await router.push(response.sessao.deveTrocarSenha ? '/trocar-senha' : '/') },
    async trocarSenha(senhaAtual: string, novaSenha: string) { const response = await http<{ csrfToken?: string }>('/api/auth/trocar-senha', { method: 'POST', body: JSON.stringify({ senhaAtual, novaSenha }) }); setCsrf(response.csrfToken); await refreshCsrf(); if (this.sessao) this.sessao.deveTrocarSenha = false; await router.push('/') },
    async sair() { await http('/api/auth/logout', { method: 'POST' }); this.sessao = null; await router.push('/login') },
    tocar() { this.ultimaAtividade = Date.now() }
  }
})
