#!/bin/sh
set -eu

psql -v ON_ERROR_STOP=1 \
  --username "$POSTGRES_USER" \
  --dbname postgres \
  -v socios_password="$QFC_SOCIOS_DB_PASSWORD" \
  -v financeiro_password="$QFC_FINANCEIRO_DB_PASSWORD" \
  -v auditoria_password="$QFC_AUDITORIA_DB_PASSWORD" \
  -v conteudo_password="$QFC_CONTEUDO_DB_PASSWORD" \
  -v associados_password="$QFC_ASSOCIADOS_DB_PASSWORD" <<'SQL'
ALTER ROLE app_socios WITH PASSWORD :'socios_password';
ALTER ROLE app_financeiro WITH PASSWORD :'financeiro_password';
ALTER ROLE app_auditoria WITH PASSWORD :'auditoria_password';
ALTER ROLE app_conteudo WITH PASSWORD :'conteudo_password';
ALTER ROLE app_associados WITH PASSWORD :'associados_password';
SQL
