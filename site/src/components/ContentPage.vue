<script setup lang="ts">
defineProps<{ eyebrow?: string; title: string; intro?: string; dark?: boolean }>()
</script>
<template>
  <section class="qfc-section" :class="{ 'qfc-section--dark': dark }">
    <div class="qfc-container">
      <p v-if="eyebrow" class="qfc-kicker">{{ eyebrow }}</p>
      <h1 class="qfc-titulo">{{ title }}</h1>
      <p v-if="intro" class="lead">{{ intro }}</p>
      <slot />
    </div>
  </section>
</template>
<style scoped>.lead { max-width: 48rem; font-size: 1.15rem; margin: 0 0 2rem; }</style>
