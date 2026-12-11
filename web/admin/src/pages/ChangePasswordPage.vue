<script setup lang="ts">
import { computed, ref } from 'vue'
import AuthShell from './AuthShell.vue'
import { useAuthStore } from '../stores/auth'
const auth = useAuthStore(); const atual = ref(''); const nova = ref(''); const erro = ref(''); const forca = computed(() => nova.value.length >= 16 ? 'Forte' : nova.value.length >= 12 ? 'Boa' : 'Fraca')
async function salvar() { try { await auth.trocarSenha(atual.value, nova.value) } catch { erro.value = 'Confira a senha atual e use ao menos 12 caracteres.' } }
</script>
<template><AuthShell><section class="auth-card card"><small class="eyebrow">Primeiro acesso</small><h1>Crie uma nova senha</h1><p class="muted">A senha temporária não pode continuar sendo usada.</p><form @submit.prevent="salvar"><label>Senha temporária<input v-model="atual" type="password" required /></label><label>Nova senha<input v-model="nova" type="password" minlength="12" required /></label><div class="strength" :class="forca.toLowerCase()">Força: {{ forca }}</div><button class="primary">Salvar senha</button></form><p v-if="erro" class="error">{{ erro }}</p></section></AuthShell></template>
