DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'quote_payments' AND column_name = 'proof_storage_key') THEN
        INSERT INTO quote_payment_attachments (id, payment_id, file_name, storage_key, content_type, size_bytes, created_at)
        SELECT p.id, p.id, p.proof_file_name, p.proof_storage_key, p.proof_content_type, p.proof_size_bytes, p.created_at
        FROM quote_payments AS p
        ON CONFLICT (id) DO NOTHING;

        ALTER TABLE quote_payments
            DROP COLUMN proof_file_name,
            DROP COLUMN proof_storage_key,
            DROP COLUMN proof_content_type,
            DROP COLUMN proof_size_bytes;
    END IF;
END $$;
