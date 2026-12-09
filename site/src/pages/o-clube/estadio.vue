<script setup lang="ts">
const { clube } = useSiteConteudo()
const estadio = confirmado(clube.estadio) ? clube.estadio : null
useSeoMeta({ title: 'Estádio | Queimados FC', description: 'Estádio e como chegar ao Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="O clube" title="Estádio" intro="Informações para encontrar a casa do Queimados Futebol Clube."><div v-if="estadio" class="qfc-card"><h2>{{ estadio.nome }}</h2><p v-if="estadio.endereco">{{ estadio.endereco }}</p><p v-if="estadio.capacidade">Capacidade registrada: {{ estadio.capacidade }} pessoas.</p></div><div v-else class="qfc-card"><p>Nome, endereço e capacidade aguardam confirmação da diretoria.</p></div></ContentPage></template>
