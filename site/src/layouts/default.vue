<script setup lang="ts">
const aberto = ref(false)
const { clube } = useSiteConteudo()
const links = [{ to: '/o-clube/historia', label: 'O clube' }, { to: '/futebol/jogos', label: 'Futebol' }, { to: '/noticias', label: 'Notícias' }, { to: '/socio-torcedor/recadastramento', label: 'Recadastramento', destaque: true }]
const marcador = `${useRuntimeConfig().app.baseURL}favicon.svg`
</script>

<template>
  <div class="site-shell">
    <a class="skip-link" href="#conteudo">Pular para o conteúdo</a>
    <header class="site-header">
      <div class="qfc-container header-inner">
        <NuxtLink to="/" class="brand" aria-label="QFC — página inicial do Queimados Futebol Clube">
          <span class="brand-mark"><img :src="marcador" alt="" width="44" height="50"></span>
          <span>Queimados FC</span>
        </NuxtLink>
        <button class="menu-button" type="button" :aria-expanded="aberto" aria-controls="menu-principal" @click="aberto = !aberto">
          Menu <span aria-hidden="true">{{ aberto ? '×' : '☰' }}</span>
        </button>
        <nav id="menu-principal" class="main-nav" :class="{ 'is-open': aberto }" aria-label="Navegação principal">
          <NuxtLink v-for="link in links" :key="link.to" :to="link.to" :class="{ 'nav-destaque': link.destaque }" @click="aberto = false">{{ link.label }}</NuxtLink>
          <a class="nav-social" :href="clube.redes_sociais.instagram" target="_blank" rel="noopener">Instagram <span aria-hidden="true">↗</span></a>
        </nav>
      </div>
    </header>
    <main id="conteudo"><slot /></main>
    <footer class="site-footer">
      <div class="qfc-container footer-grid">
        <div>
          <span class="footer-mark"><img :src="marcador" alt="Marcador do escudo" width="58" height="58"></span>
          <p class="footer-title">{{ clube.nome }}</p>
          <p>Desde 1922 · Dragão da Baixada</p>
        </div>
        <div>
          <p class="qfc-kicker">Navegue</p>
          <NuxtLink to="/o-clube/historia">O Clube</NuxtLink>
          <NuxtLink to="/futebol/jogos">Jogos</NuxtLink>
          <NuxtLink to="/noticias">Notícias</NuxtLink>
        </div>
        <div>
          <p class="qfc-kicker">Siga o clube</p>
          <a :href="clube.redes_sociais.instagram" target="_blank" rel="noopener">Instagram oficial <span aria-hidden="true">↗</span></a>
          <NuxtLink to="/contato">Contato</NuxtLink>
          <NuxtLink to="/privacidade">Privacidade</NuxtLink>
        </div>
      </div>
    </footer>
  </div>
</template>

<style scoped>
.site-shell { min-height: 100vh; display: flex; flex-direction: column; }
.site-header { position: sticky; top: 0; z-index: 10; background: rgba(10,10,10,.96); color: #fff; border-bottom: 1px solid rgba(255,255,255,.15); backdrop-filter: blur(14px); }
.header-inner { min-height: 72px; display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
.brand { display: inline-flex; gap: .65rem; align-items: center; text-decoration: none; font: 1.4rem var(--qfc-fonte-titulo); letter-spacing: .06em; }
.brand-mark, .footer-mark { display: inline-grid; place-items: center; border: 1px solid rgba(255,255,255,.6); background: #000; }
.brand-mark { width: 44px; height: 50px; border: 0; background: transparent; }
.brand img { width: 44px; height: 50px; object-fit: contain; }
.menu-button { min-height: 44px; padding: .5rem .75rem; border: 1px solid #fff; background: transparent; color: #fff; font-weight: 800; }
.menu-button span { margin-left: .35rem; font-size: 1.1rem; }
.main-nav { display: none; position: absolute; left: 0; right: 0; top: 72px; padding: 1rem; background: #0a0a0a; border-top: 1px solid #6b6b6b; }
.main-nav.is-open { display: grid; }
.main-nav a { padding: .8rem 0; text-decoration: none; font-weight: 700; }
.main-nav a:hover { text-decoration: underline; }
.nav-social { border-top: 1px solid #444; margin-top: .5rem; }
.site-footer { background: var(--qfc-preto); color: var(--qfc-branco); padding: 4rem 0 3rem; }
.footer-grid { display: grid; gap: 2rem; }
.footer-grid a { display: block; margin: .35rem 0; text-decoration: none; }
.footer-grid a:hover { text-decoration: underline; }
.footer-title { font: 1.6rem var(--qfc-fonte-titulo); text-transform: uppercase; margin: .5rem 0 0; }
.footer-mark { width: 58px; height: 58px; }
.footer-mark img { width: 50px; height: 50px; }
.skip-link { position: absolute; left: -10000px; top: .5rem; background: #fff; color: #000; padding: .75rem; z-index: 20; }
.skip-link:focus { left: .5rem; }
@media (min-width: 900px) {
  .menu-button { display: none; }
  .main-nav, .main-nav.is-open { position: static; display: flex; align-items: center; gap: 1.25rem; padding: 0; border: 0; background: transparent; }
  .main-nav a { padding: .5rem 0; }
  .nav-social { border: 0; margin: 0; padding-left: 1rem !important; border-left: 1px solid #555 !important; }
  .footer-grid { grid-template-columns: 2fr 1fr 1fr; }
}
.main-nav a.nav-destaque { padding: .45rem .9rem; background: #fff; color: #0a0a0a !important; border: 2px solid #fff; }
.main-nav a.nav-destaque:hover { background: transparent; color: #fff !important; }
</style>
