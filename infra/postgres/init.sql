-- As senhas são definidas depois pelo provisionamento seguro do VPS.
CREATE DATABASE qfc_conteudo;
CREATE DATABASE qfc_socios;
CREATE DATABASE qfc_financeiro;
CREATE DATABASE qfc_auditoria;
CREATE DATABASE qfc_associados;

CREATE ROLE app_conteudo LOGIN;
CREATE ROLE app_socios LOGIN;
CREATE ROLE app_financeiro LOGIN;
CREATE ROLE app_auditoria LOGIN;
CREATE ROLE app_associados LOGIN;

GRANT CONNECT ON DATABASE qfc_conteudo TO app_conteudo;
GRANT CONNECT ON DATABASE qfc_socios TO app_socios;
GRANT CONNECT ON DATABASE qfc_financeiro TO app_financeiro;
GRANT CONNECT ON DATABASE qfc_auditoria TO app_auditoria;
GRANT CONNECT ON DATABASE qfc_associados TO app_associados;
