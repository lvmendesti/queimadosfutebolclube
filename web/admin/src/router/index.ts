import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import LoginPage from '../pages/LoginPage.vue'
import CodePage from '../pages/CodePage.vue'
import ChangePasswordPage from '../pages/ChangePasswordPage.vue'
import DashboardPage from '../pages/DashboardPage.vue'
import RecadastramentosPage from '../pages/RecadastramentosPage.vue'
import RecadastroDetailPage from '../pages/RecadastroDetailPage.vue'
import UsersPage from '../pages/UsersPage.vue'
import AuditPage from '../pages/AuditPage.vue'
import AccountPage from '../pages/AccountPage.vue'

const router = createRouter({ history: createWebHistory(), routes: [
  { path: '/login', component: LoginPage, meta: { publico: true } },
  { path: '/codigo', component: CodePage, meta: { publico: true } },
  { path: '/trocar-senha', component: ChangePasswordPage, meta: { publico: true } },
  { path: '/', name: 'Painel', component: DashboardPage },
  { path: '/recadastramentos', name: 'Recadastramentos', component: RecadastramentosPage },
  { path: '/recadastramentos/:id', name: 'Detalhe do recadastramento', component: RecadastroDetailPage, meta: { secretaria: true } },
  { path: '/usuarios', name: 'Usuários', component: UsersPage, meta: { administrador: true } },
  { path: '/auditoria', name: 'Auditoria', component: AuditPage, meta: { administrador: true } },
  { path: '/minha-conta', name: 'Minha conta', component: AccountPage }
] })
export function podeAcessarRota(perfil: string | undefined, meta: Record<string, unknown>) { if (meta.administrador && perfil !== 'Administrador') return false; if (meta.secretaria && perfil === 'Diretoria') return false; return true }
router.beforeEach(async to => {
  const auth = useAuthStore()
  if (to.meta.publico) return auth.autenticado && to.path === '/login' ? '/' : true
  if (!auth.pronto) await auth.iniciar()
  if (!auth.autenticado) return '/login'
  if (auth.sessao?.deveTrocarSenha && !['/trocar-senha', '/minha-conta'].includes(to.path)) return '/trocar-senha'
  if (!podeAcessarRota(auth.sessao?.perfil, to.meta)) return to.meta.administrador ? '/' : '/recadastramentos'
  return true
})
export default router
