CREATE TABLE IF NOT EXISTS tenants
(
    id                       UUID                     NOT NULL,
    person_type              VARCHAR(10)              NOT NULL,
    display_name             VARCHAR(150)             NOT NULL,
    legal_name               VARCHAR(200)             NULL,
    document_type            VARCHAR(5)               NOT NULL,
    document_number          TEXT                     NOT NULL,
    document_hash            CHAR(64)                 NOT NULL,
    verification_digit       INTEGER                  NULL,
    rut                      TEXT                     NULL,
    require_approval_for_pdf BOOLEAN                  NOT NULL,
    is_active                BOOLEAN                  NOT NULL,
    created_at               TIMESTAMP WITH TIME ZONE NOT NULL
);
