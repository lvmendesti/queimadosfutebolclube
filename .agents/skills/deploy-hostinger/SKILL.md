---
name: deploy-hostinger
description: Gerar o build do site e publicar na hospedagem Hostinger (public_html), ou publicar o sistema Laravel no subdomínio socio. Use para "publicar o site", "subir para produção", "deploy".
---

# Deploy na Hostinger

## Site estático (`site/`)
1. `npm ci && npm run build` em `site/`. Saída: `site/dist/`.
2. Conferir que `dist/` tem `index.html`, `sitemap-index.xml` e `robots.txt`.
3. Publicar o conteúdo de `dist/` em `public_html/` por uma das vias:
   - **Git da Hostinger:** hPanel → Avançado → Git, ligado à branch `deploy` que contém só o `dist/`; ou
   - **GitHub Actions:** workflow que faz build e envia por SFTP/rsync usando segredos `HOSTINGER_HOST`, `HOSTINGER_USER`, `HOSTINGER_KEY` (nunca no código).
4. Manter `.htaccess` com HTTPS obrigatório e redirecionamento de `queimadosfutebolclube.com` e `www` para `https://queimadosfutebolclube.com.br`.
5. Depois do deploy, abrir a página inicial e uma notícia no celular e conferir o cadeado (SSL).

## Sistema (`sistema/`)
1. Subdomínios `socio.` e `admin.queimadosfutebolclube.com.br` apontando para `sistema/public`; o Laravel separa as rotas por domínio. Pastas do projeto (`app`, `.env`, `storage`) ficam fora de `public_html`.
1.1. Criar os 4 bancos (`qfc_conteudo`, `qfc_socios`, `qfc_financeiro`, `qfc_auditoria`) e um usuário MySQL por banco, cada um com acesso só ao seu. O de auditoria sem UPDATE e DELETE.
1.2. Ativar HTTPS e HSTS nos três domínios; conferir cabeçalhos de segurança depois do deploy.
2. Por SSH: `composer install --no-dev --optimize-autoloader`, `php artisan migrate --force`, `php artisan config:cache route:cache view:cache`.
3. `.env` de produção só no servidor. `APP_DEBUG=false`.
4. Agendador: cron no hPanel rodando `php artisan schedule:run` a cada minuto (cobranças e lembretes).
5. Backup do banco antes de qualquer migração.

Nunca rodar deploy sem build e testes passando.
