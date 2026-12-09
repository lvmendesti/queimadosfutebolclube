# Etapa 0 — Criar a estrutura do código (esqueleto)

Faça esta etapa antes de todas as outras. Ela só cria pastas, configurações e verificações;
nenhuma página ou tela de negócio.

Cole no Codex:

```
Leia AGENTS.md, docs/ESTRUTURA.md e docs/SEGURANCA-LGPD.md.
Crie o esqueleto do monorepo exatamente como em docs/ESTRUTURA.md, sem funcionalidades:

1. packages/identidade: tokens.css e componentes.css com as cores, fontes e espaçamentos
   do docs/DESIGN.md; pasta marca/ com um marcador de escudo (não desenhe escudo).
2. site/: projeto Astro com layout Base (cabeçalho, rodapé, SEO), content.config.ts lendo
   ../content com esquemas validados, páginas vazias com título para todo o mapa do PRD,
   importando packages/identidade. Scripts: dev, build, check.
3. sistema/: projeto Laravel com a pasta app/Dominio/{Conteudo,Socios,Financeiro,Auditoria},
   app/Http/{Admin,Socio,Api}, app/Pagamentos/PaymentGateway.php (só a interface),
   app/Publicacao/ vazio, rotas admin.php e socio.php presas aos domínios admin. e socio.
   (configuráveis no .env), 4 conexões em config/database.php e migrações separadas por pasta,
   .env.example sem segredos, storage privado.
4. Testes de arquitetura (Pest arch ou PHPUnit) garantindo: Dominio/Socios não importa
   models de Financeiro e vice-versa; Http/Admin e Http/Socio não se importam; site/ não
   tem dependência de banco.
5. AGENTS.md locais em site/ e sistema/ com comandos e regras de cada um.
6. infra/: .htaccess do site (HTTPS, HSTS, redirecionar .com e www para o .com.br) e do sistema;
   scripts de deploy e backup como esboço comentado.
7. .github/workflows: site.yml (build + check), sistema.yml (testes), seguranca.yml
   (npm audit, composer audit, busca de segredos).
8. .gitignore (import/, .env, vendor, node_modules, dist), .editorconfig.

Spawn o agente frontend para packages/identidade e site/, e o agente backend para sistema/,
em paralelo. Espere os dois. Depois spawn o qa para rodar npm run build e npm run check no
site e php artisan test no sistema. Entregue a árvore final de pastas e o resultado dos testes.
```

## Como conferir
- A árvore bate com docs/ESTRUTURA.md.
- `npm run build` no site e `php artisan test` no sistema passam.
- Os testes de arquitetura falham se alguém misturar zonas (peça ao Codex para provar isso com um teste que quebra de propósito e depois é removido).
