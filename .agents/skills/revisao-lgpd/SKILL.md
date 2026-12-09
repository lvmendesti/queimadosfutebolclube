---
name: revisao-lgpd
description: Revisar mudanças que tocam dados pessoais de sócios, atletas ou torcedores contra uma lista de verificação de LGPD e segurança. Use antes de PRs do sistema ou de formulários no site.
---

# Revisão LGPD e segurança

Responder cada item com OK, AJUSTAR (com arquivo e linha) ou N/A:

1. Coleta só o necessário para a finalidade? (CPF só onde a cobrança exige.)
2. Finalidade e base legal informadas no formulário, com link para a política de privacidade?
3. Menor de 18: consentimento do responsável registrado antes de salvar dados ou foto?
4. Dados sensíveis (CPF, telefone, endereço, foto) fora de logs, URLs, QR Codes e mensagens de erro?
5. Acesso restrito por perfil e coberto por teste?
6. Alterações auditadas?
7. Senhas com hash; login com limite de tentativas; sessão expira?
8. Segredos só em `.env`; nada sensível no repositório?
9. Exportações (CSV/PDF) só para perfis autorizados e registradas na auditoria?
10. O sócio consegue ver, corrigir e pedir exclusão dos próprios dados?
11. A mudança respeita as zonas (site público sem dado pessoal; sócio e admin separados)?
12. Usa a conexão de banco certa e nenhuma consulta cruza bancos sem passar pelo serviço da zona?
13. Campos sensíveis com cast criptografado e busca por hash?
14. Nenhum dado de cartão armazenado (só token do gateway)?
15. Arquivos privados fora de public_html e servidos por rota autenticada?
16. Rotas admin exigem 2FA e têm noindex?

Este checklist não substitui orientação jurídica; pontos em dúvida vão para a diretoria.
