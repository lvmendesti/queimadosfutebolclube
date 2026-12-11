\set ON_ERROR_STOP on

-- Execute este arquivo conectado como superusuário. Cada banco é limpo em sua
-- própria transação porque o PostgreSQL não oferece transação entre bancos.
\connect qfc_socios
BEGIN;
DO $$
DECLARE tabela text;
BEGIN
    FOREACH tabela IN ARRAY ARRAY[
        'recadastramento_historico', 'recadastramento_dependentes',
        'recadastramento_enderecos', 'recadastramento_titulares',
        'recadastramentos', 'associados', 'socios', 'observacoes'
    ] LOOP
        IF to_regclass('public.' || tabela) IS NOT NULL THEN
            EXECUTE format('TRUNCATE TABLE public.%I RESTART IDENTITY CASCADE', tabela);
        END IF;
    END LOOP;
END $$;
COMMIT;

\connect qfc_auditoria
BEGIN;
TRUNCATE TABLE eventos RESTART IDENTITY;
COMMIT;
