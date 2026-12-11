<script setup lang="ts">
const frases = ['Dragão da Baixada', 'Desde 1922', 'Queimados FC', 'Orgulho da Baixada', 'Dragão da Baixada', 'Desde 1922', 'Queimados FC', 'Orgulho da Baixada']
const marcador = `${useRuntimeConfig().app.baseURL}favicon.svg`
const { clube, historia, noticias } = useSiteConteudo()
const marcosHome = historia.linha_do_tempo.filter((item) => item.ano === 1922 || item.ano === 1997 || item.ano === 2014).filter((item, index, items) => items.findIndex((candidate) => candidate.ano === item.ano) === index)
const titulosHome = historia.titulos.filter((item) => item.ano === 1957 || item.ano === 1987 || item.ano === 1989 || (item.ano === 1973 && item.titulo.includes('Divisão Especial')))
useSeoMeta({ title: 'Recadastramento de sócios | Queimados FC', description: 'Sócio do Queimados Futebol Clube: atualize seu cadastro pelo site em cerca de 5 minutos. Dados protegidos conforme a LGPD.', ogTitle: 'Queimados Futebol Clube', ogDescription: 'Desde 1922, o orgulho da Baixada.' })
useHead({ script: [{ type: 'application/ld+json', innerHTML: JSON.stringify({ '@context': 'https://schema.org', '@type': 'SportsTeam', name: clube.nome, url: clube.site, sport: 'Futebol', foundingDate: clube.fundacao.valor, address: { '@type': 'PostalAddress', addressLocality: clube.cidade, addressRegion: clube.estado, addressCountry: 'BR' }, sameAs: [clube.redes_sociais.instagram] }) }] })
</script>

