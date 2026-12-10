<script setup lang="ts">
const { socio, clube } = useSiteConteudo()
const instagram = clube.redes_sociais.instagram
useSeoMeta({ title: 'Seja sócio | Queimados FC', description: 'Planos e benefícios para fazer parte do Queimados Futebol Clube.' })
</script>

<template>
  <ContentPage eyebrow="Faça parte" title="Sócio-torcedor" intro="Apoie o clube, fortaleça a comunidade e viva o Queimados Futebol Clube de perto.">
    <div v-if="socio.planos.length" class="qfc-grid qfc-grid--3"><article v-for="plano in socio.planos" :key="plano.nome" class="qfc-card"><h2>{{ plano.nome }}</h2><p v-if="plano.valor">{{ plano.valor }}</p><ul><li v-for="beneficio in plano.beneficios" :key="beneficio">{{ beneficio }}</li></ul></article></div>
    <div v-else class="qfc-card"><p>Planos e benefícios aguardam confirmação da diretoria.</p></div>
    <div class="callout qfc-section--dark"><h2>Quero ser sócio</h2><p>Atualize seu cadastro ou fale com o clube pelos canais oficiais.</p><div class="callout-actions"><NuxtLink class="qfc-button qfc-button--light" to="/socio-torcedor/recadastramento">Fazer recadastramento</NuxtLink><a class="qfc-button qfc-button--outline" :href="instagram" target="_blank" rel="noopener">Falar pelo Instagram</a></div></div>
  </ContentPage>
</template>

<style scoped>
.callout { margin-top: 2rem; padding: 2rem; }
.callout h2 { margin-top: 0; }
.callout-actions { display: flex; flex-wrap: wrap; gap: .75rem; }
@media (max-width: 640px) { .callout-actions > * { width: 100%; } }
</style>
