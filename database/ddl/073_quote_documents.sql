CREATE TABLE IF NOT EXISTS quote_documents
(
    quote_id     UUID                     NOT NULL,
    file_name    VARCHAR(100)             NOT NULL,
    storage_key  VARCHAR(300)             NOT NULL,
    content_type VARCHAR(100)             NOT NULL,
    size_bytes   BIGINT                   NOT NULL,
    created_at   TIMESTAMP WITH TIME ZONE NOT NULL
);
