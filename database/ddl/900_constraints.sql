DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_tenants') THEN
        ALTER TABLE tenants ADD CONSTRAINT pk_tenants PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_tenants_person_type') THEN
        ALTER TABLE tenants ADD CONSTRAINT ck_tenants_person_type CHECK (person_type IN ('natural', 'juridica'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_tenants_document_type') THEN
        ALTER TABLE tenants ADD CONSTRAINT ck_tenants_document_type CHECK (document_type IN ('CC', 'NIT'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_users') THEN
        ALTER TABLE users ADD CONSTRAINT pk_users PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_users_tenants_tenant_id') THEN
        ALTER TABLE users ADD CONSTRAINT fk_users_tenants_tenant_id
            FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_users_role') THEN
        ALTER TABLE users ADD CONSTRAINT ck_users_role CHECK (role IN ('admin', 'supervisor', 'vendedor'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_tenant_ruts') THEN
        ALTER TABLE tenant_ruts ADD CONSTRAINT pk_tenant_ruts PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_tenant_ruts_tenants_tenant_id') THEN
        ALTER TABLE tenant_ruts ADD CONSTRAINT fk_tenant_ruts_tenants_tenant_id
            FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_quote_reasons') THEN
        ALTER TABLE quote_reasons ADD CONSTRAINT pk_quote_reasons PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_reasons_tenants_tenant_id') THEN
        ALTER TABLE quote_reasons ADD CONSTRAINT fk_quote_reasons_tenants_tenant_id
            FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quote_reasons_abbreviation') THEN
        ALTER TABLE quote_reasons ADD CONSTRAINT ck_quote_reasons_abbreviation CHECK (abbreviation ~ '^[A-Z]{2}$');
    END IF;
END $$;
