<script setup lang="ts">
const { clube } = useSiteConteudo()
const diretoria = confirmado(clube.diretoria) ? clube.diretoria.valor : []
useSeoMeta({ title: 'Diretoria e conselho | Queimados FC', description: 'Diretoria e conselho do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="O clube" title="Diretoria e conselho" intro="A composição atual será publicada após confirmação da secretaria."><div v-if="diretoria.length" class="qfc-grid qfc-grid--3"><article v-for="item in diretoria" :key="JSON.stringify(item)" class="qfc-card">{{ item }}</article></div><div v-else class="qfc-card"><p>Os nomes atuais ainda não foram confirmados pela diretoria.</p></div></ContentPage></template>
