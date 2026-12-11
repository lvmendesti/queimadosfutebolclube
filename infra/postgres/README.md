# PostgreSQL

`init.sql` é um esboço da separação dos quatro bancos e papéis. As senhas devem ser
fornecidas pelo mecanismo seguro de provisionamento do VPS; não são valores de Git.

Antes de produção, aplicar permissões por schema e revogar privilégios públicos conforme
as migrações de cada `DbContext` forem criadas.

O banco `qfc_socios` permanece exclusivo dos recadastramentos. O cadastro definitivo de
associados fica no banco separado `qfc_associados`, com papel `app_associados` e migration
idempotente em `migracoes/associados.sql`. A comunicação entre as APIs ocorre somente por HTTP
autenticado; nenhuma API acessa o DbContext da outra.
