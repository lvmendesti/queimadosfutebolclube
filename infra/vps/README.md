# Publicação na VPS (Hostinger KVM 1 · 72.62.137.230)

Tudo roda em `/opt/qfc` com Docker Compose. O Caddy serve o site, o painel e as APIs, e emite o HTTPS sozinho.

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
apt-get update && apt-get install -y ca-certificates curl rsync ufw
curl -fsSL https://get.docker.com | sh

# 2. Firewall
ufw allow OpenSSH && ufw allow 80/tcp && ufw allow 443/tcp && ufw allow 443/udp && ufw --force enable

# 3. Usuário só para deploy (sem senha, só chave)
adduser --disabled-password --gecos "" deploy
usermod -aG docker deploy
install -d -o deploy -g deploy /opt/qfc /opt/qfc/site /opt/qfc/admin /opt/qfc/postgres
install -d -m 700 -o deploy -g deploy /home/deploy/.ssh

# 4. Chave de deploy (gere no seu computador e cole a PÚBLICA aqui)
#    ssh-keygen -t ed25519 -f qfc-deploy -C "github-actions-qfc" -N ""
echo "COLE_AQUI_O_CONTEUDO_DE_qfc-deploy.pub" > /home/deploy/.ssh/authorized_keys
chown deploy:deploy /home/deploy/.ssh/authorized_keys && chmod 600 /home/deploy/.ssh/authorized_keys

# 5. Segredos do servidor (nunca no Git)
cat > /opt/qfc/.env <<'ENV'
CADDY_EMAIL=leonardoviniciusmendes@gmail.com
# Opcional: restringir o painel a IPs fixos, separados por espaço
# QFC_ADMIN_IPS=200.100.50.25/32
POSTGRES_SUPERUSER=qfc_root
POSTGRES_SUPERPASSWORD=troque-por-senha-longa
QFC_SOCIOS_CONNECTION=Host=postgres;Database=qfc_socios;Username=app_socios;Password=troque
QFC_FINANCEIRO_CONNECTION=Host=postgres;Database=qfc_financeiro;Username=app_financeiro;Password=troque
QFC_AUDITORIA_CONNECTION=Host=postgres;Database=qfc_auditoria;Username=app_auditoria;Password=troque
QFC_CONTEUDO_CONNECTION=Host=postgres;Database=qfc_conteudo;Username=app_conteudo;Password=troque
ENV
chown deploy:deploy /opt/qfc/.env && chmod 600 /opt/qfc/.env

# 6. Verifique se nada mais ocupa as portas 80/443 (Apache, Nginx, painel instalado pela Hostinger)
ss -ltnp | grep -E ':(80|443) ' || echo "portas livres"
```

## Segredos no GitHub (Settings → Secrets and variables → Actions)

| Segredo | Valor |
| --- | --- |
| `VPS_HOST` | `72.62.137.230` |
| `VPS_USER` | `deploy` |
| `VPS_SSH_KEY` | conteúdo do arquivo **privado** `qfc-deploy` |
| `VPS_KNOWN_HOSTS` | saída de `ssh-keyscan -t ed25519 72.62.137.230` |

Crie também o ambiente `producao` (Settings → Environments); se quiser, exija aprovação manual antes de publicar.

## Como publica

- **Site e painel:** todo push na `main` que mexe em `site/`, `content/`, `packages/`, `web/admin/` ou `infra/vps/` roda `deploy-vps.yml`: valida, gera, envia por `rsync` e recarrega o Caddy. Também dá para rodar à mão em Actions → "Publicar site e painel admin na VPS" → Run workflow.
- **APIs:** push em `api/` roda testes e publica as imagens em `ghcr.io/lvmendesti/qfc-*-api`. Para subir na VPS, rode `api-imagens.yml` à mão marcando **publicar**. Antes disso, na VPS (usuário `deploy`):
  `echo TOKEN_COM_read:packages | docker login ghcr.io -u lvmendesti --password-stdin`
  (ou deixe os pacotes públicos no GitHub).

## Conferência pós-publicação

- `https://queimadosfutebolclube.com.br` abre com cadeado; `www.` redireciona.
- `https://admin.queimadosfutebolclube.com.br` abre o painel e não aparece no Google (`noindex`).
- `curl -I https://queimadosfutebolclube.com.br/api/recadastro.php` → 404 (PHP não é servido).
- Logs: `cd /opt/qfc && docker compose logs -f caddy`.
