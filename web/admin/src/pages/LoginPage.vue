<script setup lang="ts">
import { ref } from 'vue'
import AuthShell from './AuthShell.vue'
import { useAuthStore } from '../stores/auth'
const auth = useAuthStore(); const email = ref(''); const senha = ref(''); const erro = ref(''); const carregando = ref(false)
async function enviar() { carregando.value = true; erro.value = ''; try { await auth.login(email.value, senha.value) } catch { erro.value = 'E-mail ou senha inválidos.' } finally { carregando.value = false } }
</script>
<template><AuthShell><section class="auth-card card"><small class="eyebrow">Acesso restrito</small><h1>Painel administrativo</h1><p class="muted">Entre para acompanhar os recadastramentos do clube.</p><form @submit.prevent="enviar"><label>E-mail<input v-model="email" type="email" autocomplete="username" required /></label><label>Senha<input v-model="senha" type="password" autocomplete="current-password" required /></label><button class="primary" :disabled="carregando">{{ carregando ? 'Entrando…' : 'Continuar' }}</button></form><p v-if="erro" class="error">{{ erro }}</p></section></AuthShell></template>
