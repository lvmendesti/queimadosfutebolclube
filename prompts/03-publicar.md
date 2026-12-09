# Etapa 3 — Publicar na Hostinger

Antes: domínio queimadosfutebolclube.com.br e plano Premium ativos; acesso SSH ou Git
configurado no hPanel; segredos cadastrados no GitHub (se usar Actions).

Cole no Codex:

```
Use a skill deploy-hostinger (parte do site Nuxt). Finalize o infra/site/.htaccess (HTTPS e redirecionamento do .com e www
para https://queimadosfutebolclube.com.br), o workflow site.yml para check, generate e envio
de site/.output/public para public_html e um checklist de verificação pós-publicação. Spawn o agente qa para validar
o build antes.
```
