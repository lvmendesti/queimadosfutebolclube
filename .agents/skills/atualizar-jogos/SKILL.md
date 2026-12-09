---
name: atualizar-jogos
description: Adicionar jogos ao calendário ou lançar resultados em content/jogos.json, atualizando próximo jogo e último resultado na página inicial. Use para "lançar resultado", "novo jogo", "tabela".
---

# Atualizar jogos e resultados

1. Abra `content/jogos.json`. Jogos ficam do mais recente para o mais antigo.
2. **Novo jogo:** `id` = `AAAA-MM-DD-adversario`, `status: "agendado"`, placares `null`.
3. **Resultado:** preencha `placar_mandante` e `placar_visitante`, `status: "encerrado"`.
4. Adiado ou cancelado: `status: "adiado"` ou `"cancelado"`, nunca apague o jogo.
5. Confira data, horário e local na tabela oficial da FERJ quando houver.
6. Valide o JSON (`npm run check` em `site/`) e confira no build:
   - Início mostra o próximo jogo `agendado` com data ≥ hoje;
   - e o último `encerrado`.
7. Se o pedido incluir notícia do jogo, use a skill `publicar-noticia`.
