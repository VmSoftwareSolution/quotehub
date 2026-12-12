CREATE TABLE IF NOT EXISTS quote_status_changes
(
    id                 UUID                     NOT NULL,
    quote_id           UUID                     NOT NULL,
    from_status        VARCHAR(20)              NULL,
    to_status          VARCHAR(20)              NOT NULL,
    note               VARCHAR(500)             NULL,
    changed_by_user_id UUID                     NOT NULL,
    changed_by         VARCHAR(150)             NOT NULL,
    changed_at         TIMESTAMP WITH TIME ZONE NOT NULL
);
