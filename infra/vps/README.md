# Publicação na VPS (Hostinger KVM 1 · 72.62.137.230)

Tudo roda em `/opt/qfc` com Docker Compose. O Nginx Proxy Manager termina o TLS e encaminha para o Caddy, que serve o site, o painel e as APIs.

| Endereço | O que responde | Origem |
| --- | --- | --- |
| `queimadosfutebolclube.com.br` | Site Nuxt estático (`/srv/site`) | `deploy-vps.yml` |
| `www.` | Redireciona 301 para o domínio principal | Caddy |
| `admin.` | Painel Vue (`/srv/admin`) + `Qfc.Admin.Api` em `/api/*` | `deploy-vps.yml` + `api-imagens.yml` |
| `socio.` | `Qfc.Socio.Api` | `api-imagens.yml` |
| `api.` | `/v1/recadastramentos*` → `Qfc.Socio.Api`; o resto → `Qfc.Publico.Api` | `api-imagens.yml` |

## DNS (hPanel → Domínios → DNS)

`A @`, `A api`, `A socio`, `A admin` → `72.62.137.230` e `CNAME www` → domínio principal. **Feito em 11/12/2026.**

## Provisionamento (uma vez só, como root no terminal da VPS)

```bash
# 1. Docker
apt-get update && apt-get install -y ca-certificates curl rsync
curl -fsSL https://get.docker.com | sh

# 2. Firewall
# 3. Usuário só para deploy (sem senha, só chave)
adduser --disabled-password --gecos "" qfcdeploy
usermod -aG docker qfcdeploy
install -d -o qfcdeploy -g qfcdeploy /opt/qfc /opt/qfc/site /opt/qfc/admin /opt/qfc/postgres
install -d -m 700 -o qfcdeploy -g qfcdeploy /home/qfcdeploy/.ssh

# 4. Chave de deploy (gere no seu computador e cole a PÚBLICA aqui)
#    ssh-keygen -t ed25519 -f qfc-deploy -C "github-actions-qfc" -N ""
echo "COLE_AQUI_O_CONTEUDO_DE_qfc-deploy.pub" > /home/qfcdeploy/.ssh/authorized_keys
chown qfcdeploy:qfcdeploy /home/qfcdeploy/.ssh/authorized_keys && chmod 600 /home/qfcdeploy/.ssh/authorized_keys

# 5. Segredos do servidor (nunca no Git)
cat > /opt/qfc/.env <<'ENV'
ASPNETCORE_ENVIRONMENT=Production
# Opcional: restringir o painel a IPs fixos, separados por espaço
# QFC_ADMIN_IPS=200.100.50.25/32
POSTGRES_SUPERUSER=qfc_root
POSTGRES_SUPERPASSWORD=troque-por-senha-longa
QFC_SOCIOS_DB_PASSWORD=troque-por-senha-longa
QFC_FINANCEIRO_DB_PASSWORD=troque-por-senha-longa
QFC_AUDITORIA_DB_PASSWORD=troque-por-senha-longa
QFC_CONTEUDO_DB_PASSWORD=troque-por-senha-longa
QFC_ADMIN_DB_PASSWORD=troque-por-senha-longa
QFC_ADMIN_CONNECTION=Host=postgres;Database=qfc_admin;Username=app_admin;Password=troque
QFC_SOCIOS_CONNECTION=Host=postgres;Database=qfc_socios;Username=app_socios;Password=troque
QFC_FIELD_ENCRYPTION_KEY=gere-32-bytes-em-base64
QFC_FIELD_HMAC_KEY=gere-outra-chave-de-32-bytes-em-base64
QFC_PRIVACY_POLICY_VERSION=2026-12-11
QFC_CORS_ALLOWED_ORIGIN=https://queimadosfutebolclube.com.br
QFC_FINANCEIRO_CONNECTION=Host=postgres;Database=qfc_financeiro;Username=app_financeiro;Password=troque
QFC_AUDITORIA_CONNECTION=Host=postgres;Database=qfc_auditoria;Username=app_auditoria;Password=troque
QFC_CONTEUDO_CONNECTION=Host=postgres;Database=qfc_conteudo;Username=app_conteudo;Password=troque
QFC_ADMIN_ORIGIN=https://admin.queimadosfutebolclube.com.br
QFC_SMTP_HOST=smtp.hostinger.com
QFC_SMTP_PORT=465
QFC_SMTP_USER=contato@queimadosfutebolclube.com.br
QFC_SMTP_PASSWORD=troque-por-senha
QFC_SMTP_FROM=Queimados FC <nao-responda@queimadosfutebolclube.com.br>
QFC_WHATSAPP_ENABLED=false
ENV
chown qfcdeploy:qfcdeploy /opt/qfc/.env && chmod 600 /opt/qfc/.env

# O Nginx Proxy Manager Ã© o Ãºnico serviÃ§o publicado nas portas 80/443.
```

## Segredos no GitHub (Settings → Secrets and variables → Actions)

| Segredo | Valor |
| --- | --- |
| `VPS_HOST` | `72.62.137.230` |
| `VPS_USER` | `qfcdeploy` |
| `VPS_SSH_KEY` | conteúdo do arquivo **privado** `qfc-deploy` |
| `VPS_KNOWN_HOSTS` | saída de `ssh-keyscan -t ed25519 72.62.137.230` |

