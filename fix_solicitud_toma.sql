-- ============================================================
-- Fix: columnas NOT NULL problemáticas en solicitud_traslado
--      y toma_inventario
-- ============================================================

-- ── 1. solicitud_traslado.observacion → nullable ─────────────
--       EF Core la mapea como string? (nullable), la DB la tiene NOT NULL
ALTER TABLE solicitud_traslado
    ALTER COLUMN observacion DROP NOT NULL;

-- ── 2. detalle_solicitud_traslado.id_almacen → nullable ──────
--       EF Core no mapea id_almacen; al hacer traslado el almacén
--       es siempre el origen de la solicitud → se puede derivar.
ALTER TABLE detalle_solicitud_traslado
    ALTER COLUMN id_almacen DROP NOT NULL;

-- ── 3. toma_inventario: verificar CHECK en estado ────────────
--       La DB tiene DEFAULT 'CONTEO' pero EF Core envía 'ABIERTA'.
--       Eliminar constraint existente y recrear con ambos valores.
ALTER TABLE toma_inventario DROP CONSTRAINT IF EXISTS toma_inventario_estado_check;
ALTER TABLE toma_inventario DROP CONSTRAINT IF EXISTS ck_toma_estado;

ALTER TABLE toma_inventario
    ADD CONSTRAINT ck_toma_estado
    CHECK (estado IN ('CONTEO','ABIERTA','CERRADA','AJUSTADA','COMPLETADA'));

-- ── 4. toma_inventario.observacion → ya es nullable (YES) ✓ ──
-- ── 5. detalle_toma_inventario.stock_sistema → NOT NULL ──────
--       EF Core lo mapea como StockSistema (decimal required).
--       Solo necesita default 0 para rows creados externamente.
ALTER TABLE detalle_toma_inventario
    ALTER COLUMN stock_sistema SET DEFAULT 0;

SELECT 'Fix solicitud_traslado y toma_inventario completado.' AS resultado;