<template>
  <section class="hero qfc-section--dark"><div class="qfc-container hero-inner"><div class="hero-crest"><img class="crest" src="/escudo.svg" alt="Escudo do Queimados Futebol Clube" width="210" height="245"></div><p class="qfc-kicker">Desde 1922 · {{ clube.apelidos.valor[1] }}</p><h1>Queimados<br><span>Futebol Clube</span></h1><p class="hero-intro">Sócio do Dragão, <strong>atualize seu cadastro</strong>. Leva cerca de 5 minutos.</p><div class="hero-actions"><NuxtLink class="qfc-button qfc-button--light" to="/socio-torcedor/recadastramento">Fazer recadastramento</NuxtLink><a class="qfc-button qfc-button--outline" href="#recadastramento">Como funciona</a></div><span class="hero-scroll" aria-hidden="true">Role para conhecer <b>↓</b></span></div></section>
  <div class="qfc-ticker" aria-hidden="true"><div class="qfc-ticker__trilho"><span v-for="(t, i) in [...frases, ...frases]" :key="i">{{ t }}</span></div></div>
  <section id="recadastramento" class="qfc-section recad">
    <div class="qfc-container">
      <p class="qfc-kicker">Quadro social</p>
      <div class="recad-head">
        <h2>Recadastramento de sócios</h2>
        <p class="recad-lead">O Dragão está organizando o quadro social. Com o cadastro em dia, o clube garante os seus direitos de sócio e consegue falar com você sobre assembleias, jogos e novidades.</p>
      </div>
      <ol class="recad-steps">
        <li class="qfc-card"><span class="recad-num">1</span><h3>Preencha o formulário</h3><p>Seus dados, título, endereço e dependentes. Cerca de 5 minutos, pelo celular.</p></li>
        <li class="qfc-card"><span class="recad-num">2</span><h3>Receba o protocolo</h3><p>Ao enviar, você recebe um número de protocolo. Guarde-o.</p></li>
        <li class="qfc-card"><span class="recad-num">3</span><h3>A secretaria confirma</h3><p>O clube confere as informações e entra em contato se precisar de algum ajuste.</p></li>
      </ol>
      <div class="recad-info">
        <div>
          <h3>Tenha em mãos</h3>
          <ul><li>Número do título (se souber)</li><li>CPF</li><li>Endereço com CEP</li><li>Dados dos dependentes maiores de 18 anos</li></ul>
        </div>
        <div class="recad-lgpd">
          <h3>Seus dados protegidos</h3>
          <p>As informações são guardadas com criptografia e usadas só pelo clube, conforme a LGPD. <NuxtLink to="/privacidade">Política de privacidade</NuxtLink></p>
        </div>
      </div>
      <NuxtLink class="qfc-button recad-cta" to="/socio-torcedor/recadastramento">Fazer recadastramento</NuxtLink>
    </div>
  </section>

  <section class="qfc-section qfc-section--dark"><div class="qfc-container history-home"><div><p class="qfc-kicker">Nossa história</p><p class="qfc-number">{{ idadeClube() }}</p><p>anos de história</p></div><div class="milestones"><article v-for="item in marcosHome" :key="`${item.ano}-${item.fato}`"><strong>{{ item.ano }}</strong><p>{{ item.fato }}</p></article></div><NuxtLink class="qfc-button qfc-button--outline" to="/o-clube/historia">Conheça a história</NuxtLink></div></section>
  <section class="qfc-section"><div class="qfc-container"><SectionHeading title="Notícias" link="/noticias" link-text="Todas as notícias"/><div v-if="noticias.length" class="qfc-grid qfc-grid--3"><article v-for="noticia in noticias.slice(0, 3)" :key="noticia.slug" class="qfc-card"><p class="qfc-kicker">{{ noticia.tema }} · {{ formatarData(noticia.data) }}</p><h3>{{ noticia.titulo }}</h3><p>{{ noticia.resumo }}</p><NuxtLink :to="`/noticias/${noticia.slug}`">Ler notícia</NuxtLink></article></div><p v-else class="qfc-muted">As próximas notícias oficiais serão publicadas aqui.</p></div></section>
  <section class="qfc-section qfc-section--dark"><div class="qfc-container"><SectionHeading title="Títulos" link="/o-clube/titulos" link-text="Ver conquistas"/><div class="qfc-grid qfc-grid--4"><article v-for="item in titulosHome" :key="`${item.ano}-${item.titulo}`" class="qfc-card qfc-dark-card"><p class="qfc-number">{{ item.ano }}</p><p>{{ item.titulo }}</p></article></div></div></section>
  <section class="qfc-section"><div class="qfc-container gallery-teaser"><div><p class="qfc-kicker">Galeria</p><h2>Memórias que vestem preto e branco.</h2><p class="qfc-muted">Fotos e vídeos oficiais entram aqui quando forem enviados com autorização.</p><NuxtLink class="qfc-button" to="/galeria">Ver galeria</NuxtLink></div><div class="photo-placeholder" aria-label="Espaço reservado para fotos oficiais autorizadas">QFC</div></div></section>
  <section class="qfc-section qfc-section--dark"><div class="qfc-container callout"><p class="qfc-kicker">Quadro social</p><h2>Ainda não atualizou seu cadastro?</h2><p class="qfc-muted">É rápido, é pelo celular e ajuda o clube a se organizar. Faça agora o seu recadastramento.</p><NuxtLink class="qfc-button qfc-button--light" to="/socio-torcedor/recadastramento">Fazer recadastramento</NuxtLink></div></section>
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
.recad { background: var(--qfc-gelo); border-bottom: 1px solid var(--qfc-cinza-claro); scroll-margin-top: 80px; }
.recad-head { display: grid; gap: 1rem; margin-bottom: 2rem; }
.recad-head h2 { font-size: clamp(1.7rem, 7.4vw, 3.8rem); margin: 0; letter-spacing: .02em; }
.recad-lead { max-width: 52ch; margin: 0; font-size: 1.1rem; }
.recad-steps { list-style: none; padding: 0; margin: 0 0 2rem; display: grid; gap: 1rem; }
.recad-steps li { position: relative; padding-top: 3.2rem; border-top: 4px solid var(--qfc-preto); }
.recad-steps h3 { margin: 0 0 .4rem; font-size: 1.5rem; }
.recad-steps p { margin: 0; }
.recad-num { position: absolute; top: .9rem; left: 1.35rem; font: 700 2rem/1 var(--qfc-fonte-titulo); }
.recad-info { display: grid; gap: 1.5rem; margin-bottom: 2rem; }
.recad-info h3 { font-size: 1.4rem; margin: 0 0 .6rem; }
.recad-info ul { margin: 0; padding-left: 1.2rem; }
.recad-info li { margin: .25rem 0; }
.recad-lgpd { padding: 1.2rem 1.35rem; background: var(--qfc-preto); color: #fff; }
.recad-lgpd p { margin: 0; }
.recad-lgpd a { color: #fff; }
.recad-cta { min-width: 280px; }
@media (min-width: 800px) { .recad-head { grid-template-columns: 1.15fr 1fr; gap: 3rem; align-items: end; } .recad-steps { grid-template-columns: repeat(3, 1fr); } .recad-info { grid-template-columns: 1fr 1fr; align-items: start; } }
@media (max-width: 520px) { .recad-cta { width: 100%; min-width: 0; } }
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
