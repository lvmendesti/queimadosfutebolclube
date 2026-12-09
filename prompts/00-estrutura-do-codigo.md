# Etapa 0 — Criar a estrutura do código (Vue + C#)

Só pastas, configurações, contratos e verificações; nenhuma página ou tela de negócio.

Cole no Codex:

```
Leia AGENTS.md, docs/ESTRUTURA.md, docs/SEGURANCA-LGPD.md e docs/DECISOES.md.
Stack obrigatória: frontend sempre Vue (Nuxt no site, Vue 3 + Vite nos apps), backend
sempre C# com .NET 10 LTS, EF Core e PostgreSQL. Crie o esqueleto do monorepo exatamente
como em docs/ESTRUTURA.md, sem funcionalidades:

1. content/schemas/: JSON Schema para clube, historia, jogos, elenco e noticia, compatíveis
   com os arquivos atuais de content/. Este é o contrato que o site valida agora e que o
   Qfc.Publicacao terá de gerar na fase 3.
2. packages/identidade: tokens.css e componentes.css com cores, fontes (Bebas Neue ou Oswald
   + Inter, auto-hospedadas) e espaçamentos do docs/DESIGN.md; marca/ com marcador de escudo
   (não desenhe escudo). packages/ui-vue: pacote de componentes Vue vazio, com build e teste.
3. site/: Nuxt com geração estática (nuxt generate), layout default (cabeçalho, rodapé, SEO),
   composables que leem ../content, script validar-conteudo.ts usando content/schemas,
   páginas vazias com título para todo o mapa do PRD, importando packages/identidade.
   Sem formulários que enviem dados. Scripts: dev, generate, check.
4. web/socio e web/admin: dois apps Vue 3 + Vite + TypeScript + Vue Router + Pinia, cada um
   com uma página inicial vazia, usando packages/identidade e packages/ui-vue.
   Scripts: dev, build, test (Vitest), check.
5. api/: solução Qfc.sln em .NET 10 com os projetos de docs/ESTRUTURA.md: Qfc.Socio.Api,
   Qfc.Admin.Api, Qfc.Publico.Api, Qfc.Conteudo, Qfc.Socios, Qfc.Financeiro, Qfc.Auditoria,
   Qfc.Pagamentos (só IPaymentGateway), Qfc.Publicacao (vazio), Qfc.Compartilhado.
   Um DbContext por domínio com connection string própria (variáveis de ambiente), health
   check em cada API, OpenAPI só em desenvolvimento, Directory.Build.props com nullable e
   warnings como erro, appsettings sem segredos.
6. api/tests: Qfc.Arquitetura.Tests (NetArchTest ou ArchUnitNET) garantindo as regras de
   dependência de docs/ESTRUTURA.md; Qfc.Seguranca.Tests com um teste inicial de health check.
7. AGENTS.md locais em site/, web/ e api/ com comandos e regras de cada um.
8. infra/: site/.htaccess (HTTPS, HSTS, .com e www → .com.br); vps/docker-compose.yml e
   Caddyfile como esboço (caddy, apis, postgres sem porta exposta); postgres/ com script dos
   4 bancos e 4 papéis; backup/ como esboço.
9. .github/workflows: site.yml, web.yml, api.yml, seguranca.yml.
10. .gitignore (import/, logs/, .env, bin/, obj/, node_modules, .nuxt, .output, dist)
    e .editorconfig. Use workspaces do npm para site/, web/* e packages/*.

Spawn o agente frontend para content/schemas, packages/, site/ e web/, e o agente backend
para api/ e infra/, em paralelo. Espere os dois. Depois spawn o qa para rodar
npm run check e npm run generate no site, npm run build e npm run test nos apps,
dotnet build e dotnet test na api. Registre as decisões em docs/DECISOES.md.
Entregue a árvore final de pastas, o resultado de cada verificação e a lista de arquivos criados.
```

## Como conferir
- A árvore bate com docs/ESTRUTURA.md.
- Todas as verificações passam.
- Um teste de arquitetura falha se Qfc.Financeiro referenciar Qfc.Socios (peça ao Codex para provar e depois desfazer).
