-- Executar conectado ao banco qfc_auditoria como superusuário.
CREATE TABLE IF NOT EXISTS eventos (
    id uuid PRIMARY KEY,
    quando timestamptz NOT NULL,
    acao varchar(80) NOT NULL,
    registro_id varchar(80),
    usuario_id varchar(80),
    ip varchar(64)
);

GRANT USAGE ON SCHEMA public TO app_auditoria;
GRANT SELECT, INSERT ON TABLE eventos TO app_auditoria;
