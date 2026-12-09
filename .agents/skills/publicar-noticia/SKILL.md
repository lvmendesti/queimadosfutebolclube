---
name: publicar-noticia
description: Criar ou publicar uma notícia do site do Queimados FC a partir de um texto, legenda do Instagram ou resultado de jogo. Use quando pedirem "nova notícia", "publicar matéria" ou "post sobre o jogo".
---

# Publicar notícia

1. Copie `content/noticias/_modelo.md` para `content/noticias/AAAA-MM-DD-slug.md` (slug curto, sem acento).
2. Preencha o cabeçalho: `titulo` (até 70 caracteres), `data`, `resumo` (até 160), `tema`, `capa`, `capa_alt`.
3. Texto: parágrafos de até 3 frases, português do Brasil, tom institucional e próximo do torcedor.
4. Se a notícia for de jogo, confira placar e adversário em `content/jogos.json` e ligue os dois (`noticia` no jogo).
5. Imagem: WebP em `site/public/imagens/noticias/` com o mesmo slug, ≤ 300 KB, `alt` descritivo.
6. Deixe `rascunho: true` até alguém do clube aprovar; só então mude para `false`.
7. Rode `npm run check && npm run generate` em `site/` e confirme que a notícia aparece na lista e na página inicial.

Não invente declarações de pessoas. Citação só se veio do clube, com nome e cargo.
