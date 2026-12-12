DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'tenants' AND column_name = 'rut') THEN
        INSERT INTO tenant_ruts (id, tenant_id, rut, created_at)
        SELECT gen_random_uuid(), id, rut, created_at
        FROM tenants
        WHERE rut IS NOT NULL;

        ALTER TABLE tenants DROP COLUMN rut;
    END IF;
END $$;
