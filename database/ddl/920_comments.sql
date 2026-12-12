COMMENT ON COLUMN tenants.document_number IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}). No se puede buscar por esta columna.';
COMMENT ON COLUMN tenants.document_hash IS 'HMAC-SHA256 del documento: con esta se busca y se garantiza la unicidad.';

COMMENT ON COLUMN users.document_number IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}).';

COMMENT ON COLUMN tenant_ruts.rut IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}).';
