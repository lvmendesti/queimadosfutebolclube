# Estrutura do código

Um repositório só (monorepo) com duas aplicações independentes, uma identidade visual
compartilhada e as zonas de segurança refletidas nas pastas.

```
queimados-fc/
├── AGENTS.md                      regras gerais (Codex lê sempre)
├── README.md
├── docs/                          PRD, DESIGN, SEGURANCA-LGPD, ESTRUTURA, DECISOES
├── prompts/                       pedidos ao Codex, em ordem
├── content/                       FASE 1: fonte dos dados do site (JSON e Markdown)
│
├── packages/
│   └── identidade/                usado pelo site E pelo sistema
│       ├── tokens.css             cores, fontes, espaçamentos (preto, branco, cinzas)
│       ├── componentes.css        botões, cartões, selos, formulários
│       ├── fontes/                fontes auto-hospedadas
│       └── marca/                 escudo.svg, favicon, ícones de app
│
├── site/                          ZONA PÚBLICA — Astro, gera HTML estático
│   ├── AGENTS.md                  regras locais do site
│   ├── astro.config.mjs
│   ├── public/                    robots.txt, imagens otimizadas
│   └── src/
│       ├── layouts/Base.astro     cabeçalho, rodapé, SEO, Open Graph
│       ├── components/            Escudo, Cabecalho, Rodape, ProximoJogo, Placar,
│       │                          CartaoNoticia, LinhaDoTempo, Trofeu, ChamadaSocio, Galeria
│       ├── content.config.ts      esquemas que leem ../content (fase 1) ou JSON publicado (fase 3)
│       ├── lib/                   funções (datas, anos de história, SEO)
│       └── pages/
│           ├── index.astro
│           ├── o-clube/           historia, titulos, escudo-cores-hino, diretoria, estadio, transparencia
│           ├── futebol/           elenco, comissao-tecnica, base, jogos, tabela
│           ├── noticias/          index, [slug]
│           ├── galeria.astro, socio-torcedor.astro, patrocinio.astro, contato.astro
│           ├── privacidade.astro, guia-visual.astro, 404.astro
│
├── sistema/                       ZONAS SÓCIO E ADMIN — Laravel + MySQL
│   ├── AGENTS.md                  regras locais do sistema
│   ├── app/
│   │   ├── Dominio/               regras de negócio, uma pasta por banco
│   │   │   ├── Conteudo/          Models, Services, Policies  → conexão "conteudo"
│   │   │   ├── Socios/            Models, Services, Policies  → conexão "socios"
│   │   │   ├── Financeiro/        Models, Services, Policies  → conexão "financeiro"
│   │   │   └── Auditoria/         Registro append-only        → conexão "auditoria"
│   │   ├── Http/
│   │   │   ├── Admin/             controllers do painel (admin.)
│   │   │   ├── Socio/             controllers da área do sócio (socio.)
│   │   │   ├── Api/               só: receber formulários do site e publicar conteúdo
│   │   │   └── Middleware/        2FA, perfis, cabeçalhos de segurança, limite de tentativas
│   │   ├── Pagamentos/
│   │   │   ├── PaymentGateway.php interface
│   │   │   └── Gateways/          implementação do provedor escolhido
│   │   └── Publicacao/            gera o JSON público do conteúdo e dispara o build do site (fase 3)
│   ├── config/database.php        4 conexões: conteudo, socios, financeiro, auditoria
│   ├── database/
│   │   ├── migrations/conteudo/
│   │   ├── migrations/socios/
│   │   ├── migrations/financeiro/
│   │   ├── migrations/auditoria/
│   │   └── seeders/               só dados fictícios
│   ├── routes/
│   │   ├── admin.php              Route::domain('admin.…')
│   │   ├── socio.php              Route::domain('socio.…')
│   │   └── api.php
│   ├── resources/views/{admin,socio}/   usam packages/identidade
│   ├── storage/app/privado/       fotos, comprovantes (fora de public_html)
│   └── tests/
│       ├── Feature/Admin/  Feature/Socio/  Feature/Api/
│       ├── Feature/Seguranca/     zonas, perfis, 2FA, criptografia, auditoria
│       └── Unit/
│
├── infra/
│   ├── htaccess/                  site (HTTPS, redirecionamento .com → .com.br), sistema
│   ├── deploy/                    scripts de publicação na Hostinger
│   └── backup/                    backup criptografado dos 4 bancos
│
├── .github/workflows/
│   ├── site.yml                   build + checagens + deploy do site
│   ├── sistema.yml                testes do sistema
│   └── seguranca.yml              npm audit, composer audit, busca de segredos
│
├── .agents/skills/                rotinas (publicar notícia, jogos, elenco, deploy, módulo, LGPD...)
├── .codex/agents/                 subagentes (conteudo, frontend, backend, revisor_lgpd, qa)
└── import/                        exportações do Instagram e arquivos do clube (fora do Git)
```

## Regras que a estrutura garante
1. `site/` nunca acessa banco de dados. Em produção é só HTML.
2. `site/` só fala com `sistema/` em dois pontos: enviar formulários para a `Api/` e, na fase 3, ler o JSON público que `Publicacao/` gera.
3. Cada pasta de `Dominio/` usa apenas a sua conexão de banco. Para um domínio usar dado de outro, chama o Service dele (ex.: Financeiro pede ao `Socios\Services\SocioService` o nome do sócio pelo ID).
4. Controllers de `Admin/` e `Socio/` não se misturam; cada um com suas rotas, middlewares e layouts.
5. `packages/identidade/` é a única fonte de cores, fontes e escudo; site e sistema importam dali.
6. Segredos só em `.env` no servidor; `.env.example` no repositório sem valores reais.

## Como o conteúdo passa de arquivo para painel
- **Fase 1:** quem atualiza edita `content/` (com ajuda das skills) e o site é gerado de novo.
- **Fase 3:** a comunicação edita no painel admin; `Publicacao/` grava o JSON público
  (só dados públicos, vindos do banco `conteudo`) e dispara o workflow `site.yml`.
  O site continua igual; muda só a origem dos dados em `content.config.ts`.
