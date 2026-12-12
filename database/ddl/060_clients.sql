CREATE TABLE IF NOT EXISTS clients
(
    id                 UUID                     NOT NULL,
    tenant_id          UUID                     NOT NULL,
    name               VARCHAR(200)             NOT NULL,
    document_type      VARCHAR(5)               NOT NULL,
    document_number    TEXT                     NOT NULL,
    document_hash      CHAR(64)                 NOT NULL,
    verification_digit INTEGER                  NULL,
    address            VARCHAR(200)             NOT NULL,
    city               VARCHAR(100)             NOT NULL,
    contact_name       VARCHAR(150)             NULL,
    contact_email      VARCHAR(254)             NULL,
    contact_phone      VARCHAR(30)              NULL,
    is_active          BOOLEAN                  NOT NULL,
    created_at         TIMESTAMP WITH TIME ZONE NOT NULL
);
