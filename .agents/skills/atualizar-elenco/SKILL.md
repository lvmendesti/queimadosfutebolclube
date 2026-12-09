---
name: atualizar-elenco
description: Incluir, editar ou remover atletas e comissão técnica em content/elenco/elenco.json, com foto padronizada. Use para "novo jogador", "saiu do clube", "atualizar elenco".
---

# Atualizar elenco

Campos de cada atleta: `slug`, `nome_esportivo`, `nome_completo` (opcional, não exibido), `posicao`
(Goleiro, Zagueiro, Lateral, Volante, Meia, Atacante), `numero`, `foto`, `nascimento_ano` (só o ano), `ativo`.

1. Foto em `content/elenco/fotos/<slug>.webp`, fundo neutro, 600×800, ≤ 200 KB.
2. Atleta menor de 18 anos: sem foto e sem ano de nascimento até haver autorização do responsável registrada pelo clube.
3. Saída do clube: `ativo: false` (não apagar, mantém histórico).
4. Não publicar CPF, endereço, telefone ou salário.
5. Rode `npm run check && npm run generate` em `site/` e confira a página Elenco agrupada por posição.
