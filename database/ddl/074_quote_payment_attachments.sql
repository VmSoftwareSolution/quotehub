CREATE TABLE IF NOT EXISTS quote_payment_attachments
(
    id           UUID                     NOT NULL,
    payment_id   UUID                     NOT NULL,
    file_name    VARCHAR(150)             NOT NULL,
    storage_key  VARCHAR(300)             NOT NULL,
    content_type VARCHAR(100)             NOT NULL,
    size_bytes   BIGINT                   NOT NULL,
    created_at   TIMESTAMP WITH TIME ZONE NOT NULL
);
