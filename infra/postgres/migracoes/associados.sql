-- Executar conectado ao banco postgres como superusuário.
SELECT format('CREATE ROLE app_associados LOGIN PASSWORD %L', :'associados_password')
WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'app_associados')\gexec
ALTER ROLE app_associados WITH LOGIN PASSWORD :'associados_password';

SELECT 'CREATE DATABASE qfc_associados'
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'qfc_associados')\gexec
GRANT CONNECT ON DATABASE qfc_associados TO app_associados;

\connect qfc_associados
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE TABLE tipos_titulo (
        "Id" uuid NOT NULL,
        "Codigo" character varying(40) NOT NULL,
        "Nome" character varying(120) NOT NULL,
        "Ativo" boolean NOT NULL,
        "CriadoEm" timestamp with time zone NOT NULL,
        "AtualizadoEm" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_tipos_titulo" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE TABLE associados (
        "Id" uuid NOT NULL,
        "TipoTituloId" uuid NOT NULL,
        "NumeroTitulo" character varying(40) NOT NULL,
        "NomeCriptografado" text NOT NULL,
        "NomeHmac" text NOT NULL,
        "CpfCriptografado" text NOT NULL,
        "CpfHmac" character varying(64) NOT NULL,
        "DataNascimentoCriptografada" text NOT NULL,
        "EmailCriptografado" text,
        "EmailHmac" text,
        "TelefoneCriptografado" text NOT NULL,
        "TelefoneHmac" text NOT NULL,
        "EnderecoCriptografado" text NOT NULL,
        "Ativo" boolean NOT NULL,
        "CriadoEm" timestamp with time zone NOT NULL,
        "AtualizadoEm" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_associados" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_associados_tipos_titulo_TipoTituloId" FOREIGN KEY ("TipoTituloId") REFERENCES tipos_titulo ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE TABLE associado_dependentes (
        "Id" uuid NOT NULL,
        "AssociadoId" uuid NOT NULL,
        "NomeCriptografado" text NOT NULL,
        "DataNascimentoCriptografada" text NOT NULL,
        "Parentesco" text NOT NULL,
        "Ativo" boolean NOT NULL,
        "CriadoEm" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_associado_dependentes" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_associado_dependentes_associados_AssociadoId" FOREIGN KEY ("AssociadoId") REFERENCES associados ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE TABLE associado_recadastramentos (
        "Id" uuid NOT NULL,
        "AssociadoId" uuid NOT NULL,
        "RecadastramentoId" uuid NOT NULL,
        "AprovadoEm" timestamp with time zone NOT NULL,
        "ResponsavelUsuarioId" uuid NOT NULL,
        CONSTRAINT "PK_associado_recadastramentos" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_associado_recadastramentos_associados_AssociadoId" FOREIGN KEY ("AssociadoId") REFERENCES associados ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE TABLE email_outbox (
        "Id" uuid NOT NULL,
        "AssociadoId" uuid NOT NULL,
        "Tipo" character varying(50) NOT NULL,
        "DestinatarioCriptografado" text NOT NULL,
        "Assunto" text NOT NULL,
        "ConteudoHtmlCriptografado" text NOT NULL,
        "ConteudoTextoCriptografado" text NOT NULL,
        "Status" character varying(30) NOT NULL,
        "Tentativas" integer NOT NULL,
        "AgendadoEm" timestamp with time zone NOT NULL,
        "EnviadoEm" timestamp with time zone,
        "UltimoErro" text,
        "CriadoEm" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_email_outbox" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_email_outbox_associados_AssociadoId" FOREIGN KEY ("AssociadoId") REFERENCES associados ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE TABLE idempotencias_associados (
        "Chave" character varying(200) NOT NULL,
        "RequestHash" text NOT NULL,
        "AssociadoId" uuid NOT NULL,
        "CriadoEm" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_idempotencias_associados" PRIMARY KEY ("Chave"),
        CONSTRAINT "FK_idempotencias_associados_associados_AssociadoId" FOREIGN KEY ("AssociadoId") REFERENCES associados ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE INDEX "IX_associado_dependentes_AssociadoId" ON associado_dependentes ("AssociadoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE INDEX "IX_associado_recadastramentos_AssociadoId" ON associado_recadastramentos ("AssociadoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE UNIQUE INDEX "IX_associado_recadastramentos_RecadastramentoId" ON associado_recadastramentos ("RecadastramentoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE UNIQUE INDEX "IX_associados_CpfHmac" ON associados ("CpfHmac");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE UNIQUE INDEX "IX_associados_TipoTituloId_NumeroTitulo" ON associados ("TipoTituloId", "NumeroTitulo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE INDEX "IX_email_outbox_AssociadoId" ON email_outbox ("AssociadoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE INDEX "IX_idempotencias_associados_AssociadoId" ON idempotencias_associados ("AssociadoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE UNIQUE INDEX "IX_tipos_titulo_Codigo" ON tipos_titulo ("Codigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    CREATE UNIQUE INDEX "IX_tipos_titulo_Nome" ON tipos_titulo ("Nome");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211214100_InicialAssociados') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211214100_InicialAssociados', '10.0.15');
    END IF;
END $EF$;
COMMIT;


INSERT INTO tipos_titulo ("Id", "Codigo", "Nome", "Ativo", "CriadoEm", "AtualizadoEm")
VALUES
    ('4f2a8e2d-8c3f-4e2a-9b11-7a6d5c4e3f21', 'proprietario', 'Proprietário', true, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ('7b6c5d4e-3f21-4a8e-b2c9-1d0e9f8a7b65', 'socio_contribuinte', 'Sócio Contribuinte', true, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
ON CONFLICT ("Codigo") DO NOTHING;

GRANT USAGE ON SCHEMA public TO app_associados;
GRANT SELECT, INSERT, UPDATE ON TABLE "__EFMigrationsHistory", tipos_titulo, associados, associado_dependentes, associado_recadastramentos, idempotencias_associados, email_outbox TO app_associados;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO app_associados;