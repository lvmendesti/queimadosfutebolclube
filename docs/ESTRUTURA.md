# Estrutura do código — Vue + C#

Um repositório só (monorepo). Frontend sempre em Vue, backend sempre em C# (.NET 10 LTS).
As três zonas de segurança aparecem nas pastas, nos projetos e no deploy.

```
queimados-fc/
├── AGENTS.md                      regras gerais (Codex lê sempre)
├── README.md
├── docs/                          PRD, DESIGN, SEGURANCA-LGPD, ESTRUTURA, DECISOES
├── prompts/                       pedidos ao Codex, em ordem
├── scripts/                       codex-etapas.sh
├── content/                       FASE 1: dados do site (JSON e Markdown)
│   └── schemas/                   JSON Schema: clube, historia, jogos, elenco, noticia (contrato)
│
├── packages/
│   ├── identidade/                tokens.css, componentes.css, fontes/, marca/ (site + apps)
│   └── ui-vue/                    componentes Vue compartilhados por web/admin e web/socio
│
├── site/                          ZONA PÚBLICA — Nuxt, gerado estático (Hostinger Premium)
│   ├── AGENTS.md
│   ├── nuxt.config.ts             ssr + nuxt generate, prerender de todas as rotas
│   ├── src/
│   │   ├── layouts/default.vue    cabeçalho, rodapé, SEO
│   │   ├── components/            Escudo, Cabecalho, Rodape, ProximoJogo, Placar, CartaoNoticia,
│   │   │                          LinhaDoTempo, Trofeu, ChamadaSocio, Galeria
│   │   ├── composables/           useClube, useJogos, useNoticias (leem content/)
│   │   └── pages/
│   │       ├── index.vue
│   │       ├── o-clube/           historia, titulos, escudo-cores-hino, diretoria, estadio, transparencia
│   │       ├── futebol/           elenco, comissao-tecnica, base, jogos, tabela
│   │       ├── noticias/          index.vue, [slug].vue
│   │       ├── galeria.vue, socio-torcedor.vue, patrocinio.vue, contato.vue
│   │       └── privacidade.vue, guia-visual.vue
│   ├── public/                    robots.txt, imagens otimizadas
│   └── scripts/validar-conteudo.ts valida content/ contra content/schemas/
│
├── web/                           ZONAS SÓCIO E ADMIN — Vue 3 + Vite (VPS)
│   ├── socio/                     app da área do sócio (socio.…)
│   │   └── src/{pages,stores,router,api}   api/ = cliente gerado do OpenAPI da Socio.Api
│   └── admin/                     app do painel (admin.…)
│       └── src/{pages,stores,router,api}   api/ = cliente gerado do OpenAPI da Admin.Api
│
├── api/                           C# — .NET 10 LTS (VPS)
│   ├── Qfc.sln
│   ├── Directory.Build.props      versões, nullable, warnings como erro
│   ├── src/
│   │   ├── Qfc.Socio.Api/         host da área do sócio (só endpoints do sócio)
│   │   ├── Qfc.Admin.Api/         host do painel (2FA obrigatório)
│   │   ├── Qfc.Publico.Api/       fase 2: recebe formulários do site; fase 3: entrega JSON público
│   │   ├── Qfc.Conteudo/          domínio + ConteudoDbContext   → banco qfc_conteudo
│   │   ├── Qfc.Socios/            domínio + SociosDbContext     → banco qfc_socios
│   │   ├── Qfc.Financeiro/        domínio + FinanceiroDbContext → banco qfc_financeiro
│   │   ├── Qfc.Auditoria/         registro append-only           → banco qfc_auditoria
│   │   ├── Qfc.Pagamentos/        IPaymentGateway + implementação do provedor
│   │   ├── Qfc.Publicacao/        gera o JSON público no formato de content/schemas (fase 3)
│   │   └── Qfc.Compartilhado/     criptografia de campo, índice cego, auditoria (interceptor), tempo
│   └── tests/
│       ├── Qfc.Arquitetura.Tests/ regras de dependência entre projetos e zonas
│       ├── Qfc.Socios.Tests/  Qfc.Financeiro.Tests/  Qfc.Conteudo.Tests/
│       └── Qfc.Seguranca.Tests/   perfis, 2FA, cookies, criptografia, auditoria
│
├── infra/
│   ├── site/                      .htaccess (HTTPS, HSTS, .com e www → .com.br)
│   ├── vps/                       docker-compose.yml, Caddyfile, scripts de setup do servidor
│   ├── postgres/                  criação dos 4 bancos e dos 4 papéis com permissão mínima
│   └── backup/                    backup criptografado e restauração
│
├── .github/workflows/
│   ├── site.yml                   validar conteúdo + generate + deploy do site
│   ├── web.yml                    build e testes de web/admin e web/socio
│   ├── api.yml                    dotnet build + dotnet test
│   └── seguranca.yml              npm audit, dotnet list package --vulnerable, busca de segredos
│
├── .agents/skills/  .codex/agents/
└── import/                        exportações do Instagram e arquivos do clube (fora do Git)
```

## Regras de dependência (testadas em `Qfc.Arquitetura.Tests`)
1. `Qfc.Socios`, `Qfc.Financeiro`, `Qfc.Conteudo` e `Qfc.Auditoria` não referenciam uns aos outros.
   Quando um precisa de dado de outro, usa uma interface publicada em `Qfc.Compartilhado`
   (ex.: `ISocioResumoProvider`), implementada pelo dono do dado.
2. Nenhum `DbContext` é usado fora do seu projeto de domínio.
3. `Qfc.Socio.Api` não referencia `Qfc.Admin.Api` e vice-versa; cada host registra só os domínios de que precisa
   (a API do sócio não carrega `Qfc.Financeiro` completo, só a interface de consulta das próprias cobranças).
4. `site/` não tem cliente de banco nem chamada à API em tempo de execução na fase 1.
5. `web/admin` e `web/socio` não importam código um do outro; compartilham só `packages/`.
6. Segredos só em variáveis de ambiente no servidor; `appsettings.json` sem segredos.

## Do arquivo ao painel (contrato de conteúdo)
- **Fase 1:** quem atualiza edita `content/`; `site/scripts/validar-conteudo.ts` valida contra `content/schemas/`.
- **Fase 3:** a comunicação edita no painel; `Qfc.Publicacao` gera JSON **no mesmo formato de `content/schemas/`**
  e dispara o workflow `site.yml`. O site não muda, só a origem dos arquivos.

## Formulários
- **Fase 1:** sem formulários que enviem dados; links de WhatsApp (wa.me) e e-mail.
- **Fase 2:** formulários do site enviam para `Qfc.Publico.Api` com consentimento, anti-robô, limite de envios
  e guarda de 90 dias para contatos.
