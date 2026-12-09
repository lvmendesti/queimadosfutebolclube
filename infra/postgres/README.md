# PostgreSQL

`init.sql` é um esboço da separação dos quatro bancos e papéis. As senhas devem ser
fornecidas pelo mecanismo seguro de provisionamento do VPS; não são valores de Git.

Antes de produção, aplicar permissões por schema e revogar privilégios públicos conforme
as migrações de cada `DbContext` forem criadas.
