CREATE TABLE IF NOT EXISTS users
(
    id                   UUID                     NOT NULL,
    tenant_id            UUID                     NOT NULL,
    keycloak_user_id     VARCHAR(36)              NOT NULL,
    document_number      TEXT                     NOT NULL,
    full_name            VARCHAR(150)             NOT NULL,
    email                VARCHAR(254)             NOT NULL,
    role                 VARCHAR(20)              NOT NULL,
    must_change_password BOOLEAN                  NOT NULL,
    is_active            BOOLEAN                  NOT NULL,
    created_at           TIMESTAMP WITH TIME ZONE NOT NULL
);
