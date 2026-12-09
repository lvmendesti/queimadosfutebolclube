<template>
  <div class="site-shell">
    <header class="site-header"><NuxtLink to="/" class="brand">Queimados Futebol Clube</NuxtLink><nav aria-label="Navegação principal"><NuxtLink to="/o-clube/historia">O clube</NuxtLink><NuxtLink to="/futebol/jogos">Futebol</NuxtLink><NuxtLink to="/noticias">Notícias</NuxtLink><NuxtLink to="/socio-torcedor">Seja sócio</NuxtLink></nav></header>
    <main><slot /></main>
    <footer class="site-footer"><strong>Queimados Futebol Clube</strong><span>Desde 1922 · Dragão da Baixada</span><NuxtLink to="/privacidade">Privacidade</NuxtLink></footer>
  </div>
</template>

<style scoped>
.site-shell { min-height: 100vh; display: flex; flex-direction: column; }
.site-header, .site-footer { background: var(--qfc-preto); color: var(--qfc-branco); padding: 1rem; }
.site-header { display: flex; gap: 1rem; align-items: center; justify-content: space-between; flex-wrap: wrap; }
.brand { font-family: var(--qfc-fonte-titulo); text-transform: uppercase; text-decoration: none; }
nav { display: flex; gap: .75rem; flex-wrap: wrap; font-size: .9rem; }
main { flex: 1; }
.site-footer { display: flex; gap: 1rem; flex-wrap: wrap; align-items: center; }
</style>
