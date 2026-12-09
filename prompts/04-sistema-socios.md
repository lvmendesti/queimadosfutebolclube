# Etapa 4 — Sistema de sócios e cobrança (Fase 2)

Antes: diretoria definiu planos, valores e o gateway de pagamento.

Antes: VPS contratado e acessível por SSH com chave; DNS de socio. e admin. apontando para ele.

Primeiro, a base segura (cole no Codex):

```
Leia AGENTS.md, docs/ESTRUTURA.md e docs/SEGURANCA-LGPD.md. Sobre o esqueleto de api/ e web/
(etapa 0), implemente a fundação de segurança em C# (.NET 10) e Vue: ASP.NET Core Identity
com cookie HttpOnly/Secure/SameSite=Strict e antiforgery, 2FA TOTP obrigatório no admin,
perfis e policies, auditoria append-only via interceptor do EF Core, criptografia de campo
(AES-GCM) com índice cego HMAC para CPF, cabeçalhos de segurança, limite de tentativas,
armazenamento privado de arquivos, migrações iniciais dos 4 DbContexts e telas Vue de login
(com 2FA no admin). Spawn backend e frontend em paralelo; depois revisor_lgpd e qa em
paralelo. Não crie telas de negócio ainda.
```

Depois, cole no Codex, um módulo por vez, nesta ordem:

```
Leia AGENTS.md e docs/PRD.md (Fase 2). Sobre a base segura já criada em api/ e web/,
usando a skill modulo-sistema, implemente o módulo <NOME>. Spawn backend (C#) e frontend (Vue) para implementar, depois o
revisor_lgpd e o qa em paralelo para revisar. Espere os dois e corrija o que bloquear.
```

Ordem dos módulos:
1. Planos
2. Sócios e dependentes (inclui importação de planilha)
3. Cobranças e PaymentGateway (com webhook)
4. Área do sócio
5. Carteirinha digital, PDF para impressão e pedidos de cartão PVC
6. Secretaria (cadastro no balcão, pagamento em dinheiro, aniversariantes)

Ao fim da fase, ligar o botão "Área do sócio" do site a https://socio.queimadosfutebolclube.com.br.
