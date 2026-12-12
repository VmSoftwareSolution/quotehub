CREATE TABLE IF NOT EXISTS quote_reasons
(
    id           UUID                     NOT NULL,
    tenant_id    UUID                     NOT NULL,
    name         VARCHAR(100)             NOT NULL,
    abbreviation VARCHAR(2)               NOT NULL,
    description  VARCHAR(500)             NOT NULL,
    is_active    BOOLEAN                  NOT NULL,
    created_at   TIMESTAMP WITH TIME ZONE NOT NULL
);
