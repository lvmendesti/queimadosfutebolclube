# Etapa 2 — Construir o site com o layout

Cole no Codex:

```
Leia AGENTS.md, docs/PRD.md (Fase 1) e docs/DESIGN.md. O DESIGN.md manda no visual.

Objetivo: o site institucional do Queimados Futebol Clube, alvinegro, que atraia o
torcedor, valorize o escudo e conte mais de 100 anos de história, perfeito no celular
e no computador.

Construa em Nuxt (Vue) sobre o esqueleto de site/ e packages/identidade (etapa 0), com
geração estática, usando só o conteúdo de content/ (dados com "confirmar": true
não aparecem; nada de fatos inventados; sem escudo oficial, use o marcador do DESIGN.md).

Ordem de trabalho:
1. Sistema visual: tokens de cor (preto, branco, cinzas), tipografia (títulos condensados
   + texto legível, fontes auto-hospedadas), espaçamentos, botões, cartões, selo
   "DESDE 1922". Crie uma página /guia-visual mostrando todos os componentes.
2. Página inicial na ordem do DESIGN.md: abertura com o escudo grande, faixa do próximo
   jogo e último resultado, Nossa história com contador de anos, notícias do Instagram,
   galeria de títulos, galeria de fotos, chamada Seja sócio, patrocinadores, rodapé.
3. Páginas: O Clube, História (linha do tempo), Títulos, Escudo/cores/hino, Diretoria,
   Estádio, Transparência, Elenco, Jogos e resultados, Notícias (lista e página),
   Galeria, Sócio-torcedor, Patrocínio, Contato, Privacidade, 404.
4. Visibilidade: SEO por página, Open Graph com o escudo, dados estruturados SportsTeam
   e SportsEvent, sitemap, robots, favicon e ícone para tela inicial do celular.

Divida o trabalho: spawn o agente frontend para o sistema visual e as páginas, e o
agente conteudo para os textos de O Clube, História e Sócio-torcedor. Depois, spawn o
agente qa para testar em 360, 390, 768, 1024 e 1440 px, rodar Lighthouse no celular
(meta ≥ 90 nas quatro notas), checar contraste AA, navegação por teclado e
prefers-reduced-motion. Corrija o que falhar.

Entregue: npm run check e npm run generate sem erros, capturas de tela da página inicial no celular
(390 px) e no computador (1440 px), e a lista do que ainda depende da diretoria.
```

## Depois da primeira versão
Peça ajustes curtos e específicos, um de cada vez, por exemplo:
- "Aumente o escudo na abertura no computador e coloque a textura de grão mais sutil."
- "Na linha do tempo, destaque 1922 e 2014 como marcos principais."
- "Troque a fonte de títulos por Oswald e compare as capturas."
