# Etapa 1 — Reunir o conteúdo (Instagram + dados públicos)

Antes:
1. O clube baixa a exportação do Instagram @queimadosfutebolclubeoficial
   (Configurações → Central de Contas → Suas informações e permissões → Baixar suas informações → JSON, só "Conteúdo")
   e coloca o .zip em `import/instagram/`.
2. O clube coloca o escudo oficial (SVG ou PNG transparente) em `import/marca/` e, se tiver, fotos antigas em `import/historia/`.

Cole no Codex:

```
Use a skill dados-publicos.

1. Processe a exportação do Instagram em import/instagram/: crie rascunhos de notícia
   (content/noticias/) para os posts dos últimos 12 meses, converta as imagens para WebP
   e organize uma galeria por jogo/evento. Lance em content/jogos.json, com a skill
   atualizar-jogos, os resultados que aparecem nas legendas.
2. Complete content/clube.json e content/historia.json com dados públicos
   (FERJ, ogol, zerozero, historiadofutebol, imprensa da Baixada), sempre com a fonte.
   Fontes divergentes: registre as duas e marque "confirmar": true.
3. Copie o escudo de import/marca/ para site/public/marca/ (escudo.svg ou escudo.png)
   e gere favicon e ícones de app a partir dele.

Spawn o agente conteudo para reescrever as legendas como notícias curtas, enquanto você
processa imagens e dados. No fim, me dê uma lista do que a diretoria precisa confirmar.
```
