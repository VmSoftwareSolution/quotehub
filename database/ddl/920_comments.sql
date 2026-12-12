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

COMMENT ON TABLE tenant_billing_profiles IS 'Datos generales del beneficiario (emisor) de las cuentas de cobro de un tenant: RUT, contacto, cuenta bancaria y declaraciones.';
COMMENT ON COLUMN tenant_billing_profiles.bank_account_number IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}).';
COMMENT ON COLUMN tenant_billing_profiles.declarations IS 'Declaraciones legales del documento; cada párrafo separado por una línea en blanco se numera 5.1, 5.2, ...';

COMMENT ON TABLE clients IS 'Contratantes (pagadores) de las cuentas de cobro de cada tenant. Borrado lógico con is_active.';
COMMENT ON COLUMN clients.document_number IS 'Cifrado con AES-256-GCM por la Api ({keyId}:{base64}). No se puede buscar por esta columna.';
COMMENT ON COLUMN clients.document_hash IS 'HMAC-SHA256 del documento: con esta se busca y se garantiza la unicidad por tenant.';

COMMENT ON TABLE quotes IS 'Cuentas de cobro de cada tenant.';
COMMENT ON COLUMN quotes.number IS 'Consecutivo por tenant (se muestra como N.º 001).';
COMMENT ON COLUMN quotes.status IS 'created, in_review, approved, downloaded, sent, pending_payment, partially_paid, paid o cancelled. Las transiciones las controla la Api.';
COMMENT ON COLUMN quotes.version IS 'Control de concurrencia optimista: cada cambio la incrementa y el UPDATE exige la versión leída.';
COMMENT ON COLUMN quotes.idempotency_key IS 'Header Idempotency-Key de la creación: repetir la misma llave devuelve la cuenta ya creada.';

COMMENT ON TABLE quote_payments IS 'Abonos registrados a una cuenta de cobro; su suma define si está abonada o pagada.';
COMMENT ON COLUMN quote_payments.idempotency_key IS 'Header Idempotency-Key del registro: repetir la misma llave no duplica el abono.';

COMMENT ON TABLE quote_payment_attachments IS 'Comprobantes adjuntos a cada abono (imágenes o PDF), para revisión y auditoría.';
COMMENT ON COLUMN quote_payment_attachments.storage_key IS 'Llave del archivo en el bucket S3 (R2 en producción, MinIO en local).';

COMMENT ON TABLE quote_status_changes IS 'Historial de estados de cada cuenta de cobro (quién, cuándo y por qué).';

COMMENT ON TABLE quote_documents IS 'PDF definitivo de la cuenta de cobro, generado al aprobarla y guardado en el almacenamiento S3.';
COMMENT ON COLUMN quote_documents.storage_key IS 'Llave del objeto en el bucket S3 (R2 en producción, MinIO en local).';
