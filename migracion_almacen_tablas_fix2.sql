-- ============================================================
-- Fix 2: Aplica secciones 1-3 que fueron revertidas por BEGIN/COMMIT
--         + columna observacion faltante en solicitud_traslado
-- ============================================================

-- ═══════════════════════════════════════════════════════════════
-- 1. movimiento_inventario
-- ═══════════════════════════════════════════════════════════════

-- 1a. id_movimiento → id_movimiento_inventario
DO $$ BEGIN
    ALTER TABLE movimiento_inventario
        RENAME COLUMN id_movimiento TO id_movimiento_inventario;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '1a: id_movimiento ya fue renombrada, omitiendo.';
END $$;

-- 1b. numero_movimiento → numero_documento
DO $$ BEGIN
    ALTER TABLE movimiento_inventario
        RENAME COLUMN numero_movimiento TO numero_documento;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '1b: numero_movimiento ya fue renombrada, omitiendo.';
END $$;

-- 1c. Agregar columna estado
ALTER TABLE movimiento_inventario
    ADD COLUMN IF NOT EXISTS estado VARCHAR(10) DEFAULT 'APLICADO';

UPDATE movimiento_inventario
   SET estado = CASE WHEN aceptado THEN 'APLICADO' ELSE 'ANULADO' END
 WHERE estado IS NULL OR estado = 'APLICADO';

DO $$ BEGIN
    ALTER TABLE movimiento_inventario ALTER COLUMN estado SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE '1c: %', SQLERRM;
END $$;

-- 1d. Columnas adicionales
ALTER TABLE movimiento_inventario
    ADD COLUMN IF NOT EXISTS id_origen      INT,
    ADD COLUMN IF NOT EXISTS origen         VARCHAR(20),
    ADD COLUMN IF NOT EXISTS fecha_registro TIMESTAMP NOT NULL DEFAULT now();

-- ═══════════════════════════════════════════════════════════════
-- 2. detalle_movimiento
-- ═══════════════════════════════════════════════════════════════

-- 2a. precio_compra → costo_unitario
DO $$ BEGIN
    ALTER TABLE detalle_movimiento RENAME COLUMN precio_compra TO costo_unitario;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '2a: precio_compra ya fue renombrada, omitiendo.';
END $$;

-- 2b. Agregar numero_item
ALTER TABLE detalle_movimiento
    ADD COLUMN IF NOT EXISTS numero_item SMALLINT DEFAULT 1;

WITH numbered AS (
    SELECT id_detalle_movimiento,
           ROW_NUMBER() OVER (
               PARTITION BY id_movimiento
               ORDER BY id_detalle_movimiento
           )::smallint AS rn
    FROM detalle_movimiento
    WHERE numero_item = 1
)
UPDATE detalle_movimiento d
   SET numero_item = n.rn
  FROM numbered n
 WHERE d.id_detalle_movimiento = n.id_detalle_movimiento;

DO $$ BEGIN
    ALTER TABLE detalle_movimiento ALTER COLUMN numero_item SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE '2b: %', SQLERRM;
END $$;

ALTER TABLE detalle_movimiento DROP CONSTRAINT IF EXISTS uq_detalle_movimiento;
DO $$ BEGIN
    ALTER TABLE detalle_movimiento
        ADD CONSTRAINT uq_detalle_movimiento UNIQUE (id_movimiento, numero_item);
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE '2b constraint: %', SQLERRM;
END $$;

-- ═══════════════════════════════════════════════════════════════
-- 3. toma_inventario
-- ═══════════════════════════════════════════════════════════════

-- 3a. fecha → fecha_inicio
DO $$ BEGIN
    ALTER TABLE toma_inventario RENAME COLUMN fecha TO fecha_inicio;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '3a: fecha ya fue renombrada, omitiendo.';
END $$;

-- 3b. Agregar fecha_fin
ALTER TABLE toma_inventario
    ADD COLUMN IF NOT EXISTS fecha_fin TIMESTAMP;

-- ═══════════════════════════════════════════════════════════════
-- 4. solicitud_traslado — columna observacion faltante
-- ═══════════════════════════════════════════════════════════════

-- Renombrar motivo → observacion (conserva datos existentes)
DO $$ BEGIN
    ALTER TABLE solicitud_traslado RENAME COLUMN motivo TO observacion;
EXCEPTION WHEN undefined_column THEN
    -- motivo no existe, agregar observacion directamente
    RAISE NOTICE '4: motivo no encontrada, se agrega observacion como columna nueva.';
END $$;

-- Por si el DO anterior falló y no existe observacion
ALTER TABLE solicitud_traslado
    ADD COLUMN IF NOT EXISTS observacion VARCHAR(400);

-- ═══════════════════════════════════════════════════════════════
SELECT 'Fix 2 completado. Reinicia el backend.' AS resultado;
