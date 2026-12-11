<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import AppLayout from '../components/AppLayout.vue'
import { http, HttpError } from '../api/http'
import { useAuthStore } from '../stores/auth'
import { somenteLeitura } from '../config'

const auth = useAuthStore()
const itens = ref<any[]>([]); const total = ref(0); const carregando = ref(false); const erro = ref(''); const pagina = ref(1); const busca = ref(''); const status = ref(''); const tamanho = 20
async function carregar() { carregando.value = true; erro.value = ''; try { const q = new URLSearchParams({ pagina: String(pagina.value), tamanho: String(tamanho) }); if (busca.value) q.set('busca', busca.value); if (status.value) q.set('status', status.value); const data = await http<any>('/api/recadastramentos?' + q); itens.value = data.itens; total.value = data.total } catch (e) { erro.value = e instanceof HttpError ? e.message : 'Falha ao carregar recadastramentos.' } finally { carregando.value = false } }
function filtrar() { pagina.value = 1; carregar() }
function anterior() { if (pagina.value > 1) { pagina.value--; carregar() } }
function proxima() { if (pagina.value * tamanho < total.value) { pagina.value++; carregar() } }
function exportar() { if (somenteLeitura) return; if (window.confirm('Exportar todos os recadastramentos em CSV?')) window.location.href = '/api/recadastramentos/exportar.csv' }
function badge(value: string) { return value.replace('EmAnalise', 'Em análise').replace('SolicitarCorrecao', 'Correção solicitada') }
onMounted(carregar)
</script>
<template><AppLayout><div class="page-heading"><div><small class="eyebrow">Atendimento</small><h2>Recadastramentos</h2><p class="muted">{{ total }} resultado(s) encontrado(s)</p></div><button v-if="auth.administrador" class="secondary" @click="exportar">Exportar CSV</button></div><section class="card filters"><input v-model="busca" placeholder="Protocolo, CPF, e-mail ou telefone" @keyup.enter="filtrar" /><select v-model="status" aria-label="Filtrar por status"><option value="">Todos os status</option><option>Recebido</option><option>EmAnalise</option><option>SolicitarCorrecao</option><option>Aprovado</option><option>Rejeitado</option><option>ConvertidoEmSocio</option><option>Cancelado</option></select><button class="primary" @click="filtrar">Aplicar filtros</button></section><p v-if="erro" class="error-banner">{{ erro }} <button @click="carregar">Tentar novamente</button></p><section class="card table-card"><div v-if="carregando" class="loading-line">Carregando…</div><table v-else><thead><tr><th>Protocolo</th><th>Status</th><th>Recebido em</th><th>Nome</th><th>Contato</th></tr></thead><tbody><tr v-for="item in itens" :key="item.id"><td><RouterLink :to="'/recadastramentos/' + item.id">{{ item.protocolo }}</RouterLink></td><td><span class="badge" :class="'status-' + item.status">{{ badge(item.status) }}</span></td><td>{{ new Date(item.recebidoEm).toLocaleDateString('pt-BR') }}</td><td>{{ item.nome }}</td><td>{{ item.email ?? item.telefone }}</td></tr><tr v-if="!itens.length"><td colspan="5" class="empty">Nenhum recadastramento encontrado.</td></tr></tbody></table><div class="pagination"><button :disabled="pagina === 1" @click="anterior">Anterior</button><span>Página {{ pagina }}</span><button :disabled="pagina * tamanho >= total" @click="proxima">Próxima</button></div></section></AppLayout></template>
