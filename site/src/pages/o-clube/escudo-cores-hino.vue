<script setup lang="ts">
const marcador = `${useRuntimeConfig().app.baseURL}favicon.svg`
const { clube } = useSiteConteudo()
useSeoMeta({ title: 'Escudo, cores e hino | Queimados FC', description: 'Identidade visual do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="Identidade" title="Escudo, cores e hino" intro="O escudo oficial será publicado quando o clube enviar o arquivo autorizado."><div class="identity"><img :src="marcador" alt="Marcador temporário do escudo" width="240" height="240"><div><h2>Cores</h2><p>{{ clube.cores.valor.join(' e ') }}</p><p class="qfc-muted">O marcador é provisório e não representa um escudo inventado.</p></div></div><div class="qfc-card"><h2>Hino</h2><p>Conteúdo aguardando material oficial da diretoria.</p></div></ContentPage></template>
<style scoped>.identity { display: grid; gap: 2rem; align-items: center; margin-bottom: 2rem; }.identity img { background: var(--qfc-preto); padding: 1rem; }@media (min-width: 700px) { .identity { grid-template-columns: 240px 1fr; } }</style>
