<script setup lang="ts">
import type { Jogo } from '../composables/useSiteConteudo'
defineProps<{ jogo: Jogo }>()
</script>
<template><article class="qfc-card game-card"><p class="qfc-kicker">{{ jogo.competicao }} · {{ jogo.status }}</p><div class="teams"><strong>{{ jogo.mandante }}</strong><span v-if="jogo.placar_mandante !== null">{{ jogo.placar_mandante }} × {{ jogo.placar_visitante }}</span><strong>{{ jogo.visitante }}</strong></div><p class="qfc-muted">{{ jogo.data }} · {{ jogo.hora }}<br>{{ jogo.local || 'Local a confirmar' }}</p></article></template>
<style scoped>.game-card { display: grid; gap: .5rem; }.teams { display: grid; grid-template-columns: 1fr auto 1fr; gap: .5rem; align-items: center; }.teams strong:last-child { text-align: right; }</style>
