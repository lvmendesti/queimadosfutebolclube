<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import AppLayout from '../components/AppLayout.vue'
import { http } from '../api/http'
import { useAuthStore } from '../stores/auth'
import escudoUrl from '../../../../site/src/public/escudo.svg'

const dados = ref<any>(); const erro = ref(''); const carregando = ref(true)
const auth = useAuthStore()
async function carregar() { carregando.value = true; try { dados.value = await http('/api/painel/resumo') } catch (e) { erro.value = e instanceof Error ? e.message : 'Falha ao carregar o painel.' } finally { carregando.value = false } }
onMounted(carregar)
</script>
<template>
  <AppLayout>
    <section class="dashboard-welcome"><img :src="escudoUrl" alt="Escudo do Queimados FC" /><div><small class="eyebrow">Visão geral</small><h2>Painel administrativo</h2><p class="muted">Resumo dos recadastramentos do Queimados Futebol Clube.</p></div></section>
    <div class="page-heading"><div><small class="eyebrow">Indicadores</small><h2>Resumo dos recadastramentos</h2></div><button class="secondary" @click="carregar">Atualizar</button></div>
    <p v-if="erro" class="error-banner">{{ erro }} <button @click="carregar">Tentar de novo</button></p>
    <div v-if="carregando" class="skeleton-grid"><div v-for="i in 5" :key="i" class="skeleton card" /></div>
    <template v-else><div class="metric-grid"><article v-for="item in dados?.porStatus ?? []" :key="item.status" class="metric card"><span>{{ item.status }}</span><strong>{{ item.total }}</strong><small>recadastramentos</small></article></div><div class="dashboard-grid"><section class="card"><div class="section-title"><h3>Últimos 30 dias</h3><span class="muted">Entradas por dia</span></div><div class="bars"><div v-for="item in dados?.porDia ?? []" :key="item.dia" class="bar" :style="{ height: Math.max(8, item.total * 18) + 'px' }" :title="item.dia + ': ' + item.total"><span>{{ item.total }}</span></div></div></section><section v-if="auth.sessao?.perfil !== 'Diretoria'" class="card"><div class="section-title"><h3>Mais recentes</h3><RouterLink to="/recadastramentos">Ver todos</RouterLink></div><ul class="recent-list"><li v-for="item in dados?.recentes ?? []" :key="item.id"><strong>{{ item.protocolo }}</strong><span>{{ item.nome }}</span><small>{{ item.status }}</small></li><li v-if="!dados?.recentes?.length" class="empty">Nenhum recadastramento ainda.</li></ul></section></div></template>
  </AppLayout>
</template>
