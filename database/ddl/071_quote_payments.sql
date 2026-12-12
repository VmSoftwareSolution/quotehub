CREATE TABLE IF NOT EXISTS quote_payments
(
    id                    UUID                     NOT NULL,
    quote_id              UUID                     NOT NULL,
    amount                NUMERIC(14, 2)           NOT NULL,
    paid_on               DATE                     NOT NULL,
    note                  VARCHAR(500)             NULL,
    registered_by_user_id UUID                     NOT NULL,
    registered_by         VARCHAR(150)             NOT NULL,
    idempotency_key       UUID                     NULL,
    created_at            TIMESTAMP WITH TIME ZONE NOT NULL
);
