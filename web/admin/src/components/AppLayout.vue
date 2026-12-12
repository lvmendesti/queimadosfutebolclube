<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import ToastHost from './ToastHost.vue'
import escudoUrl from '../../../../site/src/public/escudo.svg'

const auth = useAuthStore(); const route = useRoute(); const aberto = ref(false); const aviso = ref(false); const ambiente = ref(''); let timer: number | undefined
const itens = computed(() => [{ path: '/', label: 'Painel', icon: '⌂' }, { path: '/recadastramentos', label: 'Recadastramentos', icon: '✓' }, ...(auth.administrador ? [{ path: '/usuarios', label: 'Usuários', icon: '◉' }, { path: '/auditoria', label: 'Auditoria', icon: '≡' }] : [])])
function ativo(path: string) { return path === '/' ? route.path === '/' : route.path.startsWith(path) }
function perfilLabel(perfil: unknown) { const labels: Record<string, string> = { '0': 'Administrador', '1': 'Secretaria', '2': 'Diretoria', Administrador: 'Administrador', Secretaria: 'Secretaria', Diretoria: 'Diretoria' }; return labels[String(perfil)] ?? '' }
onMounted(async () => { try { const response = await fetch('/api/ambiente'); if (response.ok) ambiente.value = (await response.json()).aviso ?? '' } catch { /* API indisponível durante a inicialização */ } timer = window.setInterval(() => { aviso.value = Date.now() - auth.ultimaAtividade > 28 * 60 * 1000 }, 30000) })
onUnmounted(() => { if (timer) clearInterval(timer) })
</script>
<template><div class="admin-layout" @click="auth.tocar"><aside class="sidebar" :class="{ aberto }"><div class="brand"><img :src="escudoUrl" alt="Escudo do Queimados FC" /><div><strong>Queimados FC</strong><small>Gestão administrativa</small></div></div><nav><RouterLink v-for="item in itens" :key="item.path" :to="item.path" :class="{ ativo: ativo(item.path) }" @click="aberto = false"><span>{{ item.icon }}</span>{{ item.label }}</RouterLink></nav><button class="sidebar-account" @click="auth.sair">Sair da sessão</button></aside><div v-if="aberto" class="backdrop" @click="aberto = false" /><main class="main-area"><header class="topbar"><button class="menu-button" aria-label="Abrir menu" @click="aberto = true">☰</button><div><small class="eyebrow">Área restrita</small><h1>{{ route.name ?? 'Painel' }}</h1></div><div class="account"><RouterLink to="/minha-conta"><span class="avatar">{{ auth.sessao?.nome?.slice(0, 1) }}</span><span><strong>{{ auth.sessao?.nome }}</strong><small>{{ perfilLabel(auth.sessao?.perfil) }}</small></span></RouterLink></div></header><div v-if="ambiente" class="environment-banner" role="alert">{{ ambiente }}</div><div v-if="aviso" class="session-warning" role="status">Sua sessão expirará em breve por inatividade.</div><section class="content"><slot /></section><ToastHost /></main></div></template>