Crie também o ambiente `producao` (Settings → Environments); se quiser, exija aprovação manual antes de publicar.

### VariÃ¡veis da `Qfc.Socio.Api`

O serviÃ§o `socio-api` usa somente as variÃ¡veis abaixo. Todas devem existir no `/opt/qfc/.env`; nÃ£o coloque os valores reais no Git.

| VariÃ¡vel | Formato e tamanho | Uso |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | texto; em produÃ§Ã£o, `Production` | ambiente ASP.NET Core |
| `ConnectionStrings__Socios` | connection string PostgreSQL; sem limite fixo, senha obrigatÃ³ria | acesso do papel `app_socios` ao banco `qfc_socios` |
| `QFC_FIELD_ENCRYPTION_KEY` | Base64 de exatamente 32 bytes (normalmente 44 caracteres, terminando em `=`) | chave AES-256-GCM dos campos pessoais |
| `QFC_FIELD_HMAC_KEY` | Base64 de exatamente 32 bytes e diferente da chave AES | HMAC-SHA256 dos Ã­ndices cegos de CPF, e-mail, telefone e idempotÃªncia |
| `QFC_PRIVACY_POLICY_VERSION` | texto curto versionado, recomendado `AAAA-MM-DD` | versÃ£o da polÃ­tica aceita no recadastramento |
| `QFC_CORS_ALLOWED_ORIGIN` | uma origem HTTPS exata, sem barra final | origem autorizada para o formulÃ¡rio pÃºblico |
| `QFC_EXTERNAL_MESSAGES_ENABLED` | `true`/`false`; em local, `false` | habilita envio externo de e-mail |
| `QFC_EMAIL_MODE` | `smtp` em produÃ§Ã£o; `console` somente local | canal do outbox de confirmaÃ§Ã£o |
| `QFC_SMTP_HOST` | hostname SMTP; produÃ§Ã£o `smtp.hostinger.com` | servidor SMTP |
| `QFC_SMTP_PORT` | inteiro; `465` usa SSL direto | porta SMTP |
| `QFC_SMTP_USER` | e-mail do clube | usuÃ¡rio SMTP |
| `QFC_SMTP_PASSWORD` | segredo, somente no `.env` da VPS | senha SMTP |
| `QFC_SMTP_FROM` | `Nome <email@dominio>` | remetente das confirmaÃ§Ãµes |

Gere as duas chaves separadamente, por exemplo, com `openssl rand -base64 32`. A rede padrÃ£o do Compose Ã© fixa em `172.30.0.0/24`; a API sÃ³ aceita `X-Forwarded-For` de endereÃ§os dessa rede.

### Variáveis da `Qfc.Admin.Api`

`QFC_ADMIN_CONNECTION` aponta para `qfc_admin` com o papel `app_admin`. `QFC_ADMIN_DB_PASSWORD` é usado somente pelo script `/migracoes/admin.sql` para criar ou atualizar esse papel. As chaves AES/HMAC são as mesmas do serviço de sócios e devem ser Base64 de 32 bytes.

O SMTP usa `smtp.hostinger.com:465` com SSL direto (`SslOnConnect`). `QFC_SMTP_PASSWORD` fica somente no `.env` da VPS. `QFC_WHATSAPP_ENABLED=false` mantém o canal WhatsApp desligado; o canal de e-mail envia apenas o código de seis dígitos e sua validade.

## Hosts no Nginx Proxy Manager

Crie os Proxy Hosts apontando para `qfc-caddy:80`, todos na rede Docker externa `nginx-proxy-manager_default`:

- `queimadosfutebolclube.com.br`
- `www.queimadosfutebolclube.com.br`
- `api.queimadosfutebolclube.com.br`
- `socio.queimadosfutebolclube.com.br`
- `admin.queimadosfutebolclube.com.br`

O NPM termina o TLS e encaminha HTTP para o Caddy. O Compose do QFC nÃ£o publica portas prÃ³prias e nÃ£o usa UFW; o Caddy Ã© o Ãºnico container do QFC conectado Ã rede `npm`.

## Como publica

- **Site e painel:** todo push na `main` que mexe em `site/`, `content/`, `packages/`, `web/admin/` ou `infra/vps/` roda `deploy-vps.yml`: valida, gera, envia por `rsync` e recarrega o Caddy. Também dá para rodar à mão em Actions → "Publicar site e painel admin na VPS" → Run workflow.
- **APIs:** push em `api/` roda testes e publica as imagens em `ghcr.io/lvmendesti/qfc-*-api`. Para subir na VPS, rode `api-imagens.yml` à mão marcando **publicar**. Antes disso, na VPS (usuário `qfcdeploy`):
  `echo TOKEN_COM_read:packages | docker login ghcr.io -u lvmendesti --password-stdin`
  (ou deixe os pacotes públicos no GitHub).

## Conferência pós-publicação

- `https://queimadosfutebolclube.com.br` abre com cadeado; `www.` redireciona.
- `https://admin.queimadosfutebolclube.com.br` abre o painel e não aparece no Google (`noindex`).
- `curl -I https://queimadosfutebolclube.com.br/api/recadastro.php` → 404 (PHP não é servido).
- Logs: `cd /opt/qfc && docker compose -p qfc logs -f caddy`.
