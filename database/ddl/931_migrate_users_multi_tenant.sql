DO $$
BEGIN
    DROP INDEX IF EXISTS ux_users_email;

    IF EXISTS (SELECT 1 FROM pg_indexes WHERE indexname = 'ix_users_keycloak_user_id' AND indexdef LIKE 'CREATE UNIQUE INDEX%') THEN
        DROP INDEX ix_users_keycloak_user_id;
        CREATE INDEX ix_users_keycloak_user_id ON users (keycloak_user_id);
    END IF;
END $$;
