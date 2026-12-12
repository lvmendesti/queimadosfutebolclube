-- Executar conectado ao banco postgres como superusuário.
SELECT format('CREATE ROLE app_associados LOGIN PASSWORD %L', :'associados_password')
WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'app_associados')\gexec
ALTER ROLE app_associados WITH LOGIN PASSWORD :'associados_password';
SELECT 'CREATE DATABASE qfc_associados'
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'qfc_associados')\gexec
GRANT CONNECT ON DATABASE qfc_associados TO app_associados;
\connect qfc_associados

CREATE TABLE IF NOT EXISTS tipos_titulo (
    id uuid PRIMARY KEY, codigo varchar(40) NOT NULL UNIQUE, nome varchar(120) NOT NULL UNIQUE,
    ativo boolean NOT NULL DEFAULT true, criado_em timestamptz NOT NULL, atualizado_em timestamptz NOT NULL
);
CREATE TABLE IF NOT EXISTS associados (
    id uuid PRIMARY KEY, tipo_titulo_id uuid NOT NULL REFERENCES tipos_titulo(id), numero_titulo varchar(40) NOT NULL,
    nome_criptografado text NOT NULL, nome_hmac varchar(64) NOT NULL, cpf_criptografado text NOT NULL,
    cpf_hmac varchar(64) NOT NULL UNIQUE, data_nascimento_criptografada text NOT NULL, email_criptografado text,
    email_hmac varchar(64), telefone_criptografado text NOT NULL, telefone_hmac varchar(64) NOT NULL,
    endereco_criptografado text NOT NULL, ativo boolean NOT NULL DEFAULT true, criado_em timestamptz NOT NULL,
    atualizado_em timestamptz NOT NULL, UNIQUE(tipo_titulo_id, numero_titulo)
);
CREATE TABLE IF NOT EXISTS associado_dependentes (
    id uuid PRIMARY KEY, associado_id uuid NOT NULL REFERENCES associados(id), nome_criptografado text NOT NULL,
    data_nascimento_criptografada text NOT NULL, parentesco varchar(40) NOT NULL, ativo boolean NOT NULL DEFAULT true,
    criado_em timestamptz NOT NULL
);
CREATE TABLE IF NOT EXISTS associado_recadastramentos (
    id uuid PRIMARY KEY, associado_id uuid NOT NULL REFERENCES associados(id), recadastramento_id uuid NOT NULL UNIQUE,
    aprovado_em timestamptz NOT NULL, responsavel_usuario_id uuid NOT NULL
);
CREATE TABLE IF NOT EXISTS idempotencias_associados (
    chave varchar(200) PRIMARY KEY, request_hash varchar(64) NOT NULL, associado_id uuid NOT NULL REFERENCES associados(id), criado_em timestamptz NOT NULL
);
CREATE TABLE IF NOT EXISTS email_outbox (
    id uuid PRIMARY KEY, associado_id uuid NOT NULL REFERENCES associados(id), tipo varchar(50) NOT NULL,
    destinatario_criptografado text NOT NULL, assunto varchar(200) NOT NULL, conteudo_html_criptografado text NOT NULL,
    conteudo_texto_criptografado text NOT NULL, status varchar(30) NOT NULL, tentativas integer NOT NULL DEFAULT 0,
    agendado_em timestamptz NOT NULL, enviado_em timestamptz, ultimo_erro varchar(1000), criado_em timestamptz NOT NULL
);

INSERT INTO tipos_titulo (id, codigo, nome, ativo, criado_em, atualizado_em)
VALUES
    ('4f2a8e2d-8c3f-4e2a-9b11-7a6d5c4e3f21', 'proprietario', 'Proprietário', true, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ('7b6c5d4e-3f21-4a8e-b2c9-1d0e9f8a7b65', 'socio_contribuinte', 'Sócio Contribuinte', true, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
ON CONFLICT (codigo) DO NOTHING;

GRANT USAGE ON SCHEMA public TO app_associados;
GRANT SELECT, INSERT, UPDATE ON TABLE tipos_titulo, associados, associado_dependentes, associado_recadastramentos, idempotencias_associados, email_outbox TO app_associados;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO app_associados;
