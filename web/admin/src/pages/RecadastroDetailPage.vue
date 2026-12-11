<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppLayout from '../components/AppLayout.vue'
import { http } from '../api/http'
import { somenteLeitura } from '../config'

const route = useRoute()
const router = useRouter()
const item = ref<any>()
const carregando = ref(true)
const erro = ref('')
const novoStatus = ref('')
const observacao = ref('')

const statusLabel: Record<string, string> = {
  Recebido: 'Recebido',
  EmAnalise: 'Em análise',
  SolicitarCorrecao: 'Correção solicitada',
  Aprovado: 'Aprovado',
  Rejeitado: 'Rejeitado',
  ConvertidoEmSocio: 'Convertido em sócio',
  Cancelado: 'Cancelado'
}

function rotuloStatus(status: string) { return statusLabel[status] ?? status }

async function carregar() {
  try {
    item.value = await http('/api/recadastramentos/' + route.params.id)
    novoStatus.value = item.value.status
  } catch (e) {
    erro.value = e instanceof Error ? e.message : 'Não foi possível carregar o recadastramento.'
  } finally { carregando.value = false }
}

async function salvar() {
  if ((novoStatus.value === 'SolicitarCorrecao' || novoStatus.value === 'Rejeitado') && !observacao.value.trim()) {
    erro.value = 'A observação é obrigatória para solicitar correção ou rejeitar o recadastramento.'
    return
  }
  if (!window.confirm('Deseja confirmar a alteração de status?')) return
  await http('/api/recadastramentos/' + route.params.id + '/status', { method: 'PATCH', body: JSON.stringify({ status: novoStatus.value, observacao: observacao.value || null }) })
  await carregar()
}

async function copiar(valor: string) { await navigator.clipboard?.writeText(valor) }
onMounted(carregar)
</script>

<template>
  <AppLayout>
    <button class="text-button back" @click="router.push('/recadastramentos')">← Voltar para recadastramentos</button>
    <div v-if="carregando" class="card loading-line">Carregando dados do recadastramento…</div>
    <p v-else-if="erro" class="error-banner">{{ erro }} <button @click="carregar">Tentar novamente</button></p>
    <template v-else>
      <div class="page-heading"><div><small class="eyebrow">Detalhes do recadastramento</small><h2>{{ item.protocolo }} <button class="icon-button" @click="copiar(item.protocolo)">Copiar protocolo</button></h2></div><span class="badge" :class="'status-' + item.status">{{ rotuloStatus(item.status) }}</span></div>
      <div class="detail-grid">
        <section class="card"><h3>Dados do titular</h3><dl><dt>Nome completo</dt><dd>{{ item.titular.nome }}</dd><dt>CPF</dt><dd>{{ item.titular.cpf }}</dd><dt>Data de nascimento</dt><dd>{{ item.titular.dataNascimento }}</dd><dt>Título</dt><dd>{{ item.titular.titulo }} · {{ item.titular.categoriaTitulo }}</dd></dl></section>
        <section class="card"><h3>Contato</h3><dl><dt>E-mail</dt><dd>{{ item.titular.email }} <button class="icon-button" @click="copiar(item.titular.email)">Copiar</button></dd><dt>Telefone</dt><dd>{{ item.titular.telefone }} <button class="icon-button" @click="copiar(item.titular.telefone)">Copiar</button></dd></dl><a class="whatsapp" :href="'https://wa.me/' + item.titular.telefone.replace(/\D/g, '')" target="_blank" rel="noreferrer">Abrir conversa no WhatsApp</a></section>
        <section class="card"><h3>Endereço</h3><p>{{ item.endereco.logradouro }}, {{ item.endereco.numero }}<br>{{ item.endereco.bairro }} · {{ item.endereco.cidade }}/{{ item.endereco.uf }} · {{ item.endereco.cep }}</p></section>
        <section class="card"><h3>Dependentes</h3><p v-for="dependente in item.dependentes" :key="dependente.nome">{{ dependente.nome }} · {{ dependente.parentesco }} · {{ dependente.dataNascimento }}</p><p v-if="!item.dependentes.length" class="muted">Nenhum dependente informado.</p></section>
        <section v-if="!somenteLeitura" class="card"><h3>Atualizar status</h3><label>Novo status<select v-model="novoStatus"><option v-for="(label, valor) in statusLabel" :key="valor" :value="valor">{{ label }}</option></select></label><label>Observação<textarea v-model="observacao" rows="4" placeholder="Obrigatória para correção ou rejeição" /></label><button class="primary" @click="salvar">Salvar alteração</button></section>
        <section class="card"><h3>Histórico de status</h3><ul class="history"><li v-for="registro in item.historico" :key="registro.id"><strong>{{ registro.statusAnterior ? rotuloStatus(registro.statusAnterior) : 'Registro inicial' }} → {{ rotuloStatus(registro.statusNovo) }}</strong><span>{{ registro.observacao || 'Sem observação' }}</span><small>Alterado por {{ registro.usuario || 'usuário não identificado' }} em {{ new Date(registro.alteradoEm).toLocaleString('pt-BR') }}</small></li><li v-if="!item.historico?.length" class="empty">Nenhuma alteração registrada.</li></ul></section>
      </div>
    </template>
  </AppLayout>
</template>
