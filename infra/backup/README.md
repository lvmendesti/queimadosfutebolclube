# Backup

Esboço da rotina de backup dos quatro bancos PostgreSQL.

- Executar diariamente `pg_dump` por banco.
- Criptografar os arquivos antes de enviá-los para armazenamento externo.
- Reter 30 cópias diárias e 12 mensais.
- Testar restauração mensalmente e registrar o resultado.

As chaves devem permanecer fora do repositório, em cofre controlado pela diretoria.
