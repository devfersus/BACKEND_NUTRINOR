-- =============================================================
-- NUTRINOR - Seed: Ticket Interno en catálogos
-- Ejecutar una sola vez contra la base de datos existente.
-- Usar ON CONFLICT para ser idempotente.
-- =============================================================

-- 1. tipo_comprobante  (ventas)
INSERT INTO tipo_comprobante (nombre, codigo_sunat, es_electronico, activo)
SELECT 'Ticket Interno', NULL, false, true
WHERE NOT EXISTS (
    SELECT 1 FROM tipo_comprobante WHERE LOWER(nombre) = 'ticket interno'
);

-- 2. tipo_documento_compra  (compras)
INSERT INTO tipo_documento_compra (nombre, codigo_sunat, activo)
SELECT 'Ticket Interno', NULL, true
WHERE NOT EXISTS (
    SELECT 1 FROM tipo_documento_compra WHERE LOWER(nombre) = 'ticket interno'
);
