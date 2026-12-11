<script setup lang="ts">
import { ref } from 'vue'
import AuthShell from './AuthShell.vue'
import { http } from '../api/http'
import { useAuthStore } from '../stores/auth'
const auth = useAuthStore(); const codigo = ref(''); const erro = ref(''); const contagem = ref(60); const reenviando = ref(false)
const timer = window.setInterval(() => { contagem.value = Math.max(0, contagem.value - 1); if (!contagem.value) window.clearInterval(timer) }, 1000)
async function verificar() { try { await auth.verificar(codigo.value) } catch { erro.value = 'Código inválido ou expirado.' } }
async function reenviar() { if (contagem.value) return; reenviando.value = true; try { await http('/api/auth/reenviar', { method: 'POST' }); contagem.value = 60 } catch (e) { erro.value = e instanceof Error ? e.message : 'Não foi possível reenviar.' } finally { reenviando.value = false } }
</script>
<template><AuthShell><section class="auth-card card"><small class="eyebrow">Segundo fator</small><h1>Confirme seu acesso</h1><p class="muted">Digite o código de 6 dígitos enviado ao seu e-mail. Ele vale por 5 minutos.</p><form @submit.prevent="verificar"><label>Código<input v-model="codigo" inputmode="numeric" maxlength="6" autocomplete="one-time-code" required /></label><button class="primary">Verificar</button></form><button class="text-button" :disabled="contagem > 0 || reenviando" @click="reenviar">{{ contagem ? 'Reenviar em ' + contagem + 's' : 'Reenviar código' }}</button><p v-if="erro" class="error">{{ erro }}</p></section></AuthShell></template>
