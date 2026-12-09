<script setup lang="ts">
const { elenco } = useSiteConteudo()
useSeoMeta({ title: 'Elenco | Queimados FC', description: 'Elenco do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="Futebol" title="Elenco" :intro="`Temporada ${elenco.temporada}. Apenas atletas autorizados e publicados pelo clube aparecem aqui.`"><div v-if="elenco.atletas.length" class="qfc-grid qfc-grid--3"><article v-for="atleta in elenco.atletas.filter((item) => item.ativo !== false)" :key="atleta.slug" class="qfc-card"><h2>{{ atleta.nome_esportivo }}</h2><p>{{ atleta.posicao }}<span v-if="atleta.numero"> · camisa {{ atleta.numero }}</span></p></article></div><div v-else class="qfc-card"><p>O elenco oficial ainda não foi enviado pela diretoria.</p></div></ContentPage></template>
