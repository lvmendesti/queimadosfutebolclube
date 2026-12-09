# AGENTS.md — Queimados Futebol Clube

Projeto do site institucional e do sistema de sócios e gestão do Queimados Futebol Clube
(Queimados, RJ, fundado em 26/03/1922, "Dragão da Baixada", alvinegro).

## Stack (obrigatória)
- **Frontend: sempre Vue** (Vue 3 + TypeScript).
  - Site público: **Nuxt** em geração estática (`nuxt generate`).
  - Área do sócio e painel admin: **Vue 3 + Vite + Vue Router + Pinia**, dois apps separados.
- **Backend: sempre C#** — **.NET 10 (LTS)**, ASP.NET Core, Entity Framework Core.
- Banco: **PostgreSQL** (provedor Npgsql do EF Core).
- Testes: xUnit no .NET (arquitetura com NetArchTest ou ArchUnitNET); Vitest no Vue; Playwright para ponta a ponta.
- Não introduzir outras linguagens ou frameworks de backend (PHP, Node em produção etc.).

## Idioma
- Todo texto visível ao usuário, commits e documentação: português do Brasil.
- Código (classes, métodos, variáveis, tabelas): inglês ou português sem acento, consistente dentro de cada projeto. Namespaces começam com `Qfc.`.

## Estrutura do repositório
Árvore completa e regras de dependência em `docs/ESTRUTURA.md` (ela prevalece). Resumo:
- `site/` — site público em Nuxt, gerado estático. Fase 1.
- `web/admin/` e `web/socio/` — apps Vue do painel e da área do sócio. Fases 2 e 3.
- `api/` — solução .NET (`Qfc.sln`) com uma API por zona e bibliotecas de domínio.
- `packages/identidade/` — cores, fontes, escudo (CSS) usados pelo site e pelos apps Vue.
- `packages/ui-vue/` — componentes Vue compartilhados entre `web/admin` e `web/socio`.
- `content/` — dados do clube (JSON e Markdown) + `content/schemas/` (contrato dos dados).
- `infra/` — Caddy, Docker Compose, deploy e backup. `.github/workflows/` — verificações.
- `docs/`, `prompts/`, `.agents/skills/`, `.codex/agents/`.

## Hospedagem e domínio (decididos)
- Domínio principal: `queimadosfutebolclube.com.br`; `queimadosfutebolclube.com` redireciona para ele.
- **Site (fase 1):** Hostinger Premium (compartilhada), arquivos gerados pelo Nuxt em `public_html/`. E-mails do clube também ficam no Premium.
- **Sistema (fases 2 e 3):** VPS Linux (Hostinger KVM), pois hospedagem compartilhada não roda .NET. Docker Compose com Caddy (HTTPS automático), APIs .NET, apps Vue e PostgreSQL.
- Subdomínios: `socio.queimadosfutebolclube.com.br` e `admin.queimadosfutebolclube.com.br`, cada um servindo seu app Vue e sua API em `/api`.

## Segurança e LGPD (obrigatório — detalhes em `docs/SEGURANCA-LGPD.md`)
- Três zonas: site público (sem banco, sem login, sem dado pessoal), área do sócio e painel admin, com hosts, APIs e apps separados.
- Quatro bancos PostgreSQL (`qfc_conteudo`, `qfc_socios`, `qfc_financeiro`, `qfc_auditoria`), cada um com papel (role) próprio e permissão mínima; um `DbContext` por banco.
- Um domínio não acessa o `DbContext` de outro; conversa por interface de serviço.
- CPF, telefone, endereço, nascimento e documentos criptografados no banco (value converters com AES-GCM); busca por hash HMAC (índice cego).
- Nunca armazenar dados de cartão; usar tokenização do gateway.
- Autenticação com ASP.NET Core Identity e cookie HttpOnly, Secure, SameSite=Strict, antiforgery. Nada de token em localStorage.
- Painel admin com 2FA (TOTP) obrigatório, sessão curta, bloqueio por tentativas, `noindex`.
- Nada de dado pessoal em logs, URLs, QR Codes ou mensagens de erro.
- Toda mudança que toca dado pessoal ou pagamento passa pelo agente `revisor_lgpd` antes de concluir.

## Regras de conteúdo
- Nunca inventar fatos sobre o clube (títulos, datas, nomes, placares). Usar só o que está em `content/`.
- Dado marcado com `"confirmar": true` aparece no site apenas depois que a diretoria confirmar; até lá, omitir.
- Toda informação pública coletada traz a fonte (`fonte` no JSON).
- Não copiar textos de jornais ou sites de terceiros; reescrever com palavras próprias e citar a fonte.
- Não fazer scraping do Instagram. Conteúdo do Instagram entra por exportação feita pelo clube (ver skill `dados-publicos`).
- Fotos de pessoas só com autorização do clube; nunca usar foto de menor sem autorização do responsável.

## Padrões do site (`site/`)
- Visual definido em `docs/DESIGN.md`; ele prevalece em qualquer dúvida de layout.
- Nuxt com `nuxt generate` (sem servidor Node em produção), CSS próprio importando `packages/identidade`, mobile first.
- Lighthouse ≥ 90 em desempenho, acessibilidade, boas práticas e SEO (celular).
- Todo conteúdo vem de `content/`, validado por `content/schemas/`; nada de texto institucional fixo em componentes.
- Fase 1 sem formulários que enviem dados: contato e "Quero ser sócio" usam links de WhatsApp (wa.me) e e-mail.
- Comandos: `npm install`, `npm run dev`, `npm run generate` (gera `site/.output/public`), `npm run check` (lint + typecheck + validação de conteúdo).

## Padrões dos apps Vue (`web/`)
- Vue 3 + TypeScript + Vite + Vue Router + Pinia; componentes de `packages/ui-vue`, estilos de `packages/identidade`.
- `web/admin` e `web/socio` são builds separados; nenhum importa código do outro.
- Chamadas à API só pelo cliente gerado do OpenAPI da respectiva API.
- Comandos por app: `npm run dev`, `npm run build`, `npm run test`, `npm run check`.

## Padrões da API (`api/`)
- .NET 10 LTS, ASP.NET Core Minimal APIs ou Controllers (escolher um e manter), EF Core com migrações por `DbContext`.
- Perfis: administrador, tesouraria, secretaria, comunicação, sócio. Autorização por policy em todo endpoint.
- Toda alteração em dado de sócio ou financeiro gera auditoria (quem, quando, antes, depois) via interceptor do EF.
- Pagamentos pela interface `IPaymentGateway`; provedor ainda não escolhido. Valores em centavos (`long`).
- OpenAPI habilitado em desenvolvimento; desligado ou protegido em produção.
- Comandos: `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet ef migrations add <Nome> --context <Contexto>`.

## Fluxo de trabalho
1. Ler `docs/PRD.md`, `docs/ESTRUTURA.md`, `docs/DESIGN.md` (para telas) e o prompt da etapa em `prompts/`.
2. Planejar em passos curtos, implementar, rodar build e testes.
3. Atualizar `docs/DECISOES.md` quando tomar uma decisão de arquitetura.
4. Nunca commitar segredos (`.env`, `appsettings.Production.json`, chaves do gateway, senhas).
