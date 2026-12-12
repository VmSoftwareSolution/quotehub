CREATE UNIQUE INDEX IF NOT EXISTS ux_tenants_document ON tenants (document_type, document_hash);

CREATE UNIQUE INDEX IF NOT EXISTS ux_users_tenant_email ON users (tenant_id, email);
CREATE UNIQUE INDEX IF NOT EXISTS ux_users_tenant_keycloak_user_id ON users (tenant_id, keycloak_user_id);
CREATE INDEX IF NOT EXISTS ix_users_keycloak_user_id ON users (keycloak_user_id);
CREATE INDEX IF NOT EXISTS ix_users_tenant_id ON users (tenant_id);

CREATE INDEX IF NOT EXISTS ix_tenant_ruts_tenant_id ON tenant_ruts (tenant_id);

CREATE UNIQUE INDEX IF NOT EXISTS ux_quote_reasons_tenant_abbreviation ON quote_reasons (tenant_id, abbreviation);
CREATE UNIQUE INDEX IF NOT EXISTS ux_quote_reasons_tenant_name ON quote_reasons (tenant_id, lower(name));

CREATE INDEX IF NOT EXISTS ix_clients_tenant_id ON clients (tenant_id);
CREATE UNIQUE INDEX IF NOT EXISTS ux_clients_tenant_document ON clients (tenant_id, document_type, document_hash);

CREATE UNIQUE INDEX IF NOT EXISTS ux_quotes_tenant_number ON quotes (tenant_id, number);
CREATE UNIQUE INDEX IF NOT EXISTS ux_quotes_tenant_idempotency_key ON quotes (tenant_id, idempotency_key);
CREATE INDEX IF NOT EXISTS ix_quotes_client_id ON quotes (client_id);
CREATE INDEX IF NOT EXISTS ix_quotes_quote_reason_id ON quotes (quote_reason_id);

CREATE UNIQUE INDEX IF NOT EXISTS ux_quote_payments_quote_idempotency_key ON quote_payments (quote_id, idempotency_key);
CREATE INDEX IF NOT EXISTS ix_quote_payments_registered_by_user_id ON quote_payments (registered_by_user_id);
CREATE INDEX IF NOT EXISTS ix_quote_payment_attachments_payment_id ON quote_payment_attachments (payment_id);

CREATE INDEX IF NOT EXISTS ix_quote_status_changes_quote_id ON quote_status_changes (quote_id);
CREATE INDEX IF NOT EXISTS ix_quote_status_changes_changed_by_user_id ON quote_status_changes (changed_by_user_id);
