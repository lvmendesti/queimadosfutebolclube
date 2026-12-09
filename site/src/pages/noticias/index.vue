<script setup lang="ts">
const { noticias } = useSiteConteudo()
useSeoMeta({ title: 'Notícias | Queimados FC', description: 'Notícias oficiais do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="Comunicação" title="Notícias" intro="Informação oficial do clube, reescrita a partir de conteúdos autorizados."><div v-if="noticias.length" class="qfc-grid qfc-grid--3"><article v-for="noticia in noticias" :key="noticia.slug" class="qfc-card"><p class="qfc-kicker">{{ formatarData(noticia.data) }} · {{ noticia.tema }}</p><h2>{{ noticia.titulo }}</h2><p>{{ noticia.resumo }}</p><NuxtLink :to="`/noticias/${noticia.slug}`">Ler notícia</NuxtLink></article></div><div v-else class="qfc-card"><p>As próximas notícias oficiais serão publicadas aqui.</p></div></ContentPage></template>
