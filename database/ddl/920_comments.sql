COMMENT ON COLUMN tenants.document_number IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}). No se puede buscar por esta columna.';
COMMENT ON COLUMN tenants.document_hash IS 'HMAC-SHA256 del documento: con esta se busca y se garantiza la unicidad.';

COMMENT ON TABLE users IS 'Membresía de una persona en un tenant: una fila por tenant. La misma cuenta de Keycloak puede estar en varios tenants.';
COMMENT ON COLUMN users.keycloak_user_id IS 'Id de la cuenta en Keycloak, compartido por todas las membresías de la persona.';
COMMENT ON COLUMN users.must_change_password IS 'true hasta que la persona ingresa por primera vez (Keycloak la obliga a cambiar la contraseña temporal).';
COMMENT ON COLUMN users.document_number IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}).';

COMMENT ON COLUMN tenant_ruts.rut IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}).';

COMMENT ON TABLE quote_reasons IS 'Motivos de cotización de cada tenant (ej. repuestos, soporte). Borrado lógico con is_active.';
COMMENT ON COLUMN quote_reasons.abbreviation IS 'Dos letras en mayúscula que identifican el motivo en la cotización. Única por tenant, incluidos los inactivos.';
COMMENT ON COLUMN quote_reasons.name IS 'Único por tenant sin distinguir mayúsculas (ux_quote_reasons_tenant_name sobre lower(name)).';
