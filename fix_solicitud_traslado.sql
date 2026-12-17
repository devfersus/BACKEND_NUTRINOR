-- ============================================================
-- Fix: columnas NOT NULL sin default en solicitud_traslado
-- que EF Core no mapea → 23502 en INSERT
-- ============================================================

-- ── 1. Ver columnas problemáticas (NOT NULL sin default) ─────
-- Ejecuta esto primero y revisa el resultado:
SELECT column_name, data_type, is_nullable, column_default
FROM information_schema.columns
WHERE table_name IN ('solicitud_traslado', 'detalle_solicitud_traslado')
ORDER BY table_name, ordinal_position;
