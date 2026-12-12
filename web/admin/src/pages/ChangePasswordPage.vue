<script setup lang="ts">
import { computed, ref } from 'vue'
import AuthShell from './AuthShell.vue'
import { useAuthStore } from '../stores/auth'

const auth = useAuthStore()
const atual = ref('')
const nova = ref('')
const erro = ref('')
const carregando = ref(false)
const forca = computed(() => nova.value.length >= 16 ? 'Forte' : nova.value.length >= 12 ? 'Boa' : 'Fraca')

async function salvar(event: SubmitEvent) {
  const form = event.currentTarget as HTMLFormElement
  const dados = new FormData(form)
  const senhaAtual = String(dados.get('senhaAtual') ?? '')
  const novaSenha = String(dados.get('novaSenha') ?? '')
  atual.value = senhaAtual
  nova.value = novaSenha
  erro.value = ''
  if (!senhaAtual || novaSenha.length < 12) {
    erro.value = 'Confira a senha atual e use ao menos 12 caracteres.'
    return
  }
  carregando.value = true
  try {
    await auth.trocarSenha(senhaAtual, novaSenha)
  } catch (exception) {
    erro.value = exception instanceof Error ? exception.message : 'Não foi possível trocar a senha.'
  } finally {
    carregando.value = false
  }
}
</script>

<template>
  <AuthShell>
    <section class="auth-card card">
      <small class="eyebrow">Primeiro acesso</small>
      <h1>Crie uma nova senha</h1>
      <p class="muted">A senha temporária não pode continuar sendo usada.</p>
      <form @submit.prevent="salvar">
        <label>Senha temporária<input v-model="atual" name="senhaAtual" type="password" autocomplete="current-password" required /></label>
        <label>Nova senha<input v-model="nova" name="novaSenha" type="password" minlength="12" autocomplete="new-password" required /></label>
        <div class="strength" :class="forca.toLowerCase()">Força: {{ forca }}</div>
        <button class="primary" type="submit" :disabled="carregando">{{ carregando ? 'Salvando…' : 'Salvar senha' }}</button>
      </form>
      <p v-if="erro" class="error">{{ erro }}</p>
    </section>
  </AuthShell>
</template>
