<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppLayout from '../components/AppLayout.vue'
import { http } from '../api/http'
import { somenteLeitura } from '../config'

const route = useRoute(); const router = useRouter()
const item = ref<any>(); const carregando = ref(true); const erro = ref(''); const erroAprovacao = ref('')
const avisoTipos = ref(''); const avisoHistorico = ref('')
const cpfRevelado = ref(false); const salvando = ref(false); const aprovando = ref(false)
const tiposTitulo = ref<any[]>([]); const tipoTituloId = ref(''); const numeroTituloAprovacao = ref('')
const novoStatus = ref(''); const observacao = ref('')
const form = reactive({ nome: '', cpf: '', email: '', telefone: '', numeroTitulo: '', categoriaTitulo: '', cep: '', logradouro: '', numero: '', complemento: '', bairro: '', cidade: '', uf: '', observacaoInterna: '' })
const statusLabel: Record<string, string> = { Recebido: 'Recebido', EmAnalise: 'Em análise', SolicitarCorrecao: 'Pendente', Aprovado: 'Aprovado', Rejeitado: 'Rejeitado', ConvertidoEmSocio: 'Convertido em sócio', Cancelado: 'Cancelado' }
const statusOptions = Object.entries(statusLabel)
const nomeNormalizado = computed(() => normalizarNome(item.value?.titular?.nome ?? ''))
const titulo = computed(() => { const principal = item.value?.titular?.titulo?.trim(); const categoria = item.value?.titular?.categoriaTitulo?.trim(); return principal && categoria ? `${principal} · ${categoria}` : principal || categoria || 'Não informado' })
const cpfExibido = computed(() => cpfRevelado.value ? formatarCpf(item.value?.titular?.cpf) : mascararCpf(item.value?.titular?.cpf))
const idade = computed(() => idadeDe(item.value?.titular?.dataNascimento))
function normalizarNome(value: string) { return value.toLocaleLowerCase('pt-BR').replace(/(^|[\s'-])([a-zà-ÿ])/g, (_, inicio, letra) => inicio + letra.toLocaleUpperCase('pt-BR')) }
function formatarData(value?: string) { if (!value) return 'Não informado'; const data = new Date(value.length === 10 ? `${value}T00:00:00` : value); return Number.isNaN(data.getTime()) ? 'Não informado' : data.toLocaleDateString('pt-BR') }
function idadeDe(value?: string) { if (!value) return ''; const nascimento = new Date(`${value.slice(0, 10)}T00:00:00`); if (Number.isNaN(nascimento.getTime())) return ''; const hoje = new Date(); let idade = hoje.getFullYear() - nascimento.getFullYear(); if (hoje < new Date(hoje.getFullYear(), nascimento.getMonth(), nascimento.getDate())) idade--; return `${idade} anos` }
function apenasDigitos(value?: string) { return (value ?? '').replace(/\D/g, '') }
function formatarCpf(value?: string) { const d = apenasDigitos(value); return d.length === 11 ? d.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4') : value || 'Não informado' }
function mascararCpf(value?: string) { const d = apenasDigitos(value); return d.length === 11 ? `***.***.***-${d.slice(-2)}` : 'Não informado' }
function formatarTelefone(value?: string) { const d = apenasDigitos(value).replace(/^55/, ''); return d.length === 11 ? `(${d.slice(0, 2)}) ${d.slice(2, 7)}-${d.slice(7)}` : value || 'Não informado' }
function formatarCep(value?: string) { const d = apenasDigitos(value); return d.length === 8 ? `${d.slice(0, 5)}-${d.slice(5)}` : value || 'Não informado' }
function copiar(value?: string) { if (value) navigator.clipboard?.writeText(value) }
function preencherForm() { const t = item.value.titular; const e = item.value.endereco; Object.assign(form, { nome: t.nome ?? '', cpf: t.cpf ?? '', email: t.email ?? '', telefone: t.telefone ?? '', numeroTitulo: t.titulo ?? '', categoriaTitulo: t.categoriaTitulo ?? '', cep: e.cep ?? '', logradouro: e.logradouro ?? '', numero: e.numero ?? '', complemento: e.complemento ?? '', bairro: e.bairro ?? '', cidade: e.cidade ?? '', uf: e.uf ?? '', observacaoInterna: item.value.observacaoInterna ?? '' }) }
async function carregar() {
  carregando.value = true; erro.value = ''; avisoTipos.value = ''; avisoHistorico.value = ''
  try {
    const dados = await http<any>(`/api/recadastramentos/${route.params.id}`)
    item.value = dados; novoStatus.value = dados.status; tipoTituloId.value = dados.aprovacaoTipoTituloId ?? ''; numeroTituloAprovacao.value = dados.aprovacaoNumeroTitulo ?? dados.titular?.titulo ?? ''; preencherForm()
    const [tipos, historico] = await Promise.allSettled([
      http<any[]>('/api/tipos-titulo'),
      http<any[]>(`/api/recadastramentos/${route.params.id}/historico`)
    ])
    if (tipos.status === 'fulfilled') tiposTitulo.value = tipos.value
    else { tiposTitulo.value = []; avisoTipos.value = 'Não foi possível carregar os tipos de título. Os dados do recadastramento continuam disponíveis.' }
    if (historico.status === 'fulfilled') item.value.historico = historico.value
    else avisoHistorico.value = 'Não foi possível carregar o histórico agora. Tente novamente mais tarde.'
  } catch (e) { erro.value = e instanceof Error ? e.message : 'Não foi possível carregar o recadastramento.' } finally { carregando.value = false }
}
async function aprovar() { erroAprovacao.value = ''; if (!tipoTituloId.value || !numeroTituloAprovacao.value.trim()) { erroAprovacao.value = 'Escolha o tipo e informe o número do título.'; return } if (!window.confirm('Confirmar aprovação e criação/renovação do associado?')) return; aprovando.value = true; try { await http(`/api/recadastramentos/${route.params.id}/aprovar`, { method: 'POST', body: JSON.stringify({ tipoTituloId: tipoTituloId.value, numeroTitulo: numeroTituloAprovacao.value.trim() }) }); await carregar() } catch (e) { erroAprovacao.value = e instanceof Error ? e.message : 'Não foi possível aprovar.' } finally { aprovando.value = false } }
async function salvarStatus() { if ((novoStatus.value === 'SolicitarCorrecao' || novoStatus.value === 'Rejeitado') && !observacao.value.trim()) { erro.value = 'Informe o motivo.'; return } if (!window.confirm('Confirmar alteração de status?')) return; await http(`/api/recadastramentos/${route.params.id}/status`, { method: 'PATCH', body: JSON.stringify({ status: novoStatus.value, observacao: observacao.value || null }) }); observacao.value = ''; await carregar() }
async function salvarDados() { if (!form.nome.trim() || !form.telefone.trim()) { erro.value = 'Nome e telefone são obrigatórios.'; return } if (!window.confirm('Salvar os dados e registrar no histórico?')) return; salvando.value = true; try { await http(`/api/recadastramentos/${route.params.id}`, { method: 'PATCH', body: JSON.stringify(form) }); await carregar() } catch (e) { erro.value = e instanceof Error ? e.message : 'Não foi possível salvar.' } finally { salvando.value = false } }
function rotuloStatus(status: string) { return statusLabel[status] ?? status }
onMounted(carregar)
</script>

<template>
  <AppLayout>
    <button class="text-button back" @click="router.push('/recadastramentos')">← Voltar</button>
    <div v-if="carregando" class="card loading-line">Carregando dados…</div>
    <p v-else-if="erro" class="error-banner">{{ erro }} <button @click="carregar">Tentar novamente</button></p>
    <template v-else>
      <div v-if="item.incompleto?.campos?.length" class="warning-banner"><strong>Cadastro incompleto</strong><span>Campos ausentes: {{ item.incompleto.campos.join(', ') }}.</span></div>
      <div v-if="avisoTipos" class="warning-banner">{{ avisoTipos }}</div>
      <div v-if="avisoHistorico" class="warning-banner">{{ avisoHistorico }}</div>
      <div v-if="item.aprovacaoEmAndamento" class="warning-banner"><strong>Aprovação em andamento</strong><span>A edição está bloqueada até a resposta da API de associados.</span></div>
      <div class="page-heading"><div><small class="eyebrow">Detalhes do recadastramento</small><h2>{{ item.protocolo }} <button class="icon-button" @click="copiar(item.protocolo)">Copiar</button></h2><p class="muted">Recebido em {{ new Date(item.recebidoEm).toLocaleString('pt-BR') }}</p></div><span class="badge" :class="'status-' + item.status">{{ rotuloStatus(item.status) }}</span></div>
      <div class="detail-grid">
        <section class="card"><h3>Dados do titular</h3><dl><dt>Nome completo</dt><dd>{{ nomeNormalizado }}</dd><dt>CPF</dt><dd>{{ cpfExibido }} <button v-if="item.titular.cpf" class="icon-button" @click="cpfRevelado = !cpfRevelado">{{ cpfRevelado ? 'Ocultar' : 'Revelar' }}</button></dd><dt>Data de nascimento</dt><dd>{{ formatarData(item.titular.dataNascimento) }} <span v-if="idade">· {{ idade }}</span></dd><dt>Título atual</dt><dd>{{ titulo }}</dd></dl></section>
        <section class="card"><h3>Contato</h3><dl><dt>E-mail</dt><dd>{{ item.titular.email || 'Não informado' }} <button v-if="item.titular.email" class="icon-button" @click="copiar(item.titular.email)">Copiar</button></dd><dt>Telefone</dt><dd>{{ formatarTelefone(item.titular.telefone) }} <button v-if="item.titular.telefone" class="icon-button" @click="copiar(item.titular.telefone)">Copiar</button></dd></dl><a v-if="item.titular.telefone" class="whatsapp" :href="'https://wa.me/55' + apenasDigitos(item.titular.telefone).replace(/^55/, '')" target="_blank" rel="noreferrer">Abrir WhatsApp</a></section>
        <section class="card"><h3>Endereço</h3><p>{{ item.endereco.logradouro || 'Não informado' }}, {{ item.endereco.numero || 's/n' }}<br>{{ item.endereco.bairro || 'Não informado' }} · {{ item.endereco.cidade || 'Não informado' }}/{{ item.endereco.uf || '--' }} · {{ formatarCep(item.endereco.cep) }}</p></section>
        <section class="card"><h3>Dependentes</h3><p v-for="dependente in item.dependentes" :key="dependente.nome">{{ normalizarNome(dependente.nome) }} · {{ dependente.parentesco }} · {{ formatarData(dependente.dataNascimento) }}</p><p v-if="!item.dependentes.length" class="muted">Nenhum dependente informado.</p></section>
        <section v-if="!somenteLeitura" class="card"><h3>Análise e aprovação</h3><label>Tipo de título<select v-model="tipoTituloId" :disabled="item.aprovacaoEmAndamento"><option value="">Selecione</option><option v-for="tipo in tiposTitulo" :key="tipo.id" :value="tipo.id">{{ tipo.nome }}</option></select></label><label>Número do título<input v-model="numeroTituloAprovacao" :disabled="item.aprovacaoEmAndamento" inputmode="numeric" /></label><button class="primary" :disabled="aprovando || item.aprovacaoEmAndamento" @click="aprovar">{{ aprovando ? 'Aprovando…' : 'Aprovar' }}</button><p v-if="erroAprovacao" class="error-banner">{{ erroAprovacao }}</p></section>
        <section v-if="!somenteLeitura" class="card"><h3>Atualizar status</h3><label>Novo status<select v-model="novoStatus" :disabled="item.aprovacaoEmAndamento"><option v-for="[valor, label] in statusOptions" :key="valor" :value="valor">{{ label }}</option></select></label><label>Comentário ou motivo<textarea v-model="observacao" rows="4" placeholder="Obrigatório para Pendente ou Rejeitado" /></label><button class="primary" :disabled="item.aprovacaoEmAndamento" @click="salvarStatus">Salvar status</button></section>
        <section v-if="!somenteLeitura" class="card"><h3>Editar dados</h3><div class="form-grid"><input v-model="form.nome" aria-label="Nome completo" placeholder="Nome completo" /><input v-model="form.cpf" aria-label="CPF" placeholder="CPF" /><input v-model="form.email" type="email" aria-label="E-mail" placeholder="E-mail" /><input v-model="form.telefone" aria-label="Telefone" placeholder="Telefone" /><input v-model="form.cep" aria-label="CEP" placeholder="CEP" /><input v-model="form.logradouro" aria-label="Logradouro" placeholder="Logradouro" /><input v-model="form.numero" aria-label="Número" placeholder="Número" /><input v-model="form.bairro" aria-label="Bairro" placeholder="Bairro" /><input v-model="form.cidade" aria-label="Cidade" placeholder="Cidade" /><input v-model="form.uf" aria-label="UF" placeholder="UF" /></div><label>Observações internas<textarea v-model="form.observacaoInterna" rows="4" /></label><button class="primary" :disabled="salvando || item.aprovacaoEmAndamento" @click="salvarDados">{{ salvando ? 'Salvando…' : 'Salvar dados' }}</button></section>
        <section class="card"><h3>Histórico</h3><ul class="history"><li v-for="registro in item.historico" :key="registro.id"><strong>{{ registro.tipo === 'Edicao' ? 'Dados atualizados' : (registro.statusAnterior ? rotuloStatus(registro.statusAnterior) : 'Criação') + ' → ' + rotuloStatus(registro.statusNovo) }}</strong><span>{{ registro.camposAlterados ? 'Campos: ' + registro.camposAlterados : registro.observacao || 'Sem comentário' }}</span><small>Por {{ registro.usuario || 'usuário não identificado' }} em {{ new Date(registro.alteradoEm).toLocaleString('pt-BR') }}</small></li></ul></section>
      </div>
    </template>
  </AppLayout>
</template>
