# Queimados Futebol Clube — site e sistema

Pacote inicial para o Codex criar o site institucional e o sistema de sócios e gestão.

**Stack:** frontend sempre Vue (Nuxt no site, Vue 3 + Vite nos apps), backend sempre C# (.NET 10 LTS, ASP.NET Core, EF Core, PostgreSQL).
**Hospedagem:** site, painel e APIs na VPS Hostinger (Caddy + Docker). Ver `infra/vps/README.md`.
**Requisitos locais:** git, Node 20+, npm, .NET SDK 10 e Codex CLI.

## O que tem aqui
| Pasta/arquivo | Para quê |
| --- | --- |
| `AGENTS.md` | Regras que o Codex lê sempre: estrutura, padrões, hospedagem, cuidados com conteúdo |
| `docs/PRD.md` | Tudo o que o site e o sistema devem ter, por fase |
| `docs/ESTRUTURA.md` | Árvore de pastas do código e regras de separação |
| `docs/DESIGN.md` | Guia visual: preto e branco, escudo em destaque, história, celular e computador |
| `docs/SEGURANCA-LGPD.md` | Separação em zonas e bancos, proteção de dados, backups, LGPD e plano de incidente |
| `docs/DECISOES.md` | Decisões já tomadas |
| `content/` | Dados públicos do clube (com fontes) e modelos de notícia, jogos e elenco |
| `.agents/skills/` | 7 rotinas: dados-publicos, publicar-noticia, atualizar-jogos, atualizar-elenco, deploy-hostinger, modulo-sistema, revisao-lgpd |
| `.codex/agents/` | 5 subagentes: conteudo, frontend, backend, revisor_lgpd, qa |
| `prompts/` | Pedidos prontos para colar no Codex, na ordem |
| `scripts/codex-etapas.sh` | Roda cada etapa no Codex CLI com branch, testes e commit |

## Como usar

### Rodando localmente

Para abrir o painel com hot reload e a Admin.Api local:

```powershell
Copy-Item .env.prod.local.example .env.prod.local
# preencha as conexões e as chaves somente na cópia local
.\scripts\dev.ps1
```

O padrão usa as conexões de produção do arquivo `.env.prod.local`, sempre com `Ssl Mode=Require`, e inicia a API em `http://localhost:5008` e o admin em `http://localhost:5173`. O ambiente aparece no painel como `LOCAL → BANCO DE PRODUÇÃO`. O envio de e-mail e WhatsApp fica desabilitado.

Para usar o Postgres local do Docker:

```powershell
.\scripts\dev.ps1 -Db local
```

O modo local sobe somente o serviço Postgres com uma porta local e aplica os scripts idempotentes de schema. O modo `LocalProd` pode aplicar as migrações pendentes de sócios no startup e registra no log o nome de cada migração.

Antes do lançamento, a limpeza exige backup e a confirmação literal `LIMPAR`:

```powershell
.\scripts\limpar-base.ps1 -Db local
```

Use `-Db prod` somente após conferir os backups e a conexão. A limpeza preserva usuários administrativos e tabelas de domínio; os bancos de sócios e auditoria são transacionados separadamente, pois o PostgreSQL não suporta uma transação entre bancos.

### Pelo script (Codex CLI)
```bash
chmod +x scripts/codex-etapas.sh
./scripts/codex-etapas.sh init        # cria o Git e as pastas import/
./scripts/codex-etapas.sh 00          # estrutura do código
./scripts/codex-etapas.sh 01          # conteúdo do Instagram e dados públicos
./scripts/codex-etapas.sh 02          # site com o layout
./scripts/codex-etapas.sh 03          # arquivos de publicação
./scripts/codex-etapas.sh 04 base     # base segura do sistema
./scripts/codex-etapas.sh 04 "Planos" # um módulo por vez
```
Cada etapa cria uma branch, roda o Codex, roda build e testes, faz commit e para para revisão.
Nada é publicado nem enviado ao GitHub sozinho.

### Pelo app ou IDE do Codex
1. Crie um repositório no GitHub (ex.: `queimados-fc`) e envie esta pasta inteira.
2. Abra o repositório no Codex (app, IDE ou CLI).
3. Siga os prompts na ordem: `00-estrutura-do-codigo` → `01-conteudo-instagram-e-dados-publicos` → `02-site-layout` → `03-publicar` → `04-sistema-socios` → `05-gestao-administrativa`.
4. Revise cada entrega antes de seguir para a próxima.

## Antes de começar, a diretoria precisa
- Confirmar os itens marcados `"confirmar": true` em `content/clube.json`.
- Enviar escudo em alta qualidade, fotos oficiais e a exportação do Instagram.
- Definir planos de sócio, valores e gateway de pagamento (antes da etapa 4).

## Pedidos do dia a dia (depois do site no ar)
- "Use a skill atualizar-jogos e lance o resultado: Queimados 2 x 1 <adversário>, ontem."
- "Use a skill publicar-noticia com este texto: ..."
- "Use a skill atualizar-elenco: entrou o atacante <nome>, camisa 9."

### Exportação do recadastramento

No teste local, os cadastros são gravados em `socios.json` na raiz do repositório. Com `NUXT_ADMIN_TOKEN` configurado no servidor PHP, a diretoria pode baixar a exportação pela rota protegida:

```bash
curl -H "Authorization: Bearer SEU_TOKEN" http://localhost:3000/api/admin/socios.php > socios.json
```

Para CSV, acrescente `?formato=csv` à URL.
