<script setup lang="ts">
const { jogos } = useSiteConteudo()
useSeoMeta({ title: 'Jogos e resultados | Queimados FC', description: 'Calendário, jogos e resultados do Queimados Futebol Clube.' })
const eventos = jogos.jogos.map((jogo) => ({ '@context': 'https://schema.org', '@type': 'SportsEvent', name: `${jogo.mandante} x ${jogo.visitante}`, startDate: `${jogo.data}T${jogo.hora}:00-03:00`, location: { '@type': 'Place', name: jogo.local }, homeTeam: { '@type': 'SportsTeam', name: jogo.mandante }, awayTeam: { '@type': 'SportsTeam', name: jogo.visitante } }))
useHead({ script: [{ type: 'application/ld+json', innerHTML: JSON.stringify(eventos) }] })
</script>
<template><ContentPage eyebrow="Futebol" title="Jogos e resultados" intro="Calendário baseado nos registros publicados em content/jogos.json."><div class="matches"><JogoCard v-for="jogo in jogos.jogos" :key="jogo.id" :jogo="jogo" /></div></ContentPage></template>
<style scoped>.matches { display: grid; gap: 1rem; }</style>
