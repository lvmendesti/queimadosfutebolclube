<script setup lang="ts">
const { historia } = useSiteConteudo()
const titulos = [
  {
    competencia: 'Liga de Desportos de Nova Iguaçu',
    total: 3,
    conquistas: historia.titulos.filter((item) => item.ano === 1957 || item.ano === 1987 || (item.ano === 1973 && item.titulo.includes('Divisão Especial'))),
  },
  {
    competencia: 'Copa da Baixada',
    total: 1,
    conquistas: historia.titulos.filter((item) => item.ano === 1989),
  },
  {
    competencia: 'Taça Cidade Nova Iguaçu',
    total: 1,
    conquistas: historia.titulos.filter((item) => item.ano === 1990),
  },
]
const baseEAspirantes = [
  ...historia.titulos.filter((item) => item.ano === 1950),
  ...historia.titulos.filter((item) => item.ano === 1971 || (item.ano === 1973 && item.titulo.includes('juvenil'))),
]
const vices = [
  { competencia: 'Liga de Nova Iguaçu', anos: historia.vices.filter((item) => item.competicao === 'Liga de Desportos de Nova Iguaçu') },
  { competencia: 'Taça Cidade Nova Iguaçu', anos: historia.vices.filter((item) => item.competicao === 'Taça Cidade Nova Iguaçu') },
]
useSeoMeta({ title: 'Títulos | Queimados FC', description: 'Conquistas registradas na história do Queimados Futebol Clube.' })
</script>

<template>
  <ContentPage eyebrow="O clube" title="Títulos" intro="Conquistas registradas nas fontes públicas do clube.">
    <section class="honours-group">
      <h2 class="qfc-titulo sub">Títulos</h2>
      <div class="qfc-grid qfc-grid--3">
        <article v-for="grupo in titulos" :key="grupo.competencia" class="qfc-card">
          <p class="qfc-number">{{ grupo.total }}</p>
          <h3>{{ grupo.competencia }}</h3>
          <ul>
            <li v-for="conquista in grupo.conquistas" :key="`${conquista.ano}-${conquista.titulo}`">{{ conquista.ano }}<span v-if="conquista.ano === 1973"> (Divisão Especial)</span></li>
          </ul>
        </article>
      </div>
    </section>
    <section class="honours-group">
      <h2 class="qfc-titulo sub">Categorias de base e aspirantes</h2>
      <div class="qfc-grid qfc-grid--3">
        <article v-for="item in baseEAspirantes" :key="`${item.ano}-${item.titulo}`" class="qfc-card"><p class="qfc-number">{{ item.ano }}</p><h3>{{ item.titulo }}</h3></article>
      </div>
    </section>
    <section class="honours-group">
      <h2 class="qfc-titulo sub">Vice-campeonatos</h2>
      <div class="qfc-grid qfc-grid--3">
        <article v-for="grupo in vices" :key="grupo.competencia" class="qfc-card"><h3>{{ grupo.competencia }}</h3><p>{{ grupo.anos.map((item) => item.ano).join(', ') }}</p></article>
      </div>
    </section>
  </ContentPage>
</template>

<style scoped>.sub { font-size: clamp(2rem, 6vw, 4rem); margin: 0 0 1.5rem; }.honours-group + .honours-group { margin-top: 4rem; }.qfc-card h3 { margin-top: 0; }.qfc-card ul { margin: 1rem 0 0; padding-left: 1.2rem; }</style>
