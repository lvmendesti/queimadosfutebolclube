\set ON_ERROR_STOP on
SELECT 'CREATE DATABASE qfc_associados' WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'qfc_associados')\gexec
SELECT 'CREATE ROLE app_associados LOGIN' WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'app_associados')\gexec
ALTER ROLE app_associados WITH PASSWORD 'associados_local_dev';
GRANT CONNECT ON DATABASE qfc_associados TO app_associados;
SELECT 'CREATE DATABASE qfc_conteudo' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'qfc_conteudo')\gexec
SELECT 'CREATE DATABASE qfc_socios' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'qfc_socios')\gexec
SELECT 'CREATE DATABASE qfc_financeiro' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'qfc_financeiro')\gexec
SELECT 'CREATE DATABASE qfc_auditoria' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'qfc_auditoria')\gexec
DO $$ BEGIN
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'app_conteudo') THEN CREATE ROLE app_conteudo LOGIN; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'app_socios') THEN CREATE ROLE app_socios LOGIN; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'app_financeiro') THEN CREATE ROLE app_financeiro LOGIN; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'app_auditoria') THEN CREATE ROLE app_auditoria LOGIN; END IF;
END $$;
ALTER ROLE app_conteudo WITH PASSWORD 'conteudo_local_dev';
ALTER ROLE app_socios WITH PASSWORD 'socios_local_dev';
ALTER ROLE app_financeiro WITH PASSWORD 'financeiro_local_dev';
ALTER ROLE app_auditoria WITH PASSWORD 'auditoria_local_dev';
GRANT CONNECT ON DATABASE qfc_conteudo TO app_conteudo;
GRANT CONNECT ON DATABASE qfc_socios TO app_socios;
GRANT CONNECT ON DATABASE qfc_financeiro TO app_financeiro;
GRANT CONNECT ON DATABASE qfc_auditoria TO app_auditoria;
