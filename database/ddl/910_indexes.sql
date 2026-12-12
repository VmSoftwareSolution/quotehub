CREATE UNIQUE INDEX IF NOT EXISTS ux_tenants_document ON tenants (document_type, document_hash);

CREATE UNIQUE INDEX IF NOT EXISTS ux_users_tenant_email ON users (tenant_id, email);
CREATE UNIQUE INDEX IF NOT EXISTS ux_users_tenant_keycloak_user_id ON users (tenant_id, keycloak_user_id);
CREATE INDEX IF NOT EXISTS ix_users_keycloak_user_id ON users (keycloak_user_id);
CREATE INDEX IF NOT EXISTS ix_users_tenant_id ON users (tenant_id);

CREATE INDEX IF NOT EXISTS ix_tenant_ruts_tenant_id ON tenant_ruts (tenant_id);

CREATE UNIQUE INDEX IF NOT EXISTS ux_quote_reasons_tenant_abbreviation ON quote_reasons (tenant_id, abbreviation);
CREATE UNIQUE INDEX IF NOT EXISTS ux_quote_reasons_tenant_name ON quote_reasons (tenant_id, lower(name));
