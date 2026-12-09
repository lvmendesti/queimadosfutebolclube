---
name: modulo-sistema
description: Criar um módulo novo do sistema do clube (sócios, planos, cobranças, carteirinha, financeiro, relatórios) em C# (.NET 10) com tela em Vue, seguindo as zonas e padrões do projeto. Use em qualquer item das fases 2 e 3 do PRD.
---

# Criar módulo do sistema (C# + Vue)

Para cada módulo, entregar nesta ordem:

1. **Domínio** no projeto certo (`Qfc.Socios`, `Qfc.Financeiro`, `Qfc.Conteudo`): entidades, regras e serviço.
   Valores em centavos (`long`). Exclusão lógica em dados de sócio e financeiro.
2. **Persistência:** configuração EF Core no `DbContext` do próprio domínio e migração
   (`dotnet ef migrations add <Nome> --context <Contexto>`). Campos sensíveis com value converter criptografado e coluna de índice cego.
3. **Endpoints** só na API da zona: `Qfc.Admin.Api` (staff) e/ou `Qfc.Socio.Api` (o próprio sócio).
   Policy por perfil em todo endpoint. Secretaria não vê valores financeiros; sócio só vê os próprios dados.
4. **Auditoria:** alterações registradas pelo interceptor em `Qfc.Auditoria` (usuário, data, antes, depois).
5. **Contrato:** atualizar o OpenAPI e regerar o cliente TypeScript do app Vue correspondente.
6. **Telas Vue** em `web/admin` ou `web/socio`, com componentes de `packages/ui-vue`, mobile first, textos em português, erros claros.
7. **Testes:** xUnit (regra de negócio, permissão negada para cada perfil sem acesso, validação) e Vitest/Playwright no fluxo principal.
8. **Seed** só com dados fictícios.

## Regras específicas
- Pagamentos via `IPaymentGateway` (criar cobrança, cancelar, consultar, tratar webhook); implementação em `Qfc.Pagamentos`.
- Webhook: validar assinatura, idempotente (chave do evento), registrar payload bruto em tabela própria.
- Carteirinha: número sequencial, QR Code com código assinado (sem dados pessoais), PDF para impressão e CSV para a gráfica do PVC.
- Inadimplência calculada a partir das cobranças vencidas, nunca editada à mão.
- Tarefas agendadas (cobranças, lembretes) com `BackgroundService`/Quartz.NET dentro da API da zona admin.

Antes de concluir: agente `revisor_lgpd`, `dotnet test` e testes dos apps Vue.
