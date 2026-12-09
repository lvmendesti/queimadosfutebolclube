# AGENTS.md — Queimados Futebol Clube

Projeto do site institucional e do sistema de sócios e gestão do Queimados Futebol Clube
(Queimados, RJ, fundado em 26/03/1922, "Dragão da Baixada", alvinegro).

## Idioma
- Todo texto visível ao usuário, commits e documentação: português do Brasil.
- Nomes de código (variáveis, funções, tabelas): inglês ou português sem acento, de forma consistente dentro de cada pasta.

## Estrutura do repositório
Árvore completa e regras de dependência em `docs/ESTRUTURA.md` (ela prevalece). Resumo:
- `packages/identidade/` — cores, fontes, componentes e escudo, usados pelo site e pelo sistema.
- `infra/` e `.github/workflows/` — publicação, backup e verificações automáticas.
- `site/` — site institucional estático (Astro). Fase 1.
- `sistema/` — sistema de sócios, cobrança e financeiro (Laravel + MySQL). Fases 2 e 3.
- `content/` — dados do clube (JSON e Markdown). Fonte única de verdade para o site.
- `docs/` — requisitos (PRD.md), decisões e roteiro.
- `prompts/` — pedidos prontos para cada etapa, na ordem.
- `.agents/skills/` — rotinas repetíveis (publicar notícia, atualizar jogos, deploy...).
- `.codex/agents/` — subagentes especializados.

## Hospedagem e domínio (decididos)
- Hostinger, plano Premium (hospedagem compartilhada, PHP + MySQL, SSH).
- Domínio principal: `queimadosfutebolclube.com.br`; `queimadosfutebolclube.com` redireciona para ele.
- Site estático publicado em `public_html/`. Área do sócio em `socio.queimadosfutebolclube.com.br`. Painel administrativo em `admin.queimadosfutebolclube.com.br`.

## Segurança e LGPD (obrigatório — detalhes em `docs/SEGURANCA-LGPD.md`)
- Três zonas: site público (sem banco, sem login, sem dado pessoal), área do sócio e painel admin, com entradas separadas.
- Quatro bancos separados (`qfc_conteudo`, `qfc_socios`, `qfc_financeiro`, `qfc_auditoria`), cada um com usuário MySQL próprio e permissão mínima. Nenhum código acessa banco de outra zona sem passar pelo serviço dela.
- CPF, telefone, endereço, nascimento e documentos criptografados no banco; busca por hash.
- Nunca armazenar dados de cartão; usar tokenização do gateway.
- Painel admin com 2FA obrigatório, sessão curta, bloqueio por tentativas, `noindex`.
- Nada de dado pessoal em logs, URLs, QR Codes ou mensagens de erro.
- Arquivos privados fora de `public_html`, servidos só por rota autenticada.
- Toda mudança que toca dado pessoal ou pagamento passa pelo agente `revisor_lgpd` antes de concluir.
- Não usar serviços que exijam servidor Node.js rodando em produção no site; o site é HTML gerado no build.

## Regras de conteúdo
- Nunca inventar fatos sobre o clube (títulos, datas, nomes, placares). Usar só o que está em `content/`.
- Dado marcado com `"confirmar": true` aparece no site apenas depois que a diretoria confirmar; até lá, omitir.
- Toda informação pública coletada traz a fonte (`fonte` no JSON).
- Não copiar textos de jornais ou sites de terceiros; reescrever com palavras próprias e citar a fonte.
- Não fazer scraping do Instagram. Conteúdo do Instagram entra por exportação feita pelo clube (ver skill `dados-publicos`).
- Fotos de pessoas só com autorização do clube; nunca usar foto de menor sem autorização do responsável.

## Padrões do site (`site/`)
- Visual definido em `docs/DESIGN.md`; ele prevalece em qualquer dúvida de layout.
- Astro, CSS próprio (sem framework pesado), mobile first, nota ≥ 90 no Lighthouse em desempenho, acessibilidade, boas práticas e SEO.
- Cores: só preto, branco e cinzas; escudo em destaque; contraste AA no mínimo.
- Páginas e conteúdo vêm de `content/`; nenhuma página com texto fixo que deveria estar em `content/`.
- Imagens em WebP, com `alt` descritivo e tamanho máximo de 300 KB.
- Comandos: `npm install`, `npm run dev`, `npm run build` (gera `site/dist/`), `npm run check`.

## Padrões do sistema (`sistema/`)
- Laravel (versão LTS atual), MySQL, Blade + Livewire ou Inertia, sem SPA pesada.
- Perfis: administrador, tesouraria, secretaria, comunicação, sócio. Cada rota protegida por política de acesso. Rotas de sócio e de admin em grupos e domínios separados.
- Conexões de banco separadas no `config/database.php` (`conteudo`, `socios`, `financeiro`, `auditoria`); cada model declara a sua.
- Toda alteração em dado de sócio ou financeiro gera registro de auditoria (quem, quando, antes, depois).
- Pagamentos por um adaptador (`PaymentGateway`) para trocar de provedor sem mexer no resto. Provedor ainda não escolhido.
- Dados pessoais seguem a LGPD: ver skill `revisao-lgpd` antes de abrir PR que toque em dados de sócio.
- Comandos: `composer install`, `php artisan migrate`, `php artisan test`.

## Fluxo de trabalho
1. Ler `docs/PRD.md`, `docs/DESIGN.md` (para o site) e o prompt da etapa em `prompts/`.
2. Planejar em passos curtos, implementar, rodar build e testes.
3. Atualizar `docs/DECISOES.md` quando tomar uma decisão de arquitetura.
4. Nunca commitar segredos (`.env`, chaves do gateway, senhas da Hostinger).
