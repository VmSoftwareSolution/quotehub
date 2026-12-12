CREATE TABLE IF NOT EXISTS tenant_ruts
(
    id         UUID                     NOT NULL,
    tenant_id  UUID                     NOT NULL,
    rut        TEXT                     NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL
);
