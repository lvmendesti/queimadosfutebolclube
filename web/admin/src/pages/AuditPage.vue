<script setup lang="ts">
import { onMounted, ref } from 'vue'
import AppLayout from '../components/AppLayout.vue'
import { http } from '../api/http'
const dados = ref<any>({ itens: [], total: 0 }); const acao = ref(''); const pagina = ref(1); const erro = ref('')
async function carregar() { try { const q = new URLSearchParams({ pagina: String(pagina.value), tamanho: '25' }); if (acao.value) q.set('acao', acao.value); dados.value = await http('/api/auditoria?' + q) } catch { erro.value = 'Não foi possível carregar a auditoria.' } }
onMounted(carregar)
</script>
<template><AppLayout><div class="page-heading"><div><small class="eyebrow">Conformidade</small><h2>Auditoria</h2><p class="muted">{{ dados.total }} evento(s)</p></div></div><section class="card filters"><input v-model="acao" placeholder="Filtrar por ação" @keyup.enter="carregar" /><button class="primary" @click="pagina = 1; carregar()">Filtrar</button></section><p v-if="erro" class="error-banner">{{ erro }}</p><section class="card table-card"><table><thead><tr><th>Quando</th><th>Ação</th><th>Usuário</th><th>Registro</th><th>IP</th></tr></thead><tbody><tr v-for="evento in dados.itens" :key="evento.id"><td>{{ new Date(evento.quando).toLocaleString('pt-BR') }}</td><td>{{ evento.acao }}</td><td>{{ evento.usuario }}</td><td>{{ evento.registroId ?? '—' }}</td><td>{{ evento.ip }}</td></tr></tbody></table><p v-if="!dados.itens.length" class="empty">Nenhum evento encontrado.</p></section></AppLayout></template>
