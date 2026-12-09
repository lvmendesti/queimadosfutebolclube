<script setup lang="ts">
const { elenco } = useSiteConteudo()
useSeoMeta({ title: 'Comissão técnica | Queimados FC', description: 'Comissão técnica do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="Futebol" title="Comissão técnica" intro="Equipe responsável pelo trabalho do futebol do clube."><div v-if="elenco.comissao_tecnica.length" class="qfc-grid qfc-grid--3"><article v-for="item in elenco.comissao_tecnica" :key="JSON.stringify(item)" class="qfc-card">{{ item }}</article></div><div v-else class="qfc-card"><p>A comissão técnica oficial ainda não foi confirmada.</p></div></ContentPage></template>
