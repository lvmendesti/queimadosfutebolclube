# Etapa 4 — Sistema de sócios e cobrança (Fase 2)

Antes: diretoria definiu planos, valores e o gateway de pagamento.

Primeiro, a base segura (cole no Codex):

```
Leia AGENTS.md e docs/SEGURANCA-LGPD.md. Sobre o esqueleto de sistema/ (etapa 0), implemente a
fundação de segurança: rotas separadas por domínio (socio. e admin.), quatro conexões de
banco (conteudo, socios, financeiro, auditoria) com migrações em cada uma, login com 2FA
obrigatório no admin, perfis e policies, auditoria append-only, casts criptografados com
índice cego para CPF, cabeçalhos de segurança, limite de tentativas e storage privado.
Spawn o revisor_lgpd e o qa em paralelo para revisar. Não crie telas de negócio ainda.
```

Depois, cole no Codex, um módulo por vez, nesta ordem:

```
Leia AGENTS.md e docs/PRD.md (Fase 2). Sobre a base segura já criada em sistema/,
usando a skill modulo-sistema, implemente o módulo <NOME>. Spawn o agente backend para implementar, depois o
revisor_lgpd e o qa em paralelo para revisar. Espere os dois e corrija o que bloquear.
```

Ordem dos módulos:
1. Planos
2. Sócios e dependentes (inclui importação de planilha)
3. Cobranças e PaymentGateway (com webhook)
4. Área do sócio
5. Carteirinha digital, PDF para impressão e pedidos de cartão PVC
6. Secretaria (cadastro no balcão, pagamento em dinheiro, aniversariantes)

Ao fim da fase, ligar o botão "Área do sócio" do site ao subdomínio socio.
