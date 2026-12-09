<script setup lang="ts">
const base = useRuntimeConfig().app.baseURL
useHead({ htmlAttrs: { lang: 'pt-BR' }, link: [{ rel: 'icon', href: `${base}favicon.svg` }, { rel: 'apple-touch-icon', href: `${base}icon-192.svg` }] })
useSeoMeta({ ogSiteName: 'Queimados Futebol Clube', ogType: 'website', ogImage: `${base}favicon.svg`, twitterCard: 'summary' })
</script>
<template><NuxtLayout><NuxtPage /></NuxtLayout></template>
