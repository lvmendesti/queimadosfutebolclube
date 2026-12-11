# Decisões

| Data | Decisão | Motivo |
| --- | --- | --- |
| 2026-12-09 | Hospedagem Hostinger Premium, 12 meses | Domínio, hospedagem e e-mail num só lugar |
| 2026-12-09 | Domínio principal queimadosfutebolclube.com.br; .com redireciona | Nome completo do clube, livre nas duas extensões |
| 2026-12-09 | Stack fixa: frontend sempre Vue, backend sempre C# | Padrão da equipe |
| 2026-12-09 | Site em Nuxt gerado estático, conteúdo em content/ validado por content/schemas/ | Vue, roda em hospedagem compartilhada, rápido |
| 2026-12-09 | Sistema: .NET 10 LTS (suporte até 14/11/2028), ASP.NET Core, EF Core, PostgreSQL | LTS e melhor suporte do EF Core |
| 2026-12-09 | Área do sócio e painel admin: dois apps Vue 3 + Vite separados, cada um com sua API .NET | Separação de zonas |
| 2026-12-09 | Sistema em VPS Linux (Hostinger KVM) com Docker Compose e Caddy | Compartilhada não roda .NET |
| 2026-12-09 | Fase 1 sem formulários que enviem dados (WhatsApp e e-mail) | Sistema ainda não existe; zero dado pessoal no site |
| 2026-12-09 | Testes: xUnit + NetArchTest/ArchUnitNET (.NET), Vitest e Playwright (Vue) | Stack |
| 2026-12-09 | Pagamentos atrás de PaymentGateway | Gateway ainda não escolhido |
| 2026-12-09 | Instagram só por exportação oficial ou Graph API | Termos do Instagram proíbem scraping |
| 2026-12-09 | Três zonas (site, socio., admin.) e quatro bancos separados com papéis próprios | Reduzir impacto de invasão e cumprir LGPD |
| 2026-12-11 | Site, painel e APIs na VPS KVM 1 (72.62.137.230) atrás do Caddy; publicação por GitHub Actions (`deploy-vps.yml`, `api-imagens.yml`); GitHub Pages desativado | Conta não tem plano Premium; uma VPS com Caddy + Docker atende site, painel e APIs com HTTPS automático |
| pendente | Gateway de pagamento | Diretoria decide antes da fase 2 |
| 2026-12-11 | Recadastramento recebido pelo `Qfc.Socio.Api`, persistido somente no `qfc_socios` com campos pessoais criptografados e índices cegos; site chama `/v1/recadastramentos` | Manter o banco de sócios isolado e remover o armazenamento legado em PHP/JSON |
| 2026-12-09 | Auditoria npm da etapa 02: Nuxt atualizado para 3.21.11 sem `--force` | O audit do workspace do site registrou 0 críticas, 5 altas e 25 moderadas, transitivas do lockfile compartilhado; não há correção segura sem mudança maior nesta etapa. Revisar antes da publicação. |
| pendente | Prazo de comunicação de incidente à ANPD | Validar com advogado |
