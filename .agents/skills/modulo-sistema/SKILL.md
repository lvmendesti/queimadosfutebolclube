---
name: modulo-sistema
description: Criar um módulo novo no sistema Laravel do clube (sócios, planos, cobranças, carteirinha, financeiro, relatórios) seguindo os padrões do projeto. Use ao implementar qualquer item das fases 2 e 3 do PRD.
---

# Criar módulo do sistema

Para cada módulo, entregar nesta ordem:

1. **Migração e model** com chaves estrangeiras, `softDeletes` em dados de sócio e financeiro, valores em centavos (inteiro).
2. **Policy** por perfil (administrador, tesouraria, secretaria, comunicação, sócio). Secretaria não vê valores financeiros; sócio só vê os próprios dados.
3. **Auditoria:** registrar criação, alteração e exclusão (usuário, data, antes, depois).
4. **Telas** em Blade/Livewire, mobile first, textos em português, mensagens de erro claras.
5. **Testes** de feature: caminho feliz, permissão negada para cada perfil sem acesso, validação.
6. **Seeder** com dados fictícios (nunca dados reais de sócios).

## Regras específicas
- Pagamentos passam pela interface `PaymentGateway` (criar cobrança, cancelar, consultar, tratar webhook). Implementação concreta em `app/Payments/<Provedor>Gateway.php`.
- Webhook: validar assinatura, ser idempotente, registrar payload bruto.
- Carteirinha: número sequencial, QR Code com URL de validação assinada (sem dados pessoais no QR), PDF para impressão em papel e exportação CSV para gráfica do cartão PVC.
- Inadimplência: status calculado a partir das cobranças vencidas, nunca editado à mão.

Antes do PR, rodar a skill `revisao-lgpd` e `php artisan test`.
