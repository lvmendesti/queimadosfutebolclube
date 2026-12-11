<script setup lang="ts">
import { computed, ref } from 'vue'
import AppLayout from '../components/AppLayout.vue'
import { useAuthStore } from '../stores/auth'
import { somenteLeitura } from '../config'
const auth = useAuthStore(); const atual = ref(''); const nova = ref(''); const erro = ref(''); const sucesso = ref(false); const forca = computed(() => nova.value.length >= 16 ? 'Forte' : nova.value.length >= 12 ? 'Boa' : 'Fraca')
async function salvar() { try { await auth.trocarSenha(atual.value, nova.value); sucesso.value = true } catch { erro.value = 'Não foi possível trocar a senha.' } }
</script>
<template><AppLayout><div class="page-heading"><div><small class="eyebrow">Conta</small><h2>Minha conta</h2></div></div><section class="card account-card"><div class="profile-line"><span class="avatar large">{{ auth.sessao?.nome?.slice(0, 1) }}</span><div><h3>{{ auth.sessao?.nome }}</h3><p class="muted">{{ auth.sessao?.perfil }}</p></div></div><hr><h3>Trocar senha</h3><form class="form-narrow" @submit.prevent="salvar"><label>Senha atual<input v-model="atual" type="password" required /></label><label>Nova senha<input v-model="nova" type="password" minlength="12" required /></label><div class="strength" :class="forca.toLowerCase()">Força: {{ forca }} · mínimo 12 caracteres</div><button class="primary">Salvar nova senha</button></form><p v-if="sucesso" class="success">Senha alterada com sucesso.</p><p v-if="erro" class="error">{{ erro }}</p></section></AppLayout></template>
