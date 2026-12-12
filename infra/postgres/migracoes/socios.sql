CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE TABLE recadastramentos (
        "Id" uuid NOT NULL,
        "Protocolo" character varying(32) NOT NULL,
        "Status" integer NOT NULL,
        "RecebidoEm" timestamp with time zone NOT NULL,
        "PoliticaPrivacidadeVersao" character varying(32) NOT NULL,
        "ConsentimentoEm" timestamp with time zone NOT NULL,
        "IdempotencyKeyHash" text NOT NULL,
        CONSTRAINT "PK_recadastramentos" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE TABLE recadastramento_dependentes (
        "Id" uuid NOT NULL,
        "RecadastramentoId" uuid NOT NULL,
        "NomeCriptografado" character varying(512) NOT NULL,
        "Parentesco" character varying(32) NOT NULL,
        "DataNascimentoCriptografada" character varying(128) NOT NULL,
        CONSTRAINT "PK_recadastramento_dependentes" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_recadastramento_dependentes_recadastramentos_Recadastrament~" FOREIGN KEY ("RecadastramentoId") REFERENCES recadastramentos ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE TABLE recadastramento_enderecos (
        "RecadastramentoId" uuid NOT NULL,
        "CepCriptografado" character varying(128) NOT NULL,
        "LogradouroCriptografado" character varying(512) NOT NULL,
        "NumeroCriptografado" character varying(128) NOT NULL,
        "ComplementoCriptografado" character varying(256),
        "BairroCriptografado" character varying(512) NOT NULL,
        "CidadeCriptografada" character varying(512) NOT NULL,
        "UfCriptografada" character varying(128) NOT NULL,
        CONSTRAINT "PK_recadastramento_enderecos" PRIMARY KEY ("RecadastramentoId"),
        CONSTRAINT "FK_recadastramento_enderecos_recadastramentos_RecadastramentoId" FOREIGN KEY ("RecadastramentoId") REFERENCES recadastramentos ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE TABLE recadastramento_titulares (
        "RecadastramentoId" uuid NOT NULL,
        "NomeCriptografado" character varying(512) NOT NULL,
        "DataNascimentoCriptografada" character varying(128) NOT NULL,
        "CpfCriptografado" character varying(128),
        "CpfIndice" character varying(64),
        "EmailCriptografado" character varying(512),
        "EmailIndice" character varying(64),
        "TelefoneCriptografado" character varying(128) NOT NULL,
        "TelefoneIndice" character varying(64) NOT NULL,
        "NumeroTituloCriptografado" character varying(128),
        "CategoriaTitulo" character varying(32) NOT NULL,
        "Whatsapp" boolean NOT NULL,
        CONSTRAINT "PK_recadastramento_titulares" PRIMARY KEY ("RecadastramentoId"),
        CONSTRAINT "FK_recadastramento_titulares_recadastramentos_RecadastramentoId" FOREIGN KEY ("RecadastramentoId") REFERENCES recadastramentos ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE INDEX "IX_recadastramento_dependentes_RecadastramentoId" ON recadastramento_dependentes ("RecadastramentoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE INDEX "IX_recadastramento_titulares_CpfIndice" ON recadastramento_titulares ("CpfIndice");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE INDEX "IX_recadastramento_titulares_EmailIndice" ON recadastramento_titulares ("EmailIndice");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE INDEX "IX_recadastramento_titulares_TelefoneIndice" ON recadastramento_titulares ("TelefoneIndice");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE UNIQUE INDEX "IX_recadastramentos_IdempotencyKeyHash" ON recadastramentos ("IdempotencyKeyHash");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    CREATE UNIQUE INDEX "IX_recadastramentos_Protocolo" ON recadastramentos ("Protocolo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211135803_RecadastramentosIniciais') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211135803_RecadastramentosIniciais', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211171826_StatusRecadastramento') THEN
    ALTER TABLE recadastramentos ADD "StatusAlteradoEm" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211171826_StatusRecadastramento') THEN
    ALTER TABLE recadastramentos ADD "StatusObservacao" character varying(1000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211171826_StatusRecadastramento') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211171826_StatusRecadastramento', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211191013_HistoricoRecadastramento') THEN
    CREATE TABLE recadastramento_historico (
        id uuid NOT NULL,
        recadastramento_id uuid NOT NULL,
        status_anterior integer,
        status_novo integer NOT NULL,
        observacao character varying(1000),
        alterado_por character varying(80),
        alterado_em timestamp with time zone NOT NULL,
        CONSTRAINT "PK_recadastramento_historico" PRIMARY KEY (id),
        CONSTRAINT "FK_recadastramento_historico_recadastramentos_RecadastramentoId" FOREIGN KEY (recadastramento_id) REFERENCES recadastramentos ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211191013_HistoricoRecadastramento') THEN
    CREATE INDEX "IX_recadastramento_historico_RecadastramentoId_AlteradoEm" ON recadastramento_historico (recadastramento_id, alterado_em);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211191013_HistoricoRecadastramento') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211191013_HistoricoRecadastramento', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    ALTER TABLE recadastramento_historico DROP CONSTRAINT "FK_recadastramento_historico_recadastramentos_RecadastramentoId";
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    ALTER TABLE recadastramentos ADD observacoes_internas_criptografada character varying(4000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    ALTER TABLE recadastramento_titulares ADD nome_indice character varying(64) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    ALTER TABLE recadastramento_historico ADD campos_alterados character varying(1000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    ALTER TABLE recadastramento_historico ADD tipo character varying(32) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    CREATE INDEX "IX_recadastramento_titulares_nome_indice" ON recadastramento_titulares (nome_indice);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    CREATE INDEX "IX_recadastramento_historico_recadastramento_id_alterado_em" ON recadastramento_historico (recadastramento_id, alterado_em);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    ALTER TABLE recadastramento_historico ADD CONSTRAINT "FK_historico_recadastramento" FOREIGN KEY (recadastramento_id) REFERENCES recadastramentos ("Id") ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211202750_CamposEdicaoRecadastramento') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211202750_CamposEdicaoRecadastramento', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD aprovacao_chave character varying(200);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD aprovacao_em_andamento boolean;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD aprovacao_numero_titulo_criptografado character varying(256);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD aprovacao_payload_criptografado character varying(16000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD aprovacao_tipo_titulo_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD associado_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD ultima_falha_aprovacao character varying(1000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    ALTER TABLE recadastramentos ADD ultima_falha_aprovacao_em timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211212955_ControleAprovacaoAssociado') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211212955_ControleAprovacaoAssociado', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
    CREATE TABLE recadastramento_emails (
        id uuid NOT NULL,
        recadastramento_id uuid NOT NULL,
        destinatario_criptografado character varying(512) NOT NULL,
        assunto character varying(200) NOT NULL,
        conteudo_html_criptografado text NOT NULL,
        conteudo_texto_criptografado text NOT NULL,
        status character varying(20) NOT NULL,
        tentativas integer NOT NULL,
        criado_em timestamp with time zone NOT NULL,
        enviado_em timestamp with time zone,
        ultimo_erro character varying(500),
        CONSTRAINT "PK_recadastramento_emails" PRIMARY KEY (id),
        CONSTRAINT "FK_recadastramento_emails_recadastramentos_recadastramento_id" FOREIGN KEY (recadastramento_id) REFERENCES recadastramentos ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
    CREATE TABLE recadastramento_sequencias (
        ano integer GENERATED BY DEFAULT AS IDENTITY,
        ultimo_numero integer NOT NULL,
        CONSTRAINT "PK_recadastramento_sequencias" PRIMARY KEY (ano)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
        IF EXISTS (
            SELECT 1 FROM recadastramentos
            GROUP BY "Protocolo"
            HAVING COUNT(*) > 1
        ) THEN
            RAISE EXCEPTION 'Não é possível ativar a sequência: há protocolos duplicados em recadastramentos.';
        END IF;
        IF NOT EXISTS (
            SELECT 1 FROM pg_indexes
            WHERE schemaname = current_schema()
              AND indexname = 'IX_recadastramentos_Protocolo'
        ) THEN
            CREATE UNIQUE INDEX "IX_recadastramentos_Protocolo" ON recadastramentos ("Protocolo");
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
        INSERT INTO recadastramento_sequencias (ano, ultimo_numero)
        SELECT 2026,
               GREATEST(
                   COALESCE(MAX(CASE
                       WHEN "Protocolo" ~ '^QFC-2026-[0-9]{6}$'
                       THEN substring("Protocolo" FROM 10 FOR 6)::integer
                       ELSE 0
                   END), 0),
                   COUNT(*) FILTER (WHERE "Protocolo" LIKE 'QFC-2026-%')::integer
               )
        FROM recadastramentos
        ON CONFLICT (ano) DO NOTHING;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
    CREATE INDEX "IX_recadastramento_emails_recadastramento_id" ON recadastramento_emails (recadastramento_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
    CREATE INDEX "IX_recadastramento_emails_status_criado_em" ON recadastramento_emails (status, criado_em);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261211225457_ProtocoloEmailRecadastramento') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261211225457_ProtocoloEmailRecadastramento', '10.0.15');
    END IF;
END $EF$;
COMMIT;

GRANT USAGE ON SCHEMA public TO app_socios;
GRANT SELECT, INSERT, UPDATE ON TABLE recadastramentos, recadastramento_titulares, recadastramento_enderecos, recadastramento_dependentes, recadastramento_historico, recadastramento_sequencias, recadastramento_emails TO app_socios;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO app_socios;

