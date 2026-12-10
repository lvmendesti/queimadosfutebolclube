<script setup lang="ts">
const frases = ['Dragão da Baixada', 'Desde 1922', 'Queimados FC', 'Orgulho da Baixada', 'Dragão da Baixada', 'Desde 1922', 'Queimados FC', 'Orgulho da Baixada']
const marcador = `${useRuntimeConfig().app.baseURL}favicon.svg`
const { clube, historia, jogos, noticias } = useSiteConteudo()
const proximo = jogos.jogos.find((j) => j.status === 'agendado')
const ultimo = jogos.jogos.find((j) => j.status === 'encerrado')
const marcosHome = historia.linha_do_tempo.filter((item) => item.ano === 1922 || item.ano === 1997 || item.ano === 2014).filter((item, index, items) => items.findIndex((candidate) => candidate.ano === item.ano) === index)
const titulosHome = historia.titulos.filter((item) => item.ano === 1957 || item.ano === 1987 || item.ano === 1989 || (item.ano === 1973 && item.titulo.includes('Divisão Especial')))
useSeoMeta({ title: 'Queimados Futebol Clube | Site oficial', description: 'A história, o futebol e a comunidade do Queimados Futebol Clube.', ogTitle: 'Queimados Futebol Clube', ogDescription: 'Desde 1922, o orgulho da Baixada.' })
useHead({ script: [{ type: 'application/ld+json', innerHTML: JSON.stringify({ '@context': 'https://schema.org', '@type': 'SportsTeam', name: clube.nome, url: clube.site, sport: 'Futebol', foundingDate: clube.fundacao.valor, address: { '@type': 'PostalAddress', addressLocality: clube.cidade, addressRegion: clube.estado, addressCountry: 'BR' }, sameAs: [clube.redes_sociais.instagram] }) }] })
</script>

