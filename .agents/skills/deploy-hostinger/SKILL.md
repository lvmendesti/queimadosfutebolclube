---
name: deploy-hostinger
description: Publicar o site Nuxt na Hostinger Premium (public_html) ou o sistema (.NET + Vue + PostgreSQL) no VPS com Docker Compose e Caddy. Use para "publicar o site", "subir para produção", "deploy".
---

# Deploy

## Site (Nuxt estático → Hostinger Premium)
1. `npm ci && npm run check && npm run generate` em `site/`. Saída: `site/.output/public/`.
2. Conferir `index.html`, `sitemap.xml`, `robots.txt` e a página 404.
3. Copiar `.output/public/` para `public_html/` via GitHub Actions (rsync/SFTP com segredos
   `HOSTINGER_HOST`, `HOSTINGER_USER`, `HOSTINGER_KEY`) ou Git da Hostinger numa branch `deploy`.
4. `infra/site/.htaccess`: HTTPS obrigatório, HSTS e redirecionamento de `queimadosfutebolclube.com` e `www`
   para `https://queimadosfutebolclube.com.br`.
5. Abrir a página inicial e uma notícia no celular e conferir o cadeado.

## Sistema (VPS Linux)
1. Servidor: Ubuntu LTS, usuário sem root, SSH só com chave, firewall liberando 22, 80 e 443,
   atualizações automáticas de segurança.
2. DNS: `socio.` e `admin.queimadosfutebolclube.com.br` apontando para o IP do VPS.
3. `infra/vps/docker-compose.yml`: caddy, socio-api, admin-api, publico-api (fase 2), postgres
   (sem porta exposta), backup. Imagens .NET 10 `aspnet` não-root.
4. `infra/vps/Caddyfile`: HTTPS automático; `socio.` serve `web/socio/dist` e faz proxy de `/api` para a socio-api;
   `admin.` idem com admin-api, opcionalmente restrito por IP; cabeçalhos de segurança.
5. `infra/postgres/`: criar os 4 bancos e 4 papéis; papel de auditoria sem UPDATE/DELETE.
6. Segredos em arquivo `.env` só no servidor (permissão 600) ou Docker secrets; nunca no Git.
7. Migrações: rodar por contexto antes de subir a nova versão, com backup feito antes.
8. Pós-deploy: health check de cada API, login de teste em cada zona, verificar cabeçalhos.

Nunca publicar sem build e testes passando.
