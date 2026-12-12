<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppLayout from '../components/AppLayout.vue'
import { http, HttpError } from '../api/http'
import { useAuthStore } from '../stores/auth'
import { somenteLeitura } from '../config'

const router = useRouter()
const auth = useAuthStore()
const itens = ref<any[]>([])
const total = ref(0)
const carregando = ref(false)
const erro = ref('')
const pagina = ref(1)
const busca = ref('')
const status = ref('')
const de = ref('')
const ate = ref('')
const tamanho = 20
const statusLabel: Record<string, string> = { Recebido: 'Recebido', EmAnalise: 'Em análise', SolicitarCorrecao: 'Pendente', Aprovado: 'Aprovado', Rejeitado: 'Rejeitado', ConvertidoEmSocio: 'Convertido em sócio', Cancelado: 'Cancelado' }

async function carregar() {
  carregando.value = true
  erro.value = ''
  try {
    const q = new URLSearchParams({ pagina: String(pagina.value), tamanho: String(tamanho) })
    if (busca.value) q.set('busca', busca.value)
    if (status.value) q.set('status', status.value)
    if (de.value) q.set('de', de.value)
    if (ate.value) q.set('ate', ate.value)
    const data = await http<any>('/api/recadastramentos?' + q)
    itens.value = data.itens
    total.value = data.total
  } catch (e) { erro.value = e instanceof HttpError ? e.message : 'Falha ao carregar recadastramentos.' }
  finally { carregando.value = false }
}

function abrirDetalhe(id: string) { void router.push({ path: `/recadastramentos/${id}` }) }
function filtrar() { pagina.value = 1; void carregar() }
function anterior() { if (pagina.value > 1) { pagina.value--; void carregar() } }
function proxima() { if (pagina.value * tamanho < total.value) { pagina.value++; void carregar() } }
function exportar() { if (!somenteLeitura && window.confirm('Exportar todos os recadastramentos em CSV?')) window.location.href = '/api/recadastramentos/exportar.csv' }

onMounted(carregar)
</script>

<template>
  <AppLayout>
    <div class="page-heading"><div><small class="eyebrow">Atendimento</small><h2>Recadastramentos</h2><p class="muted">{{ total }} resultado(s) encontrado(s)</p></div><button v-if="auth.administrador && !somenteLeitura" class="secondary" @click="exportar">Exportar CSV</button></div>
    <section class="card filters"><input v-model="busca" placeholder="Nome, CPF ou protocolo" @keyup.enter="filtrar" /><select v-model="status" aria-label="Filtrar por status"><option value="">Todos os status</option><option value="Recebido">Recebido</option><option value="EmAnalise">Em análise</option><option value="SolicitarCorrecao">Pendente</option><option value="Aprovado">Aprovado</option><option value="Rejeitado">Rejeitado</option></select><label>De<input v-model="de" type="date" /></label><label>Até<input v-model="ate" type="date" /></label><button class="primary" @click="filtrar">Aplicar filtros</button></section>
    <p v-if="erro" class="error-banner">{{ erro }} <button @click="carregar">Tentar novamente</button></p>
    <section class="card table-card"><div v-if="carregando" class="loading-line">Carregando…</div><table v-else><thead><tr><th>Protocolo</th><th>Status</th><th>Recebido em</th><th>Nome</th><th>Contato</th></tr></thead><tbody><tr v-for="item in itens" :key="item.id"><td><a href="#" class="protocol-link" @click.prevent="abrirDetalhe(item.id)">{{ item.protocolo }}</a></td><td><span class="badge" :class="'status-' + item.status">{{ statusLabel[item.status] ?? item.status }}</span></td><td>{{ new Date(item.recebidoEm).toLocaleDateString('pt-BR') }}</td><td>{{ item.nome }}</td><td>{{ item.email ?? item.telefone ?? 'Não informado' }}</td></tr><tr v-if="!itens.length"><td colspan="5" class="empty">Nenhum recadastramento encontrado.</td></tr></tbody></table><div class="pagination"><button :disabled="pagina === 1" @click="anterior">Anterior</button><span>Página {{ pagina }}</span><button :disabled="pagina * tamanho >= total" @click="proxima">Próxima</button></div></section>
  </AppLayout>
</template>