<template>
  <section class="hero qfc-section--dark"><div class="qfc-container hero-inner"><div class="hero-crest"><img class="crest" src="/escudo.svg" alt="Escudo do Queimados Futebol Clube" width="210" height="245"></div><p class="qfc-kicker">Desde 1922 · {{ clube.apelidos.valor[1] }}</p><h1>Queimados<br><span>Futebol Clube</span></h1><p class="hero-intro">Tradição, orgulho e futebol de {{ clube.regiao }}.</p><div class="hero-actions"><NuxtLink class="qfc-button qfc-button--light" to="/socio-torcedor">Seja sócio</NuxtLink><NuxtLink class="qfc-button qfc-button--outline" to="/futebol/jogos">Próximo jogo</NuxtLink></div><span class="hero-scroll" aria-hidden="true">Role para conhecer <b>↓</b></span></div></section>
  <div class="qfc-ticker" aria-hidden="true"><div class="qfc-ticker__trilho"><span v-for="(t, i) in [...frases, ...frases]" :key="i">{{ t }}</span></div></div>
  <section class="qfc-section recadastro-callout"><div class="qfc-container"><p class="qfc-kicker">Quadro social</p><div class="recadastro-callout__inner"><h2>Sócio, o Dragão precisa de você! Atualize seu cadastro.</h2><NuxtLink class="qfc-button" to="/socio-torcedor/recadastramento">Fazer recadastramento</NuxtLink></div></div></section>
  <section class="score-strip qfc-section"><div class="qfc-container qfc-grid qfc-grid--2"><article class="match-card"><div class="match-card-top"><p class="qfc-kicker">Próximo jogo</p><span class="match-status">Agendado</span></div><div v-if="proximo"><h2>{{ proximo.mandante }} <span>×</span> {{ proximo.visitante }}</h2><p>{{ proximo.data }} · {{ proximo.hora }} · {{ proximo.competicao }}</p></div><p v-else class="qfc-muted">Calendário em preparação.</p><NuxtLink to="/futebol/jogos">Ver calendário <span aria-hidden="true">↗</span></NuxtLink></article><article class="match-card result-card"><div class="match-card-top"><p class="qfc-kicker">Último resultado</p><span class="match-status">Resultado</span></div><div v-if="ultimo"><h2>{{ ultimo.placar_mandante }} <span>×</span> {{ ultimo.placar_visitante }}</h2><p>{{ ultimo.mandante }} × {{ ultimo.visitante }}</p></div><p v-else class="qfc-muted">Ainda não há resultado publicado.</p><NuxtLink to="/futebol/jogos">Todos os jogos <span aria-hidden="true">↗</span></NuxtLink></article></div></section>
  <section class="qfc-section qfc-section--dark"><div class="qfc-container history-home"><div><p class="qfc-kicker">Nossa história</p><p class="qfc-number">{{ idadeClube() }}</p><p>anos de história</p></div><div class="milestones"><article v-for="item in marcosHome" :key="`${item.ano}-${item.fato}`"><strong>{{ item.ano }}</strong><p>{{ item.fato }}</p></article></div><NuxtLink class="qfc-button qfc-button--outline" to="/o-clube/historia">Conheça a história</NuxtLink></div></section>
  <section class="qfc-section"><div class="qfc-container"><SectionHeading title="Notícias" link="/noticias" link-text="Todas as notícias"/><div v-if="noticias.length" class="qfc-grid qfc-grid--3"><article v-for="noticia in noticias.slice(0, 3)" :key="noticia.slug" class="qfc-card"><p class="qfc-kicker">{{ noticia.tema }} · {{ formatarData(noticia.data) }}</p><h3>{{ noticia.titulo }}</h3><p>{{ noticia.resumo }}</p><NuxtLink :to="`/noticias/${noticia.slug}`">Ler notícia</NuxtLink></article></div><p v-else class="qfc-muted">As próximas notícias oficiais serão publicadas aqui.</p></div></section>
  <section class="qfc-section qfc-section--dark"><div class="qfc-container"><SectionHeading title="Títulos" link="/o-clube/titulos" link-text="Ver conquistas"/><div class="qfc-grid qfc-grid--4"><article v-for="item in titulosHome" :key="`${item.ano}-${item.titulo}`" class="qfc-card qfc-dark-card"><p class="qfc-number">{{ item.ano }}</p><p>{{ item.titulo }}</p></article></div></div></section>
  <section class="qfc-section"><div class="qfc-container gallery-teaser"><div><p class="qfc-kicker">Galeria</p><h2>Memórias que vestem preto e branco.</h2><p class="qfc-muted">Fotos e vídeos oficiais entram aqui quando forem enviados com autorização.</p><NuxtLink class="qfc-button" to="/galeria">Ver galeria</NuxtLink></div><div class="photo-placeholder" aria-label="Espaço reservado para fotos oficiais autorizadas">QFC</div></div></section>
  <section class="qfc-section qfc-section--dark"><div class="qfc-container callout"><p class="qfc-kicker">Faça parte</p><h2>O clube é de quem vive o clube.</h2><p class="qfc-muted">Planos e benefícios estão em preparação com a diretoria. Fale com o clube pelos canais oficiais.</p><NuxtLink class="qfc-button qfc-button--light" to="/socio-torcedor">Quero ser sócio</NuxtLink></div></section>
  <section class="qfc-section sponsors"><div class="qfc-container"><p class="qfc-kicker">Patrocinadores</p><h2>Parceiros que apoiam o futebol.</h2><p class="qfc-muted">A relação de parceiros será publicada após confirmação.</p></div></section>
</template>

