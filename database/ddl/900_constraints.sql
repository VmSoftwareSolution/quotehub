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

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_tenant_billing_profiles') THEN
        ALTER TABLE tenant_billing_profiles ADD CONSTRAINT pk_tenant_billing_profiles PRIMARY KEY (tenant_id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_tenant_billing_profiles_tenants_tenant_id') THEN
        ALTER TABLE tenant_billing_profiles ADD CONSTRAINT fk_tenant_billing_profiles_tenants_tenant_id
            FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_tenant_billing_profiles_bank_account_type') THEN
        ALTER TABLE tenant_billing_profiles ADD CONSTRAINT ck_tenant_billing_profiles_bank_account_type
            CHECK (bank_account_type IN ('ahorros', 'corriente'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_clients') THEN
        ALTER TABLE clients ADD CONSTRAINT pk_clients PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_clients_tenants_tenant_id') THEN
        ALTER TABLE clients ADD CONSTRAINT fk_clients_tenants_tenant_id
            FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_clients_document_type') THEN
        ALTER TABLE clients ADD CONSTRAINT ck_clients_document_type CHECK (document_type IN ('CC', 'NIT'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_quotes') THEN
        ALTER TABLE quotes ADD CONSTRAINT pk_quotes PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quotes_tenants_tenant_id') THEN
        ALTER TABLE quotes ADD CONSTRAINT fk_quotes_tenants_tenant_id
            FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quotes_clients_client_id') THEN
        ALTER TABLE quotes ADD CONSTRAINT fk_quotes_clients_client_id
            FOREIGN KEY (client_id) REFERENCES clients (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quotes_quote_reasons_quote_reason_id') THEN
        ALTER TABLE quotes ADD CONSTRAINT fk_quotes_quote_reasons_quote_reason_id
            FOREIGN KEY (quote_reason_id) REFERENCES quote_reasons (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quotes_status') THEN
        ALTER TABLE quotes ADD CONSTRAINT ck_quotes_status
            CHECK (status IN ('created', 'in_review', 'approved', 'downloaded', 'sent', 'pending_payment', 'partially_paid', 'paid', 'cancelled'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quotes_withholding_option') THEN
        ALTER TABLE quotes ADD CONSTRAINT ck_quotes_withholding_option
            CHECK (withholding_option IN ('without_deductions', 'with_deductions'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quotes_amount') THEN
        ALTER TABLE quotes ADD CONSTRAINT ck_quotes_amount CHECK (amount > 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quotes_period') THEN
        ALTER TABLE quotes ADD CONSTRAINT ck_quotes_period
            CHECK ((period_start IS NULL AND period_end IS NULL) OR (period_start IS NOT NULL AND period_end >= period_start));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_quote_payments') THEN
        ALTER TABLE quote_payments ADD CONSTRAINT pk_quote_payments PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_payments_quotes_quote_id') THEN
        ALTER TABLE quote_payments ADD CONSTRAINT fk_quote_payments_quotes_quote_id
            FOREIGN KEY (quote_id) REFERENCES quotes (id) ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_payments_users_registered_by_user_id') THEN
        ALTER TABLE quote_payments ADD CONSTRAINT fk_quote_payments_users_registered_by_user_id
            FOREIGN KEY (registered_by_user_id) REFERENCES users (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quote_payments_amount') THEN
        ALTER TABLE quote_payments ADD CONSTRAINT ck_quote_payments_amount CHECK (amount > 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_quote_payment_attachments') THEN
        ALTER TABLE quote_payment_attachments ADD CONSTRAINT pk_quote_payment_attachments PRIMARY KEY (id);
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_payment_attachments_quote_payments_payment_id') THEN
        ALTER TABLE quote_payment_attachments ADD CONSTRAINT fk_quote_payment_attachments_quote_payments_payment_id
            FOREIGN KEY (payment_id) REFERENCES quote_payments (id) ON DELETE CASCADE;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quote_payment_attachments_size_bytes') THEN
        ALTER TABLE quote_payment_attachments ADD CONSTRAINT ck_quote_payment_attachments_size_bytes CHECK (size_bytes > 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_quote_status_changes') THEN
        ALTER TABLE quote_status_changes ADD CONSTRAINT pk_quote_status_changes PRIMARY KEY (id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_status_changes_quotes_quote_id') THEN
        ALTER TABLE quote_status_changes ADD CONSTRAINT fk_quote_status_changes_quotes_quote_id
            FOREIGN KEY (quote_id) REFERENCES quotes (id) ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_status_changes_users_changed_by_user_id') THEN
        ALTER TABLE quote_status_changes ADD CONSTRAINT fk_quote_status_changes_users_changed_by_user_id
            FOREIGN KEY (changed_by_user_id) REFERENCES users (id) ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quote_status_changes_from_status') THEN
        ALTER TABLE quote_status_changes ADD CONSTRAINT ck_quote_status_changes_from_status
            CHECK (from_status IN ('created', 'in_review', 'approved', 'downloaded', 'sent', 'pending_payment', 'partially_paid', 'paid', 'cancelled'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'ck_quote_status_changes_to_status') THEN
        ALTER TABLE quote_status_changes ADD CONSTRAINT ck_quote_status_changes_to_status
            CHECK (to_status IN ('created', 'in_review', 'approved', 'downloaded', 'sent', 'pending_payment', 'partially_paid', 'paid', 'cancelled'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'pk_quote_documents') THEN
        ALTER TABLE quote_documents ADD CONSTRAINT pk_quote_documents PRIMARY KEY (quote_id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_quote_documents_quotes_quote_id') THEN
        ALTER TABLE quote_documents ADD CONSTRAINT fk_quote_documents_quotes_quote_id
            FOREIGN KEY (quote_id) REFERENCES quotes (id) ON DELETE CASCADE;
    END IF;
END $$;
