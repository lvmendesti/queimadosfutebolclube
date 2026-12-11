-- Executar conectado ao banco postgres como superusuário.
SELECT format('CREATE ROLE app_admin LOGIN PASSWORD %L', :'admin_password')
WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'app_admin')\gexec
ALTER ROLE app_admin WITH LOGIN PASSWORD :'admin_password';

SELECT 'CREATE DATABASE qfc_admin'
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'qfc_admin')\gexec
GRANT CONNECT ON DATABASE qfc_admin TO app_admin;

\connect qfc_admin

CREATE TABLE IF NOT EXISTS usuarios (
    id uuid PRIMARY KEY,
    nome varchar(120) NOT NULL,
    email varchar(254) NOT NULL UNIQUE,
    telefone varchar(20),
    perfil varchar(20) NOT NULL CHECK (perfil IN ('Administrador', 'Secretaria', 'Diretoria')),
    senha_hash varchar(512) NOT NULL,
    ativo boolean NOT NULL DEFAULT true,
    deve_trocar_senha boolean NOT NULL DEFAULT true,
    tentativas_falhas integer NOT NULL DEFAULT 0,
    bloqueado_ate timestamptz,
    criado_em timestamptz NOT NULL
);

CREATE TABLE IF NOT EXISTS codigos_login (
    id uuid PRIMARY KEY,
    usuario_id uuid NOT NULL REFERENCES usuarios(id) ON DELETE CASCADE,
    codigo_hash varchar(128) NOT NULL,
    canal varchar(20) NOT NULL CHECK (canal IN ('Email', 'WhatsApp')),
    expira_em timestamptz NOT NULL,
    criado_em timestamptz NOT NULL,
    tentativas integer NOT NULL DEFAULT 0,
    usado_em timestamptz
);
CREATE INDEX IF NOT EXISTS ix_codigos_login_usuario_expira ON codigos_login(usuario_id, expira_em);
ALTER TABLE codigos_login ADD COLUMN IF NOT EXISTS criado_em timestamptz;
UPDATE codigos_login SET criado_em = COALESCE(criado_em, expira_em - interval '5 minutes') WHERE criado_em IS NULL;
ALTER TABLE codigos_login ALTER COLUMN criado_em SET NOT NULL;
ALTER TABLE usuarios ADD COLUMN IF NOT EXISTS ultimo_acesso_em timestamptz;

GRANT USAGE ON SCHEMA public TO app_admin;
GRANT SELECT, INSERT, UPDATE ON TABLE usuarios, codigos_login TO app_admin;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO app_admin;