<style scoped>
.hero { min-height: 720px; display: grid; place-items: center; text-align: center; position: relative; overflow: hidden; background-color: #0a0a0a; background-image: linear-gradient(rgba(255,255,255,.035) 1px, transparent 1px), linear-gradient(90deg, rgba(255,255,255,.035) 1px, transparent 1px), radial-gradient(circle at 50% 35%, #303030 0, #0a0a0a 58%); background-size: 42px 42px, 42px 42px, auto; }
.hero::after { content: ''; position: absolute; inset: 0; pointer-events: none; background: radial-gradient(ellipse at center, transparent 25%, rgba(0,0,0,.6)); }
.hero-inner { display: grid; justify-items: center; position: relative; z-index: 1; }
.hero-crest { width: auto; height: auto; display: grid; place-items: center; margin: 0 auto 1.5rem; padding: 1.5rem 3rem; background: radial-gradient(closest-side, rgba(255,255,255,.16), transparent); }
.hero-crest .crest { width: clamp(140px, 22vw, 210px); height: auto; filter: drop-shadow(0 18px 40px rgba(0,0,0,.6)); animation: qfc-surge .9s cubic-bezier(.2,.8,.2,1) both; }
.hero h1 { font-size: clamp(3rem, 11vw, 8.5rem); line-height: .9; letter-spacing: .01em; margin: 0; }
.hero h1 span { color: transparent; -webkit-text-fill-color: transparent; -webkit-text-stroke: 2px #fff; text-shadow: none; }
.hero-intro { max-width: 34ch; margin: 1rem 0 0; color: var(--qfc-cinza-claro); }
.hero-actions { display: flex; flex-wrap: wrap; justify-content: center; gap: .75rem; margin-top: 2rem; }
.hero-scroll { margin-top: 3rem; color: var(--qfc-cinza-claro); font-size: .72rem; letter-spacing: .12em; text-transform: uppercase; }
.hero-scroll b { display: block; margin-top: .3rem; font-size: 1.3rem; }
.score-strip { border-bottom: 1px solid var(--qfc-cinza-claro); }
.match-card { padding: 1.4rem; border-top: 4px solid var(--qfc-preto); background: var(--qfc-gelo); }
.result-card { background: var(--qfc-preto); color: #fff; border-top-color: #fff; }
.match-card-top { display: flex; justify-content: space-between; align-items: start; gap: 1rem; }
.match-status { padding: .25rem .5rem; border: 1px solid currentColor; font-size: .68rem; font-weight: 800; letter-spacing: .08em; text-transform: uppercase; }
.score-strip h2 { font-size: clamp(2rem, 5vw, 4rem); margin: 1rem 0 .25rem; }
.score-strip h2 span { color: var(--qfc-cinza); }
.result-card h2 span { color: var(--qfc-cinza-claro); }
.match-card p { margin-top: 0; }
.match-card > a { display: inline-block; margin-top: 1rem; font-weight: 800; text-transform: uppercase; font-size: .78rem; }
.history-home { display: grid; gap: 2rem; }
.milestones { display: grid; gap: .75rem; }
.milestones article { border-left: 2px solid #fff; padding-left: 1rem; }
.milestones strong { font: 2rem var(--qfc-fonte-titulo); }
.milestones p { margin: 0; }
.gallery-teaser, .callout { display: grid; gap: 2rem; }
.gallery-teaser h2, .callout h2, .sponsors h2 { font-size: clamp(2.5rem, 7vw, 5rem); max-width: 12ch; }
.photo-placeholder { min-height: 280px; display: grid; place-items: center; border: 1px solid var(--qfc-cinza-claro); background: repeating-linear-gradient(135deg, #f4f4f2 0 12px, #fff 12px 24px); font: 5rem var(--qfc-fonte-titulo); }
.callout { max-width: 800px; }
.sponsors { border-top: 1px solid var(--qfc-cinza-claro); }
@keyframes qfc-surge { from { opacity: 0; transform: translateY(20px) scale(.92); } to { opacity: 1; transform: none; } }
@media (min-width: 800px) { .history-home { grid-template-columns: .8fr 1.5fr auto; align-items: center; }.gallery-teaser { grid-template-columns: 1fr 1fr; align-items: center; }.callout { grid-template-columns: 1fr 1fr; align-items: center; } }
</style>
