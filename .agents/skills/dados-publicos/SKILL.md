---
name: dados-publicos
description: Coletar e organizar informações públicas do Queimados FC (história, títulos, estádio, Instagram oficial) em content/, com fonte e marcação de confirmação. Use ao montar ou revisar páginas do clube.
---

# Coletar dados públicos do clube

## Fontes permitidas
1. Instagram oficial: https://www.instagram.com/queimadosfutebolclubeoficial/
2. Sites de estatística e história (ogol.com.br, zerozero.pt, historiadofutebol.com, imprensa da Baixada).
3. Federação de Futebol do Estado do Rio de Janeiro (FERJ) para tabelas e súmulas.
4. Informações enviadas pela diretoria (sempre vencem as outras).

## Instagram — sem scraping
O Instagram bloqueia coleta automática e os termos proíbem. Use uma destas vias:
- **Exportação do clube:** no app, Configurações → Central de Contas → Suas informações e permissões → Baixar suas informações → formato JSON, só "Conteúdo". O clube entrega o .zip; coloque em `import/instagram/` (pasta no .gitignore).
- **API oficial:** se a conta for Profissional ligada a uma Página do Facebook, usar a Instagram Graph API com token do próprio clube, guardado em `.env`.

Ao processar a exportação:
- Cada post vira um rascunho em `content/noticias/` com `rascunho: true` e `fonte_instagram` preenchido.
- Converter imagens para WebP (máx. 1600 px, ≤ 300 KB) em `site/public/imagens/noticias/`.
- Reescrever a legenda como notícia curta; manter nomes e placares exatamente como no post.
- Não importar comentários nem dados de seguidores (LGPD).

## Regras para qualquer fonte
- Registrar `fonte` (URL) em cada dado novo.
- Duas fontes divergentes → registrar ambas e marcar `"confirmar": true`.
- Não copiar parágrafos; reescrever com palavras próprias.
- Não baixar escudo, fotos ou vídeos de terceiros; pedir os arquivos originais ao clube.

## Saída
Atualizar `content/clube.json`, `content/historia.json` ou criar rascunhos de notícia, e listar no fim o que ficou para a diretoria confirmar.
