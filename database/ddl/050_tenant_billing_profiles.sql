CREATE TABLE IF NOT EXISTS tenant_billing_profiles
(
    tenant_id            UUID                     NOT NULL,
    document_issue_place VARCHAR(100)             NULL,
    economic_activities  VARCHAR(100)             NOT NULL,
    tax_regime           VARCHAR(200)             NOT NULL,
    address              VARCHAR(200)             NOT NULL,
    city                 VARCHAR(100)             NOT NULL,
    phone                VARCHAR(30)              NOT NULL,
    email                VARCHAR(254)             NOT NULL,
    bank_name            VARCHAR(100)             NOT NULL,
    bank_account_type    VARCHAR(20)              NOT NULL,
    bank_account_number  TEXT                     NOT NULL,
    declarations         VARCHAR(4000)            NOT NULL,
    updated_at           TIMESTAMP WITH TIME ZONE NOT NULL
);
