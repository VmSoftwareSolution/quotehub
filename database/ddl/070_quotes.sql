CREATE TABLE IF NOT EXISTS quotes
(
    id                 UUID                     NOT NULL,
    tenant_id          UUID                     NOT NULL,
    number             INTEGER                  NOT NULL,
    client_id          UUID                     NOT NULL,
    quote_reason_id    UUID                     NOT NULL,
    issue_city         VARCHAR(100)             NOT NULL,
    issue_date         DATE                     NOT NULL,
    amount             NUMERIC(14, 2)           NOT NULL,
    description        VARCHAR(2000)            NOT NULL,
    period_start       DATE                     NULL,
    period_end         DATE                     NULL,
    contract_reference VARCHAR(50)              NULL,
    withholding_option VARCHAR(30)              NULL,
    status             VARCHAR(20)              NOT NULL,
    version            INTEGER                  NOT NULL,
    idempotency_key    UUID                     NULL,
    created_at         TIMESTAMP WITH TIME ZONE NOT NULL,
    updated_at         TIMESTAMP WITH TIME ZONE NOT NULL
);
