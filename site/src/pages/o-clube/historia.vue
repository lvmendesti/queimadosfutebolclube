<script setup lang="ts">
const { historia } = useSiteConteudo()
useSeoMeta({ title: 'História | Queimados FC', description: 'Linha do tempo e conquistas do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="O clube" title="História" intro="Uma trajetória construída desde 26 de março de 1922, com memória, futebol e comunidade."><div class="timeline"><article v-for="item in historia.linha_do_tempo" :key="`${item.ano}-${item.fato}`"><strong>{{ item.ano }}</strong><p>{{ item.fato }}</p></article></div><p class="qfc-muted">Os registros desta linha do tempo são públicos e devem continuar sendo revisados pela diretoria.</p></ContentPage></template>
<style scoped>.timeline { display: grid; gap: 1rem; border-left: 2px solid var(--qfc-preto); padding-left: 1.25rem; }.timeline article { position: relative; }.timeline article::before { content: ''; position: absolute; width: .65rem; height: .65rem; background: var(--qfc-preto); border-radius: 50%; left: -1.65rem; top: .55rem; }.timeline strong { font: 2.2rem var(--qfc-fonte-titulo); }</style>
