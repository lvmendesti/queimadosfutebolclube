<script setup lang="ts">
const route = useRoute()
const { noticias } = useSiteConteudo()
const noticia = noticias.find((item) => item.slug === route.params.slug)
if (!noticia) throw createError({ statusCode: 404, statusMessage: 'Notícia não encontrada' })
useSeoMeta({ title: `${noticia.titulo} | Queimados FC`, description: noticia.resumo, ogTitle: noticia.titulo, ogDescription: noticia.resumo })
</script>
<template><ContentPage v-if="noticia" eyebrow="Notícia" :title="noticia.titulo" :intro="noticia.resumo"><p class="qfc-kicker">{{ formatarData(noticia.data) }} · {{ noticia.tema }}</p><div class="article-body">{{ noticia.corpo }}</div><NuxtLink class="qfc-button" to="/noticias">Todas as notícias</NuxtLink></ContentPage></template>
<style scoped>.article-body { white-space: pre-line; max-width: 48rem; margin-bottom: 2rem; font-size: 1.1rem; }</style>
