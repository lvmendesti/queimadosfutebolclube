<script setup lang="ts">
defineProps<{ title: string; link?: string; linkText?: string }>()
</script>
<template>
  <div class="heading"><h2>{{ title }}</h2><NuxtLink v-if="link" :to="link">{{ linkText || 'Ver mais' }}</NuxtLink></div>
</template>
<style scoped>.heading { display: flex; justify-content: space-between; gap: 1rem; align-items: end; margin-bottom: 1.5rem; }.heading h2 { margin: 0; font-size: clamp(2rem, 6vw, 4rem); }.heading a { font-weight: 800; }</style>
