<script setup lang="ts">
const { historia } = useSiteConteudo()
useSeoMeta({ title: 'Títulos | Queimados FC', description: 'Conquistas registradas na história do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="O clube" title="Títulos" intro="Conquistas registradas nas fontes públicas do clube."><div class="qfc-grid qfc-grid--3"><article v-for="item in historia.titulos" :key="`${item.ano}-${item.titulo}`" class="qfc-card"><p class="qfc-number">{{ item.ano }}</p><p>{{ item.titulo }}</p></article></div><h2 class="qfc-titulo sub">Vices</h2><div class="qfc-grid qfc-grid--3"><article v-for="item in historia.vices" :key="`${item.ano}-${item.competicao}`" class="qfc-card"><strong>{{ item.ano }}</strong><p>{{ item.competicao }}</p></article></div></ContentPage></template>
<style scoped>.sub { font-size: clamp(2rem, 6vw, 4rem); margin-top: 4rem; }</style>
