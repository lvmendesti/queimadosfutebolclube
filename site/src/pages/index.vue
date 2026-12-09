<script setup lang="ts">
useSeoMeta({ title: 'Queimados Futebol Clube', description: 'Site oficial do Queimados Futebol Clube.' })
</script>
<template><section class="hero"><div class="qfc-container"><img src="@qfc/identidade/marca/marcador-escudo.svg" alt="Marcador temporário do escudo" class="escudo"><p class="eyebrow">Desde 1922 · Dragão da Baixada</p><h1>Queimados Futebol Clube</h1><div class="actions"><NuxtLink class="button button-light" to="/socio-torcedor">Seja sócio</NuxtLink><NuxtLink class="button button-outline" to="/futebol/jogos">Próximo jogo</NuxtLink></div></div></section><section class="qfc-container intro"><h2 class="qfc-titulo">Etapa 0</h2><p>Estrutura inicial do site público. Conteúdo e páginas serão preenchidos nas próximas etapas.</p></section></template>
<style scoped>
.hero { background: var(--qfc-preto); color: var(--qfc-branco); padding: 4rem 0; text-align: center; }
.escudo { width: min(48vw, 240px); display: block; margin: 0 auto 1.5rem; }
h1 { font-family: var(--qfc-fonte-titulo); text-transform: uppercase; font-size: clamp(2.5rem, 10vw, 5rem); margin: .25rem 0 1rem; }
.eyebrow { letter-spacing: .08em; text-transform: uppercase; }
.actions { display: flex; justify-content: center; gap: .75rem; flex-wrap: wrap; }
.button { min-height: 44px; padding: .75rem 1.25rem; text-decoration: none; font-weight: 700; display: inline-flex; align-items: center; }
.button-light { background: white; color: black; }.button-outline { border: 1px solid white; }
.intro { padding-block: 3rem; }
</style>
